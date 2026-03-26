# Debug Log Manager

A Unity Editor tool for scanning, filtering, toggling, and bulk-managing every
`Debug.Log`, `LogWarning`, `LogError`, `Assert`, and `LogException` call across
your project — without ever deleting code.

---

## Features

| Feature | Details |
|---|---|
| **Scan** | Discovers all debug calls in `Assets/` (optionally `Packages/`) |
| **Toggle** | Comment-out or restore individual lines with one click |
| **Bulk toggle** | Enable or disable all calls of a type across every file |
| **Grouping** | Assembly · Folder (breadcrumb) · File — all collapsible |
| **Filtering** | Filter by type (Log / Warn / Error / Assert / Exception) and state (Active / Disabled) |
| **Search** | Full-text search across file name, path, and line content |
| **Themes** | Dark · Dracula · Nord · Solarized · Light — persisted per-machine |
| **Cache** | Scan results cached in `Library/` — instant re-open, auto-invalidated on `.cs` save |
| **Build strip** | Pre-build hook comments out selected types; restores after build (even on failure) |
| **Tests** | NUnit EditMode test suite included |

---

## Requirements

- Unity **2020.3 LTS** or later
- No additional dependencies

---

## Installation

### Option A — Unity Package Manager (local disk)

1. Clone or download this repository.
2. In Unity, open **Window → Package Manager**.
3. Click **＋ → Add package from disk…**
4. Navigate to the `com.devtools.debuglogmanager` folder and select `package.json`.

### Option B — Unity Package Manager (git URL)

1. In Unity, open **Window → Package Manager**.
2. Click **＋ → Add package from git URL…**
3. Enter:
   ```
   https://github.com/ninaddixit14/debug-log-manager.git
   ```

### Option C — Copy into Assets

Copy the `com.devtools.debuglogmanager` folder anywhere under your project's
`Packages/` directory (not `Assets/`). Unity will detect and import it automatically.

---

## Quick Start

1. Open the window via **Tools → Debug Log Manager**.
2. Click **⟳ Scan Scripts** to discover all debug calls.
3. Use the **filter bar** to focus on specific types or states.
4. Use **Group by** (Assembly / Folder / File) to organise results.
5. Click ▶/▼ on any group or file header to collapse it.
6. Click **Disable / Enable** on a row to toggle that single line.
7. Use **Bulk** buttons to toggle all calls of a type at once (confirmation required).

---

## Build Stripping

Enable in **Settings → Build Strip Options**.

When active, the build pre-processor automatically comments out the selected call
types immediately before Unity compiles the player build, then restores them
afterwards. Your source files are never permanently modified.

**Safety net:** if Unity crashes or a compile error interrupts the build, a
domain-reload hook restores any stripped lines before recompilation begins.

---

## Themes

Switch themes from the title bar dropdown or **Settings → Theme**.

| Theme | Background | Accent |
|---|---|---|
| Dark | Deep navy | Blue |
| Dracula | Dark purple | Purple / Pink |
| Nord | Arctic grey-blue | Frost blue |
| Solarized | Authentic Solarized Dark teal | Cyan |
| Light | Warm off-white | Vivid blue |

---

## Package Layout

```
com.devtools.debuglogmanager/
├── package.json                          ← UPM manifest
├── CHANGELOG.md
├── LICENSE.md
├── README.md
├── Editor/
│   ├── DebugLogManager.Editor.asmdef     ← Editor-only assembly
│   ├── DebugLogManagerWindow.cs          ← EditorWindow (UI + themes)
│   ├── DebugLogScanner.cs                ← File scanner & toggler
│   ├── DebugLogEntry.cs                  ← Data model
│   ├── DebugLogSettings.cs               ← EditorPrefs persistence
│   ├── DebugLogCache.cs                  ← Disk cache + invalidator
│   ├── DebugLogAssemblyResolver.cs       ← .asmdef walker
│   └── DebugLogBuildProcessor.cs         ← Pre/post build hooks
├── Runtime/
│   └── DebugLogManager.Runtime.asmdef    ← Empty runtime assembly
├── Tests/
│   └── Editor/
│       ├── DebugLogManager.Tests.Editor.asmdef
│       └── DebugLogScannerTests.cs       ← NUnit EditMode tests
└── Documentation~/
    └── (offline docs, not imported by Unity)
```

---

## Running Tests

1. Open **Window → General → Test Runner**.
2. Select the **EditMode** tab.
3. Click **Run All** (or expand `DebugLogManager.Tests` to run individual tests).

---

## Contributing

Pull requests are welcome. Please open an issue first to discuss significant changes.

---

## License

MIT — see [LICENSE.md](LICENSE.md).
