"""Offline unit tests for slay-the-relics sts2-mod/verify-suite/mcp_client.py."""

from __future__ import annotations

import json
import sys
import tempfile
import unittest
from pathlib import Path

SUITE_DIR = Path(__file__).resolve().parent
if str(SUITE_DIR) not in sys.path:
    sys.path.insert(0, str(SUITE_DIR))

from mcp_client import (  # noqa: E402
    McpError,
    McpToolError,
    McpTransportError,
    McpVerifyClient,
    extract_tool_payload,
    parse_sse_events,
)


class McpClientUnitTests(unittest.TestCase):
    def test_extract_tool_payload_prefers_structured_content(self) -> None:
        payload = extract_tool_payload(
            {
                "structuredContent": {"ok": True, "count": 3},
                "content": [{"type": "text", "text": '{"ok":false}'}],
            }
        )
        self.assertEqual(payload, {"ok": True, "count": 3})

    def test_extract_tool_payload_parses_json_text_and_raises_on_is_error(self) -> None:
        payload = extract_tool_payload({"content": [{"type": "text", "text": '{"phase":"MainMenu"}'}]})
        self.assertEqual(payload, {"phase": "MainMenu"})

        with self.assertRaises(McpToolError) as ctx:
            extract_tool_payload(
                {"isError": True, "content": [{"type": "text", "text": "rpc error -32007: ERR_INVALID_ACTION: boom"}]}
            )
        self.assertIsInstance(ctx.exception, McpError)
        self.assertEqual(ctx.exception.error_code, "ERR_INVALID_ACTION")

    def test_parse_sse_events(self) -> None:
        body = (
            "event: message\n"
            'data: {"jsonrpc":"2.0","id":1,"result":{"ok":true}}\n\n'
            'data: {"jsonrpc":"2.0","id":2,"result":{"value":42}}\n\n'
        )
        events = parse_sse_events(body)
        self.assertEqual(len(events), 2)
        self.assertEqual(events[1]["result"]["value"], 42)

    def test_stdio_client_round_trip_with_mock_server(self) -> None:
        mock_script = (
            "#!/usr/bin/env python3\n"
            "import json, sys\n"
            "for line in sys.stdin:\n"
            "    msg = json.loads(line)\n"
            "    if 'id' not in msg:\n"
            "        continue\n"
            "    m = msg['method']\n"
            "    if m == 'initialize':\n"
            "        res = {'protocolVersion': '2025-03-26', 'serverInfo': {'name': 'mock'}}\n"
            "    elif m == 'tools/call':\n"
            "        res = {'content': [{'type': 'text', 'text': json.dumps({'echo': msg['params']['name']})}], 'isError': False}\n"
            "    elif m == 'resources/read':\n"
            "        res = {'contents': [{'uri': msg['params']['uri'], 'mimeType': 'application/json', 'text': '{\"ok\":true}'}]}\n"
            "    else:\n"
            "        res = {}\n"
            "    sys.stdout.write(json.dumps({'jsonrpc': '2.0', 'id': msg['id'], 'result': res}) + '\\n')\n"
            "    sys.stdout.flush()\n"
        )
        with tempfile.TemporaryDirectory() as tmp:
            exe = Path(tmp) / "mock-mcp"
            exe.write_text(mock_script, encoding="utf-8")
            exe.chmod(0o755)

            with McpVerifyClient(binary_path=str(exe)) as client:
                out = client.call_tool("get_connection_status")
                self.assertEqual(out, {"echo": "get_connection_status"})
                res = client.read_resource("sts2://dev/mods")
                self.assertEqual(res, {"ok": True})

    def test_list_tools_caching_ttl_and_list_changed_invalidation(self) -> None:
        mock_script = (
            "#!/usr/bin/env python3\n"
            "import json, sys\n"
            "list_calls = 0\n"
            "for line in sys.stdin:\n"
            "    msg = json.loads(line)\n"
            "    if 'id' not in msg:\n"
            "        continue\n"
            "    m = msg['method']\n"
            "    if m == 'initialize':\n"
            "        res = {'protocolVersion': '2025-11-25', 'serverInfo': {'name': 'mock'}}\n"
            "    elif m == 'tools/list':\n"
            "        list_calls += 1\n"
            "        res = {'tools': [{'name': f'tool_v{list_calls}'}], 'ttlMs': 60000}\n"
            "    elif m == 'tools/call' and msg['params']['name'] == 'emit_list_changed':\n"
            "        sys.stdout.write(json.dumps({'jsonrpc': '2.0', 'method': 'notifications/tools/list_changed'}) + '\\n')\n"
            "        res = {'content': [{'type': 'text', 'text': json.dumps({'ok': True})}], 'isError': False}\n"
            "    else:\n"
            "        res = {}\n"
            "    sys.stdout.write(json.dumps({'jsonrpc': '2.0', 'id': msg['id'], 'result': res}) + '\\n')\n"
            "    sys.stdout.flush()\n"
        )
        with tempfile.TemporaryDirectory() as tmp:
            exe = Path(tmp) / "mock-mcp-cache"
            exe.write_text(mock_script, encoding="utf-8")
            exe.chmod(0o755)

            with McpVerifyClient(binary_path=str(exe)) as client:
                first = client.list_tools()
                second = client.list_tools()
                self.assertEqual(first[0]["name"], "tool_v1")
                self.assertEqual(second[0]["name"], "tool_v1")

                client.call_tool("emit_list_changed")
                third = client.list_tools()
                self.assertEqual(third[0]["name"], "tool_v2")

                client._tools_cache_expires_at = 0.0
                fourth = client.list_tools()
                self.assertEqual(fourth[0]["name"], "tool_v3")

    def test_stdio_timeout_raises_transport_error(self) -> None:
        mock_script = (
            "#!/usr/bin/env python3\n"
            "import json, sys, time\n"
            "for line in sys.stdin:\n"
            "    msg = json.loads(line)\n"
            "    if 'id' not in msg:\n"
            "        continue\n"
            "    if msg['method'] == 'initialize':\n"
            "        res = {'protocolVersion': '2025-11-25', 'serverInfo': {'name': 'slow'}}\n"
            "        sys.stdout.write(json.dumps({'jsonrpc': '2.0', 'id': msg['id'], 'result': res}) + '\\n')\n"
            "        sys.stdout.flush()\n"
            "    else:\n"
            "        time.sleep(2.0)\n"
        )
        with tempfile.TemporaryDirectory() as tmp:
            exe = Path(tmp) / "mock-mcp-slow"
            exe.write_text(mock_script, encoding="utf-8")
            exe.chmod(0o755)

            with McpVerifyClient(binary_path=str(exe), timeout_sec=0.15) as client:
                with self.assertRaises(McpTransportError):
                    client.call_tool("get_connection_status")


if __name__ == "__main__":
    unittest.main()
