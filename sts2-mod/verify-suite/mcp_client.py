"""Zero-dependency MCP client for verify-mode SlayTheRelicsExporter test suites."""

from __future__ import annotations

import json
import os
import shutil
import subprocess
import time
import urllib.error
import urllib.request
from pathlib import Path
from typing import Any


class McpError(RuntimeError):
    """Raised when an MCP JSON-RPC call or tool invocation fails."""


def extract_tool_payload(result: dict[str, Any]) -> Any:
    """Decode structuredContent or JSON TextContent from an MCP tools/call result."""
    if result.get("isError"):
        texts = [
            item.get("text", "")
            for item in result.get("content", [])
            if isinstance(item, dict) and item.get("type") == "text"
        ]
        raise McpError("; ".join(t for t in texts if t) or f"MCP tool returned error: {result}")

    if "structuredContent" in result and result["structuredContent"] is not None:
        return result["structuredContent"]

    for item in result.get("content", []):
        if isinstance(item, dict) and item.get("type") == "text":
            raw = item.get("text", "")
            try:
                return json.loads(raw)
            except json.JSONDecodeError:
                return {"text": raw}
    return result


def parse_sse_events(body: str) -> list[dict[str, Any]]:
    """Parse JSON-RPC payloads from an SSE text/event-stream response body."""
    events: list[dict[str, Any]] = []
    data_lines: list[str] = []
    for line in body.splitlines():
        if line == "":
            if data_lines:
                payload = "\n".join(data_lines).strip()
                data_lines.clear()
                if payload:
                    events.append(json.loads(payload))
            continue
        if line.startswith("data:"):
            data_lines.append(line[5:].lstrip())
    if data_lines:
        payload = "\n".join(data_lines).strip()
        if payload:
            events.append(json.loads(payload))
    return events


def resolve_verify_binary(explicit_bin: str | None = None) -> str:
    """Locate the sts2-mcp binary for stdio verify mode."""
    candidates: list[str] = []
    if explicit_bin:
        candidates.append(explicit_bin)
    if env_bin := os.environ.get("STS2_MCP_BIN"):
        candidates.append(env_bin)

    local_bin = Path.home() / ".local" / "bin" / "sts2-mcp"
    if local_bin.is_file():
        candidates.append(str(local_bin))

    if path_bin := shutil.which("sts2-mcp"):
        candidates.append(path_bin)

    for candidate in candidates:
        if Path(candidate).is_file():
            return candidate
    raise FileNotFoundError(
        "Could not locate sts2-mcp binary. Set STS2_MCP_BIN, STS2_MCP_URL, or install sts2-mcp."
    )


class McpVerifyClient:
    """MCP client supporting Streamable HTTP (`STS2_MCP_URL`) and stdio (`sts2-mcp --mode verify`)."""

    def __init__(
        self,
        url: str | None = None,
        binary_path: str | None = None,
        extra_args: list[str] | None = None,
        timeout_sec: float = 60.0,
    ) -> None:
        self.url = (url if url is not None else os.environ.get("STS2_MCP_URL", "")).strip() or None
        self.binary_path = binary_path
        self.extra_args = list(extra_args or [])
        self.timeout_sec = timeout_sec
        self._next_id = 1
        self._proc: subprocess.Popen[str] | None = None
        self._http_session_id: str | None = None
        self._initialized = False
        self._launched_game_here = False
        self._last_bridge_error_seq: int | None = None

    def __enter__(self) -> McpVerifyClient:
        self.connect()
        return self

    def __exit__(self, exc_type: Any, exc: Any, tb: Any) -> None:
        self.close()

    def connect(self) -> None:
        if self._initialized:
            return
        if not self.url:
            binary = resolve_verify_binary(self.binary_path)
            cmd = [binary, "--mode", "verify", *self.extra_args]
            self._proc = subprocess.Popen(
                cmd,
                stdin=subprocess.PIPE,
                stdout=subprocess.PIPE,
                stderr=subprocess.PIPE,
                text=True,
                bufsize=1,
            )

        self._rpc(
            "initialize",
            {
                "protocolVersion": "2025-03-26",
                "capabilities": {},
                "clientInfo": {"name": "slay-the-relics-verify-suite", "version": "0.1.0"},
            },
        )
        self._notify("notifications/initialized", {})
        self._initialized = True

    def close(self) -> None:
        if self._proc is not None:
            proc = self._proc
            self._proc = None
            try:
                if proc.stdin:
                    proc.stdin.close()
            except OSError:
                pass
            try:
                proc.wait(timeout=3.0)
            except subprocess.TimeoutExpired:
                proc.terminate()
                try:
                    proc.wait(timeout=2.0)
                except subprocess.TimeoutExpired:
                    proc.kill()
        self._initialized = False

    def call_tool(self, name: str, arguments: dict[str, Any] | None = None) -> Any:
        res = self._rpc("tools/call", {"name": name, "arguments": arguments or {}})
        return extract_tool_payload(res)

    def read_resource(self, uri: str) -> Any:
        res = self._rpc("resources/read", {"uri": uri})
        contents = res.get("contents", [])
        if not contents:
            return res
        text = contents[0].get("text", "")
        try:
            return json.loads(text)
        except json.JSONDecodeError:
            return text

    def ensure_game_running(self, wait_ms: int = 45000) -> dict[str, Any]:
        status = self.call_tool("get_connection_status")
        if not status.get("connected"):
            launch = self.call_tool("dev_launch_game", {"wait_for_main_menu_ms": wait_ms})
            self._launched_game_here = bool(launch.get("launched", True))
            status = self.call_tool("get_connection_status")

        if not status.get("connected") or not status.get("mode_match"):
            raise McpError(f"Expected verify-mode bridge connection, got: {status}")

        bridge = status.get("bridge", {})
        if bridge.get("profile_id") != 3:
            raise McpError(f"Verify mode must run on Profile 3, got: {bridge.get('profile_id')}")

        deadline = time.monotonic() + (wait_ms / 1000.0)
        while not bridge.get("deferred_startup_complete") and time.monotonic() < deadline:
            time.sleep(0.1)
            status = self.call_tool("get_connection_status")
            bridge = status.get("bridge", {})

        self._dismiss_modals()
        return status

    def ensure_main_menu(self) -> dict[str, Any]:
        for _ in range(8):
            state = self.call_tool("get_game_state")
            phase = state.get("phase")
            if phase == "MainMenu":
                return state
            if phase == "Modal":
                self.call_tool("respond_modal", {"action": "confirm", "wait_for_idle": True})
            elif phase == "Overlay":
                self.call_tool("select_overlay_choice", {"action": "confirm", "wait_for_idle": True})
            elif phase == "Capstone":
                self.call_tool("close_capstone", {"wait_for_idle": True})
            elif phase == "Submenu":
                self.call_tool("navigate_menu", {"target": "main_menu", "wait_for_idle": True})
            elif state.get("in_run"):
                self.call_tool("abandon_run", {"wait_for_idle": True})
            else:
                self.call_tool("wait_for_state", {"until": "main_menu", "timeout_ms": 10000})

        return self.call_tool("get_game_state")

    def _dismiss_modals(self) -> dict[str, Any]:
        state = self.call_tool("get_game_state")
        while state.get("phase") == "Modal":
            self.call_tool("respond_modal", {"action": "confirm", "wait_for_idle": True})
            state = self.call_tool("get_game_state")
        return state

    def get_log_cursor(self) -> str:
        logs = self.call_tool("dev_read_logs", {"max_lines": 1})
        try:
            inv = self.call_tool("dev_assert_invariants", {"check_screen_invariants": False})
            seq = inv.get("latest_bridge_error_seq")
            if isinstance(seq, int):
                self._last_bridge_error_seq = seq
        except Exception:
            pass
        return str(logs.get("next_cursor", "0"))

    def assert_invariants_clean(self, since_cursor: str) -> dict[str, Any]:
        args: dict[str, Any] = {
            "check_screen_invariants": True,
            "assert_no_new_errors_since": since_cursor,
        }
        if self._last_bridge_error_seq is not None:
            args["since_bridge_error_seq"] = self._last_bridge_error_seq

        res = self.call_tool("dev_assert_invariants", args)
        screen_violations = res.get("screen_violations") or []
        bridge_errors = res.get("bridge_errors") or []
        # Vanilla Godot emits worker-thread teardown noise during run-to-main-menu preloading.
        log_errors = [
            line
            for line in (res.get("log_errors") or [])
            if str(line).strip() != "ERROR: Invalid Task ID"
        ]
        if screen_violations or bridge_errors or log_errors:
            filtered = {
                **res,
                "log_errors": log_errors,
                "passed": False,
            }
            raise McpError(f"Invariant check failed: {json.dumps(filtered, indent=2)}")
        return res

    def find_node(
        self,
        *,
        name_filter: str | None = None,
        type_filter: str | None = None,
        root_path: str | None = None,
        max_nodes: int = 5000,
    ) -> dict[str, Any] | None:
        matches = self.find_nodes(
            name_filter=name_filter,
            type_filter=type_filter,
            root_path=root_path,
            max_nodes=max_nodes,
        )
        return matches[0] if matches else None

    def find_nodes(
        self,
        *,
        name_filter: str | None = None,
        type_filter: str | None = None,
        root_path: str | None = None,
        max_nodes: int = 5000,
    ) -> list[dict[str, Any]]:
        args: dict[str, Any] = {
            "include_rects": True,
            "include_text": True,
            "max_depth": 24,
            "max_nodes": max_nodes,
        }
        if name_filter:
            args["name_filter"] = name_filter
        if type_filter:
            args["type_filter"] = type_filter
        if root_path:
            args["root_path"] = root_path
        res = self.call_tool("dev_inspect_scene_tree", args)
        return list(res.get("matches", []))

    def shutdown_if_owned(self, force: bool = False) -> None:
        if not (force or self._launched_game_here):
            return
        try:
            status = self.call_tool("get_connection_status")
            if status.get("connected"):
                self.call_tool("dev_shutdown_game", {"save_before_quit": False, "timeout_ms": 10000})
        except Exception:
            pass

    def _next_req_id(self) -> int:
        req_id = self._next_id
        self._next_id += 1
        return req_id

    def _notify(self, method: str, params: dict[str, Any]) -> None:
        payload = {"jsonrpc": "2.0", "method": method, "params": params}
        if self.url:
            self._http_post(payload, expect_response=False)
            return
        if self._proc is None or self._proc.stdin is None:
            raise McpError("Stdio MCP process is not running.")
        self._proc.stdin.write(json.dumps(payload) + "\n")
        self._proc.stdin.flush()

    def _rpc(self, method: str, params: dict[str, Any]) -> dict[str, Any]:
        req_id = self._next_req_id()
        payload = {"jsonrpc": "2.0", "id": req_id, "method": method, "params": params}
        if self.url:
            msg = self._http_post(payload, expect_response=True)
        else:
            msg = self._stdio_roundtrip(payload, req_id)

        if "error" in msg and msg["error"] is not None:
            raise McpError(f"JSON-RPC error on {method}: {msg['error']}")
        return msg.get("result", {})

    def _stdio_roundtrip(self, payload: dict[str, Any], req_id: int) -> dict[str, Any]:
        if self._proc is None or self._proc.stdin is None or self._proc.stdout is None:
            raise McpError("Stdio MCP process is not running.")
        self._proc.stdin.write(json.dumps(payload) + "\n")
        self._proc.stdin.flush()

        while True:
            line = self._proc.stdout.readline()
            if not line:
                stderr = self._proc.stderr.read() if self._proc.stderr else ""
                raise McpError(f"MCP stdio server closed unexpectedly. stderr={stderr}")
            line = line.strip()
            if not line:
                continue
            msg = json.loads(line)
            if msg.get("id") == req_id:
                return msg

    def _http_post(self, payload: dict[str, Any], expect_response: bool) -> dict[str, Any]:
        assert self.url is not None
        headers = {
            "Content-Type": "application/json",
            "Accept": "application/json, text/event-stream",
        }
        if self._http_session_id:
            headers["Mcp-Session-Id"] = self._http_session_id

        req = urllib.request.Request(
            self.url,
            data=json.dumps(payload).encode("utf-8"),
            headers=headers,
            method="POST",
        )
        try:
            with urllib.request.urlopen(req, timeout=self.timeout_sec) as resp:
                sid = resp.headers.get("Mcp-Session-Id")
                if sid:
                    self._http_session_id = sid
                raw_body = resp.read().decode("utf-8")
                ctype = resp.headers.get("Content-Type", "")
        except urllib.error.HTTPError as exc:
            err_body = exc.read().decode("utf-8", errors="replace")
            raise McpError(f"HTTP {exc.code} from MCP endpoint: {err_body}") from exc
        except urllib.error.URLError as exc:
            raise McpError(f"Failed to reach MCP HTTP endpoint {self.url}: {exc}") from exc

        if not expect_response or not raw_body.strip():
            return {}
        if "text/event-stream" in ctype:
            events = parse_sse_events(raw_body)
            req_id = payload.get("id")
            for ev in events:
                if ev.get("id") == req_id:
                    return ev
            return events[-1] if events else {}
        return json.loads(raw_body)
