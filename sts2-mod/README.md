# Slay the Relics Exporter — Slay the Spire 2

A mod that exports game state to the [Slay the Relics](https://dashboard.twitch.tv/extensions/ebkycs9lir8pbic2r0b7wa6bg6n7ua) Twitch extension, allowing viewers to see tooltips for relics, potions, cards, and more.

## Install

1. Install the Twitch extension on your channel: <https://dashboard.twitch.tv/extensions/ebkycs9lir8pbic2r0b7wa6bg6n7ua>
2. Subscribe to the mod on the Workshop: <https://steamcommunity.com/sharedfiles/filedetails/?id=3751631894>

## Building from source

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Slay the Spire 2 installed via Steam

### Setup

Create a `Directory.Build.props` file in `sts2-mod/SlayTheRelicsExporter/` pointing to your game's data directory:

```xml
<Project>
  <PropertyGroup>
    <STS2GameDir>path/to/data/dir</STS2GameDir>
  </PropertyGroup>
</Project>
```

The data directory contains `sts2.dll`, `0Harmony.dll`, and `GodotSharp.dll`. Typical locations:

- **Windows:** `<Steam library>/steamapps/common/Slay the Spire 2/data_sts2_windows_x86_64`
- **macOS:** `<Steam library>/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/Resources/data_sts2_macos_arm64`
- **Linux:** `<Steam library>/steamapps/common/Slay the Spire 2/data_sts2_linuxbsd_x86_64`

### Build

```sh
cd sts2-mod/SlayTheRelicsExporter
dotnet build
```

The output DLL (`bin/Debug/net9.0/SlayTheRelicsExporter.dll`) and `mod_manifest.json` need to be copied inside the mods directory (see Install above). (Rename mod_manifest.json.example to SlayTheRelicsExporter.json)

## First time setup

- Launch Slay the Spire 2 with mods enabled
- The mod will automatically open your browser to authenticate with Twitch on first launch
- After logging in, you can close the browser tab — the mod will start exporting game state automatically
- If you previously used the STS1 mod, your credentials will be migrated automatically

## Configuration

A native settings panel is built into the game under **Main Menu / Settings → Mods → SlayTheRelicsExporter** (no external mod dependencies required):

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| Poll Interval | Slider (200–5000 ms) | 1000 ms | How often game state is sent to the backend |
| Stream Delay | Slider (0–10000 ms) | 150 ms | Stream encoding delay — aligns extension output with what viewers see |
| Connect with Twitch | Button | — | Triggers Twitch OAuth flow, with live connection status indicator |

- Settings and credentials are persisted inside the game's isolated `ModStorage` folder (`user://<platform>/<userId>/mod_data/slaytherelicsexporter-.../data/config.json`). Existing configurations from `%AppData%/SlayTheRelicsExporter/config.json` (and `config.dev.json`) are migrated automatically on first launch using non-destructive, checksum-verified copy-on-miss so legacy files remain untouched.

## Notes

- In order for the extension to be properly visually aligned with the game, the game capture has to perfectly fill the whole stream (as if you had the game fullscreen)
- If the extension is out of sync with the stream, you may need to configure a delay

## Troubleshooting
- The game logs are accessible at `%AppData%/SlayTheSpire2/logs/godot.log` (Windows) or `~/Library/Application Support/SlayTheSpire2/godot.log` (macOS). Check for any error messages related to `SlayTheRelicsExporter`.

## Automated Verification

Live Profile 3 mod verification tests live under [`verify-suite/`](./verify-suite) and drive STS2 via `sts2-mcp --mode verify`:

```bash
# Offline MCP client unit tests (no game required)
make verify-sts2-mod-unit

# Live Profile 3 verification suite (stdio sts2-mcp)
make verify-sts2-mod

# Target an already running verify-mode HTTP server
STS2_MCP_URL=http://127.0.0.1:49102 make verify-sts2-mod

# Also probe a local backend /health endpoint
STR_BACKEND_URL=http://127.0.0.1:8080 make verify-sts2-mod
```

The live suite checks mod loading and Harmony patches, `StreSettingsPanel`, built-in Relic Stats hover tips (`Shuriken`, `Pen Nib`, `Tungsten Rod`, `White Beast Statue`), Dread mode boss buff tips and creature hitboxes, and runtime invariants.

When connecting an interactive coding agent for verification, enable only `sts2 --mode verify` (not `play` alongside it, since `verify` is a superset and connecting both duplicates 37 tools), toggle MCP servers at conversation boundaries to preserve prompt caches, and enforce per-call or scoped authorisation on destructive `verify` tools (process control, hot reload, console execution) inside sandboxed hosts.

## Third-Party Licences
- Built-in Relic Stats functionality is derived in part from [StsRelicStats](https://github.com/ForgottenArbiter/StsRelicStats) by ForgottenArbiter, licensed under the MIT License (see [LICENSE-RelicStats](SlayTheRelicsExporter/src/RelicStats/LICENSE-RelicStats)).
