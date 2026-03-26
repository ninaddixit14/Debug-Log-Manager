# Changelog

All notable changes to **Debug Log Manager** will be documented in this file.  
Format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).  
This project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.2.0] — 2025-05-01

### Added
- **Theme system** — five built-in colour themes: Dark, Dracula, Nord, Solarized, Light.
  - Theme selector in the title bar (always visible) and in the Settings tab.
  - Selected theme persists per-machine via `EditorPrefs`.
- **Folder grouping mode** — new "Folder" group view with breadcrumb-style path headers
  alongside the existing Assembly and File modes.
- **Collapsible file sub-groups** — within Assembly and Folder views, each file now has its
  own collapsible ▶/▼ row.
- **Confirmation dialogs** for all Bulk toggle actions (shows exact count affected before
  executing; silently no-ops if nothing would change).
- **Per-type coloured bulk buttons** — tinted in the matching log-type colour.
- `DebugLogScannerTests` — NUnit EditMode test suite covering resolver, toggle, and bulk logic.

### Changed
- Group headers now show a file-count badge alongside the active/disabled/total stats.
- Entry rows now indent based on nesting level (Assembly → File → entry).
- Status bar now shows a divider line above it.
- Solarized theme rebuilt from authentic Solarized Dark palette with improved contrast.
- Light theme now uses a cooler grey page background with white card depth.

### Fixed
- `EnsureTheme()` no longer re-allocates styles on every `OnGUI` frame.

---

## [1.1.0] — 2025-03-10

### Added
- Scan result caching to `Library/` — window loads instantly on re-open.
- `DebugLogCacheInvalidator` (`AssetPostprocessor`) automatically marks the cache dirty
  whenever a `.cs` file is imported, modified, or deleted.
- Stale-cache warning banner with one-click rescan.
- Progress bar during scan.

### Changed
- `ScanAllScripts` now accepts an `onProgress` callback so callers can abort early.

---

## [1.0.0] — 2025-01-15

### Added
- Initial release.
- Scan all `.cs` files under `Assets/` (optionally `Packages/`) for Debug calls.
- Per-entry Enable / Disable toggle (comments out / uncomments the line in-source).
- Bulk toggle by type (Log, Warning, Error, Assert, Exception).
- Build-time strip via `IPreprocessBuildWithReport` — comments out selected types before
  build, restores afterwards; also restores on domain reload if build fails mid-way.
- Settings tab: scan options, cache management, build strip type selection, reset-to-defaults.
- About tab with usage guide.
- `EditorPrefs`-backed settings — survive domain reloads and Unity restarts.
