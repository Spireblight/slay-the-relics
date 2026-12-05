#!/usr/bin/env python3
"""Generate and update sts2-mod/RELIC_STATS_STATUS.md from the local Slay the Spire 2 install."""

from __future__ import annotations

import argparse
import json
import os
import re
import shutil
import struct
import subprocess
import sys
import tempfile
from collections import Counter
from pathlib import Path

ROOT_DIR = Path(__file__).resolve().parent.parent
DEFAULT_OUTPUT = ROOT_DIR / "sts2-mod" / "RELIC_STATS_STATUS.md"
MOD_DIR = ROOT_DIR / "sts2-mod" / "SlayTheRelicsExporter"
PROPS_FILE = MOD_DIR / "Directory.Build.props"
RELIC_STAT_IDS_PATH = MOD_DIR / "src" / "RelicStats" / "Core" / "RelicStatIds.cs"
RELIC_TRACKERS_DIR = MOD_DIR / "src" / "RelicStats" / "Relics"

RARITY_ORDER = ("Starter", "Common", "Uncommon", "Rare", "Shop", "Event", "Ancient", "None")
VALID_STATES = ("implemented", "not implemented", "rejected")
STATUS_DISPLAY = {
    "implemented": "✅ implemented",
    "not implemented": "⬜ not implemented",
    "rejected": "🚫 rejected",
}


def parse_status(cell: str) -> str | None:
    normalized = re.sub(r"^[^a-z]+", "", cell.strip().lower())
    return normalized if normalized in VALID_STATES else None


def extract_msbuild_prop(props_file: Path, prop_name: str) -> str | None:
    if not props_file.is_file():
        return None
    match = re.search(rf"<{re.escape(prop_name)}>([^<]+)</{re.escape(prop_name)}>", props_file.read_text(encoding="utf-8"))
    return match.group(1).strip() if match else None


def resolve_sts2_paths(override_dir: str | None) -> tuple[Path, Path]:
    """Return (game_root, data_dir) where data_dir contains sts2.dll."""
    home = Path.home()
    candidates: list[Path] = []

    def add_candidate(raw: str | Path | None) -> None:
        if not raw:
            return
        p = Path(raw).expanduser()
        candidates.append(p)
        for data_name in (
            "data_sts2_linuxbsd_x86_64",
            "data_sts2_macos_arm64",
            "data_sts2_windows_x86_64",
        ):
            candidates.append(p / data_name)
        candidates.append(p / "SlayTheSpire2.app" / "Contents" / "Resources" / "data_sts2_macos_arm64")
        candidates.append(p.parent / "data_sts2_linuxbsd_x86_64")
        candidates.append(p.parent / "Resources" / "data_sts2_macos_arm64")

    add_candidate(override_dir)
    add_candidate(os.environ.get("STS2_GAME_DIR"))
    add_candidate(extract_msbuild_prop(PROPS_FILE, "STS2GameDir"))

    for mods_raw in (os.environ.get("STS2_MODS_DIR"), extract_msbuild_prop(PROPS_FILE, "STS2ModsDir")):
        if mods_raw:
            add_candidate(Path(mods_raw).expanduser().parent)

    for steam_dir in (
        home / ".local" / "share" / "Steam" / "steamapps" / "common" / "Slay the Spire 2",
        home / ".steam" / "steam" / "steamapps" / "common" / "Slay the Spire 2",
        home / "Library" / "Application Support" / "Steam" / "steamapps" / "common" / "Slay the Spire 2" / "SlayTheSpire2.app" / "Contents" / "Resources",
        home / "Library" / "Application Support" / "Steam" / "steamapps" / "common" / "Slay the Spire 2",
    ):
        add_candidate(steam_dir)

    data_dir: Path | None = None
    for candidate in candidates:
        if (candidate / "sts2.dll").is_file() and (candidate / "GodotSharp.dll").is_file():
            data_dir = candidate.resolve()
            break

    if data_dir is None:
        raise FileNotFoundError(
            "Could not locate local Slay the Spire 2 data directory containing sts2.dll. "
            "Pass --game-dir PATH or set STS2_GAME_DIR=/path/to/Slay the Spire 2."
        )

    game_root = data_dir.parent
    if not (game_root / "SlayTheSpire2.pck").is_file() and (game_root.parent / "MacOS").is_dir():
        # Handle macOS bundle layout if PCK sits under Resources or parent.
        for alt in (game_root.parent, game_root.parent / "MacOS"):
            if (alt / "SlayTheSpire2.pck").is_file() or (alt / "release_info.json").is_file():
                game_root = alt
                break

    return game_root, data_dir


def read_game_version(game_root: Path) -> str:
    for path in (game_root / "release_info.json", game_root.parent / "release_info.json"):
        if path.is_file():
            try:
                data = json.loads(path.read_text(encoding="utf-8"))
                version = data.get("version")
                if isinstance(version, str) and version.strip():
                    return version.strip()
            except (OSError, json.JSONDecodeError):
                pass
    return "unknown"


def read_json_from_pck(pck_path: Path, target_suffix: str) -> dict[str, str] | None:
    if not pck_path.is_file():
        return None
    with pck_path.open("rb") as f:
        if f.read(4) != b"GDPC":
            return None
        ver, _maj, _min, _patch, _flags = struct.unpack("<5I", f.read(20))
        file_base = struct.unpack("<Q", f.read(8))[0]
        if ver >= 3:
            dir_offset = struct.unpack("<Q", f.read(8))[0]
            f.seek(dir_offset)
        else:
            f.seek(16 * 4, os.SEEK_CUR)
        count = struct.unpack("<I", f.read(4))[0]
        for _ in range(count):
            plen = struct.unpack("<I", f.read(4))[0]
            rel_path = f.read(plen).rstrip(b"\x00").decode("utf-8", errors="replace")
            ofs, size = struct.unpack("<QQ", f.read(16))
            f.seek(20, os.SEEK_CUR)  # 16-byte md5 + 4-byte file flags
            if rel_path.endswith(target_suffix):
                f.seek(file_base + ofs)
                return json.loads(f.read(size).decode("utf-8"))
    return None


def load_english_relic_titles(game_root: Path) -> dict[str, str]:
    raw: dict[str, str] | None = None
    for pck in (game_root / "SlayTheSpire2.pck", game_root / "Resources" / "SlayTheSpire2.pck"):
        try:
            raw = read_json_from_pck(pck, "localization/eng/relics.json")
        except (OSError, struct.error, json.JSONDecodeError):
            raw = None
        if raw is not None:
            break

    if raw is None:
        decompiled_loc = game_root / "sts2_decompiled" / "assets" / "localization" / "eng" / "relics.json"
        if decompiled_loc.is_file():
            raw = json.loads(decompiled_loc.read_text(encoding="utf-8"))

    if not raw:
        return {}
    return {k[:-6]: v for k, v in raw.items() if k.endswith(".title") and isinstance(v, str)}


def inspect_game_relics(data_dir: Path) -> list[dict[str, str]]:
    """Query ModelDb.AllRelics in sts2.dll using dotnet fsi without touching game state."""
    if shutil.which("dotnet") is None:
        raise RuntimeError("`dotnet` CLI is required to inspect sts2.dll.")

    with tempfile.TemporaryDirectory() as tmpdir:
        tmp = Path(tmpdir)
        out_json = tmp / "relics.json"
        fsx_path = tmp / "dump_relics.fsx"
        sts2_dll = str(data_dir / "sts2.dll").replace('"', '\\"')
        godot_dll = str(data_dir / "GodotSharp.dll").replace('"', '\\"')
        out_escaped = str(out_json).replace('"', '\\"')

        fsx_path.write_text(
            f'''#r "{sts2_dll}"
#r "{godot_dll}"
open System
open System.IO
open System.Text.Json
open MegaCrit.Sts2.Core.Models

let asm = typeof<RelicModel>.Assembly
let types =
    asm.GetTypes()
    |> Array.filter (fun t ->
        not t.IsAbstract &&
        (t.IsSubclassOf(typeof<RelicModel>) || t.IsSubclassOf(typeof<RelicPoolModel>) || t.IsSubclassOf(typeof<CharacterModel>)) &&
        t.GetConstructor(Type.EmptyTypes) <> null)

ModelDb.Init(types)

let records =
    ModelDb.AllRelics
    |> Seq.choose (fun r ->
        let pool =
            try r.Pool.Id.Entry
            with _ -> "UNKNOWN"
        if pool = "DEPRECATED_RELIC_POOL" then
            None
        else
            Some {{|
                entry = r.Id.Entry
                className = r.GetType().Name
                rarity = string r.Rarity
                pool = pool
            |}})
    |> Seq.toArray

File.WriteAllText("{out_escaped}", JsonSerializer.Serialize(records))
''',
            encoding="utf-8",
        )

        proc = subprocess.run(
            ["dotnet", "fsi", "--nologo", str(fsx_path)],
            capture_output=True,
            text=True,
            check=False,
        )
        if proc.returncode != 0 or not out_json.is_file():
            raise RuntimeError(
                f"Failed to inspect sts2.dll via dotnet fsi (exit {proc.returncode}).\n"
                f"stdout:\n{proc.stdout}\nstderr:\n{proc.stderr}"
            )
        return json.loads(out_json.read_text(encoding="utf-8"))


def scan_implemented_trackers(output_path: Path) -> dict[str, Path]:
    """Return {RELIC_ENTRY: tracker_path_relative_to_output_dir} from RelicStatIds.cs and Relics/*.cs."""
    const_map: dict[str, str] = {}
    if RELIC_STAT_IDS_PATH.is_file():
        ids_src = RELIC_STAT_IDS_PATH.read_text(encoding="utf-8")
        for const_name, entry_id in re.findall(r'public\s+const\s+string\s+(\w+)\s*=\s*"([A-Z0-9_]+)"', ids_src):
            const_map[const_name] = entry_id

    implemented: dict[str, Path] = {}
    output_dir = output_path.resolve().parent
    for cs_path in sorted(RELIC_TRACKERS_DIR.glob("*.cs")):
        text = cs_path.read_text(encoding="utf-8")
        entry_id: str | None = None
        m_const = re.search(r"RelicEntry\s*=>\s*RelicStatIds\.(\w+)", text)
        if m_const:
            entry_id = const_map.get(m_const.group(1))
        else:
            m_lit = re.search(r'RelicEntry\s*=>\s*"([A-Z0-9_]+)"', text)
            if m_lit:
                entry_id = m_lit.group(1)

        if entry_id:
            rel_path = Path(os.path.relpath(cs_path.resolve(), output_dir))
            implemented[entry_id] = rel_path
    return implemented


def load_previous_rows(output_path: Path) -> dict[str, tuple[str, str]]:
    """Parse existing All Relics rows from output_path -> {entry_id: (status, note)}."""
    if not output_path.is_file():
        return {}
    previous: dict[str, tuple[str, str]] = {}
    in_all_relics = False
    for raw_line in output_path.read_text(encoding="utf-8").splitlines():
        line = raw_line.strip()
        if line.startswith("## "):
            in_all_relics = line == "## All Relics"
            continue
        if not in_all_relics or not (line.startswith("|") and line.endswith("|")):
            continue
        cells = [c.strip().replace(r"\|", "|") for c in re.split(r"(?<!\\)\|", line[1:-1])]
        if len(cells) < 7:
            continue
        entry_id = cells[1].strip("`").strip()
        if not entry_id or entry_id == "ID" or set(entry_id) <= {"-", ":"}:
            continue
        status = parse_status(cells[4])
        note = cells[6]
        if status is not None:
            previous[entry_id] = (status, note)
    return previous


def format_pool_name(pool_entry: str) -> str:
    base = pool_entry[:-len("_RELIC_POOL")] if pool_entry.endswith("_RELIC_POOL") else pool_entry
    return base.replace("_", " ").title()


def space_class_name(class_name: str) -> str:
    return re.sub(r"(?<!^)([A-Z])", r" \1", class_name)


def escape_cell(value: str) -> str:
    return value.replace("\r", " ").replace("\n", " ").replace("|", r"\|").strip()


def build_markdown(
    game_version: str,
    rows: list[dict[str, str]],
) -> str:
    total = len(rows)
    counts = Counter(r["status"] for r in rows)

    def pct(n: int) -> str:
        return f"{(100.0 * n / total):.1f}%" if total else "0.0%"

    rarities_seen = list(RARITY_ORDER)
    extra_rarities = sorted({r["rarity"] for r in rows} - set(RARITY_ORDER))
    rarities_seen.extend(extra_rarities)

    lines: list[str] = [
        "# STS2 Relic Stats Implementation Status",
        "",
        f"Tracked against Slay the Spire 2 `{game_version}` (`ModelDb.AllRelics`, excluding `DEPRECATED_RELIC`).",
        "",
        "Regenerate after game updates or adding relic trackers:",
        "",
        "```sh",
        "make relic-stats-status",
        "# or directly:",
        "./scripts/update-relic-stats-status.py",
        "```",
        "",
        "States:",
        f"- {STATUS_DISPLAY['implemented']}: Auto-detected from `sts2-mod/SlayTheRelicsExporter/src/RelicStats/Relics/*.cs`.",
        f"- {STATUS_DISPLAY['not implemented']}: Not yet tracked by a relic stat implementation.",
        f"- {STATUS_DISPLAY['rejected']}: Intentionally skipped/excluded. Changing the status cell to `rejected` or `{STATUS_DISPLAY['rejected']}` (and adding any `Notes`) is preserved across script runs.",
        "",
        "## Summary",
        "",
        "| Status | Count | Share |",
        "| --- | ---: | ---: |",
        f"| {STATUS_DISPLAY['implemented']} | {counts['implemented']} | {pct(counts['implemented'])} |",
        f"| {STATUS_DISPLAY['not implemented']} | {counts['not implemented']} | {pct(counts['not implemented'])} |",
        f"| {STATUS_DISPLAY['rejected']} | {counts['rejected']} | {pct(counts['rejected'])} |",
        f"| **Total** | **{total}** | **100.0%** |",
        "",
        "## By Rarity",
        "",
        "| Rarity | Implemented | Not implemented | Rejected | Total |",
        "| --- | ---: | ---: | ---: | ---: |",
    ]

    for rarity in rarities_seen:
        subset = [r for r in rows if r["rarity"] == rarity]
        if not subset:
            continue
        r_counts = Counter(r["status"] for r in subset)
        lines.append(
            f"| {rarity} | {r_counts['implemented']} | {r_counts['not implemented']} | {r_counts['rejected']} | {len(subset)} |"
        )

    lines.extend(
        [
            "",
            "## All Relics",
            "",
            "| Relic | ID | Rarity | Pool | Status | Tracker | Notes |",
            "| --- | --- | --- | --- | --- | --- | --- |",
        ]
    )

    for row in sorted(rows, key=lambda r: (r["name"].casefold(), r["entry"])):
        tracker_cell = (
            f"[{row['tracker_name']}]({row['tracker_link']})"
            if row["tracker_link"]
            else "—"
        )
        lines.append(
            "| "
            + " | ".join(
                [
                    escape_cell(row["name"]),
                    f"`{row['entry']}`",
                    escape_cell(row["rarity"]),
                    escape_cell(row["pool"]),
                    STATUS_DISPLAY[row["status"]],
                    tracker_cell,
                    escape_cell(row["notes"]),
                ]
            )
            + " |"
        )

    lines.append("")
    return "\n".join(lines)


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Generate or update STS2 Relic Stats implementation status table.")
    parser.add_argument("--game-dir", help="Path to Slay the Spire 2 install or data directory.")
    parser.add_argument("--output", default=str(DEFAULT_OUTPUT), help="Output Markdown path.")
    parser.add_argument("--check", action="store_true", help="Exit non-zero if the output file is out of date.")
    args = parser.parse_args(argv)

    output_path = Path(args.output)
    game_root, data_dir = resolve_sts2_paths(args.game_dir)
    game_version = read_game_version(game_root)
    titles = load_english_relic_titles(game_root)
    game_relics = inspect_game_relics(data_dir)
    implemented = scan_implemented_trackers(output_path)
    previous = load_previous_rows(output_path)

    game_entries = {r["entry"] for r in game_relics}
    for extra_entry in sorted(implemented.keys() - game_entries):
        print(f"warning: tracker references relic not found in ModelDb.AllRelics: {extra_entry}", file=sys.stderr)

    rows: list[dict[str, str]] = []
    for relic in game_relics:
        entry = relic["entry"]
        prev_status, prev_note = previous.get(entry, ("not implemented", ""))
        tracker_rel = implemented.get(entry)
        if tracker_rel is not None:
            status = "implemented"
            tracker_name = tracker_rel.name
            tracker_link = tracker_rel.as_posix()
        elif prev_status == "rejected":
            status = "rejected"
            tracker_name = ""
            tracker_link = ""
        else:
            status = "not implemented"
            tracker_name = ""
            tracker_link = ""

        rows.append(
            {
                "name": titles.get(entry) or space_class_name(relic["className"]),
                "entry": entry,
                "rarity": relic["rarity"],
                "pool": format_pool_name(relic["pool"]),
                "status": status,
                "tracker_name": tracker_name,
                "tracker_link": tracker_link,
                "notes": prev_note,
            }
        )

    rendered = build_markdown(game_version, rows)
    existing = output_path.read_text(encoding="utf-8") if output_path.is_file() else None

    if args.check:
        if existing == rendered:
            print(f"{output_path}: up to date ({len(rows)} relics)")
            return 0
        print(f"{output_path}: out of date; run ./scripts/update-relic-stats-status.py", file=sys.stderr)
        return 1

    output_path.parent.mkdir(parents=True, exist_ok=True)
    output_path.write_text(rendered, encoding="utf-8")

    counts = Counter(r["status"] for r in rows)
    added = sorted(game_entries - set(previous.keys())) if previous else []
    removed = sorted(set(previous.keys()) - game_entries) if previous else []
    print(
        f"Updated {output_path} (STS2 {game_version}): "
        f"{counts['implemented']} implemented, "
        f"{counts['not implemented']} not implemented, "
        f"{counts['rejected']} rejected "
        f"({len(rows)} total)"
    )
    if added:
        print(f"  Added relics ({len(added)}): {', '.join(added)}")
    if removed:
        print(f"  Removed relics ({len(removed)}): {', '.join(removed)}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
