#!/bin/sh
set -eu

usage() {
  cat <<'EOF'
Usage: upload.sh [--stage-only] [-h|--help]

Builds Release, stages Workshop files into steam/content/, and validates Rules 1-6 packaging invariants.
  --stage-only  Build, stage, and validate without calling ModUploader upload.
  -h, --help    Show this help message.
EOF
}

stage_only=0
while [ "$#" -gt 0 ]; do
  case "$1" in
    --stage-only)
      stage_only=1
      ;;
    -h|--help)
      usage
      exit 0
      ;;
    *)
      printf 'Unknown option: %s\n' "$1" >&2
      usage >&2
      exit 2
      ;;
  esac
  shift
done

SCRIPT_DIR="$(CDPATH='' cd -- "$(dirname -- "$0")" && pwd)"
MOD_DIR="$(CDPATH='' cd -- "${SCRIPT_DIR}/.." && pwd)"
CONTENT_DIR="${SCRIPT_DIR}/content"

dotnet build "${MOD_DIR}/SlayTheRelicsExporter.csproj" -c Release -p:STS2ModsDir=

mkdir -p "${CONTENT_DIR}"
rm -rf "${CONTENT_DIR:?}/"*
# Also remove hidden dotfiles if any were left behind.
find "${CONTENT_DIR}" -mindepth 1 -maxdepth 1 -exec rm -rf -- {} +

cp "${MOD_DIR}/bin/Release/net9.0/SlayTheRelicsExporter.dll" "${CONTENT_DIR}/SlayTheRelicsExporter.dll"
cp "${MOD_DIR}/mod_manifest.json" "${CONTENT_DIR}/mod_manifest.json"
cp "${MOD_DIR}/src/RelicStats/LICENSE-RelicStats" "${CONTENT_DIR}/LICENSE-RelicStats"

python3 - "${SCRIPT_DIR}" "${MOD_DIR}" "${CONTENT_DIR}" <<'PY'
import json
import pathlib
import re
import sys

script_dir = pathlib.Path(sys.argv[1])
mod_dir = pathlib.Path(sys.argv[2])
content_dir = pathlib.Path(sys.argv[3])

mod_id_path = script_dir / "mod_id.txt"
if not mod_id_path.is_file():
    raise SystemExit("ERROR: steam/mod_id.txt is missing (Rule 6 safeguard against creating duplicate Workshop items).")
mod_id_text = mod_id_path.read_text(encoding="utf-8").strip()
if not re.fullmatch(r"[1-9][0-9]*", mod_id_text):
    raise SystemExit(f"ERROR: steam/mod_id.txt must contain a positive integer Workshop ID, got {mod_id_text!r}.")

image_path = script_dir / "image.png"
if not image_path.is_file():
    raise SystemExit("ERROR: steam/image.png is missing.")
image_size = image_path.stat().st_size
if image_size >= 1048576:
    raise SystemExit(f"ERROR: steam/image.png must be < 1 MB (1048576 bytes), got {image_size} bytes.")

manifest_path = content_dir / "mod_manifest.json"
manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
if manifest.get("id") != "SlayTheRelicsExporter":
    raise SystemExit(f"ERROR: mod_manifest.json id must be 'SlayTheRelicsExporter', got {manifest.get('id')!r}.")
if manifest.get("has_dll") is not True or manifest.get("has_pck") is not False:
    raise SystemExit("ERROR: mod_manifest.json must set has_dll=true and has_pck=false.")

version = manifest.get("version") or ""
if not re.fullmatch(r"v?[0-9]+\.[0-9]+\.[0-9]+(?:[-+][0-9A-Za-z.-]+)?", version):
    raise SystemExit(f"ERROR: mod_manifest.json version is not valid semver: {version!r}.")

min_game_version = manifest.get("min_game_version") or ""
if not re.fullmatch(r"v?[0-9]+\.[0-9]+\.[0-9]+(?:[-+][0-9A-Za-z.-]+)?", min_game_version):
    raise SystemExit(f"ERROR: mod_manifest.json min_game_version is missing or invalid: {min_game_version!r}.")

mod_cs_path = mod_dir / "src" / "SlayTheRelicsExporterMod.cs"
mod_cs_text = mod_cs_path.read_text(encoding="utf-8")
expected_log = f"[SlayTheRelicsExporter] Initializing {version}"
if expected_log not in mod_cs_text:
    raise SystemExit(f"ERROR: {mod_cs_path.name} does not contain expected log string {expected_log!r}.")

workshop_path = script_dir / "workshop.json"
workshop = json.loads(workshop_path.read_text(encoding="utf-8"))
for field in ("title", "description", "changeNote"):
    if not str(workshop.get(field) or "").strip():
        raise SystemExit(f"ERROR: workshop.json field {field!r} must be non-empty.")

change_note = str(workshop["changeNote"]).strip()
if not change_note.startswith(version):
    raise SystemExit(f"ERROR: workshop.json changeNote must start with {version!r}, got {change_note!r}.")

expected_files = {"SlayTheRelicsExporter.dll", "mod_manifest.json", "LICENSE-RelicStats"}
actual_entries = {p.name for p in content_dir.iterdir()}
if actual_entries != expected_files:
    extra = sorted(actual_entries - expected_files)
    missing = sorted(expected_files - actual_entries)
    raise SystemExit(f"ERROR: steam/content/ allowlist mismatch (extra={extra}, missing={missing}).")

dll_size = (content_dir / "SlayTheRelicsExporter.dll").stat().st_size
print(
    f"[upload.sh] Validated Workshop stage: id={mod_id_text} version={version} "
    f"min_game_version={min_game_version} dll_bytes={dll_size} files={sorted(actual_entries)}"
)
PY

if [ "${stage_only}" -eq 1 ]; then
  printf '[upload.sh] Stage-only complete; skipping ModUploader upload.\n'
  exit 0
fi

cd "${SCRIPT_DIR}"
exec ModUploader upload -w .
