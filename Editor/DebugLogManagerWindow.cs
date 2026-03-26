// ============================================================
//  DebugLogManagerWindow.cs
//  Part of the Debug Log Manager package
//  Namespace: DebugLogManager
// ============================================================
//  The main EditorWindow.
//  Open via:  Tools → Debug Log Manager
// ============================================================

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DebugLogManager
{
    // ── Theme definition ─────────────────────────────────────────────────────

    internal enum ThemePreset { Dark, Dracula, Nord, Light }

    internal struct WindowTheme
    {
        public string Name;
        public Color BG;
        public Color Panel;
        public Color PanelAlt;
        public Color Divider;
        public Color Entry;
        public Color EntryDisabled;
        public Color EntryHover;
        public Color GroupHeader;
        public Color FileHeader;
        public Color Text;
        public Color TextDim;
        public Color TextDisabled;
        public Color Accent;
        public Color AccentAlt;
        public Color CLog;
        public Color CWarn;
        public Color CError;
        public Color CAssert;
        public Color CException;
        public Color BtnEnable;
        public Color BtnDisable;

        // ── Presets ──────────────────────────────────────────────────────────

        public static WindowTheme Dark => new WindowTheme
        {
            Name = "Dark",
            BG = new Color32(22, 23, 28, 255),
            Panel = new Color32(30, 31, 38, 255),
            PanelAlt = new Color32(26, 27, 34, 255),
            Divider = new Color32(50, 52, 62, 255),
            Entry = new Color32(36, 38, 48, 255),
            EntryDisabled = new Color32(26, 27, 33, 255),
            EntryHover = new Color32(44, 46, 58, 255),
            GroupHeader = new Color32(18, 19, 26, 255),
            FileHeader = new Color32(28, 30, 40, 255),
            Text = new Color32(210, 212, 226, 255),
            TextDim = new Color32(130, 133, 155, 255),
            TextDisabled = new Color32(70, 73, 90, 255),
            Accent = new Color32(72, 140, 255, 255),
            AccentAlt = new Color32(130, 80, 255, 255),
            CLog = new Color32(100, 190, 255, 255),
            CWarn = new Color32(255, 200, 50, 255),
            CError = new Color32(255, 90, 90, 255),
            CAssert = new Color32(190, 120, 255, 255),
            CException = new Color32(255, 140, 60, 255),
            BtnEnable = new Color32(45, 160, 80, 255),
            BtnDisable = new Color32(180, 55, 55, 255),
        };

        public static WindowTheme Dracula => new WindowTheme
        {
            Name = "Dracula",
            BG = new Color32(24, 25, 37, 255),
            Panel = new Color32(33, 34, 51, 255),
            PanelAlt = new Color32(28, 29, 44, 255),
            Divider = new Color32(68, 71, 90, 255),
            Entry = new Color32(40, 42, 58, 255),
            EntryDisabled = new Color32(30, 31, 44, 255),
            EntryHover = new Color32(52, 55, 74, 255),
            GroupHeader = new Color32(20, 21, 33, 255),
            FileHeader = new Color32(38, 40, 58, 255),
            Text = new Color32(248, 248, 242, 255),
            TextDim = new Color32(150, 152, 170, 255),
            TextDisabled = new Color32(80, 82, 100, 255),
            Accent = new Color32(189, 147, 249, 255),   // purple
            AccentAlt = new Color32(255, 121, 198, 255),   // pink
            CLog = new Color32(139, 233, 253, 255),   // cyan
            CWarn = new Color32(241, 250, 140, 255),   // yellow
            CError = new Color32(255, 85, 85, 255),   // red
            CAssert = new Color32(189, 147, 249, 255),   // purple
            CException = new Color32(255, 184, 108, 255),   // orange
            BtnEnable = new Color32(80, 250, 123, 255),   // green
            BtnDisable = new Color32(255, 85, 85, 255),
        };

        public static WindowTheme Nord => new WindowTheme
        {
            Name = "Nord",
            BG = new Color32(36, 41, 51, 255),
            Panel = new Color32(46, 52, 64, 255),
            PanelAlt = new Color32(40, 46, 57, 255),
            Divider = new Color32(67, 76, 94, 255),
            Entry = new Color32(59, 66, 82, 255),
            EntryDisabled = new Color32(46, 52, 64, 255),
            EntryHover = new Color32(68, 76, 93, 255),
            GroupHeader = new Color32(36, 41, 51, 255),
            FileHeader = new Color32(46, 52, 64, 255),
            Text = new Color32(216, 222, 233, 255),
            TextDim = new Color32(144, 153, 172, 255),
            TextDisabled = new Color32(90, 100, 115, 255),
            Accent = new Color32(136, 192, 208, 255),   // frost blue
            AccentAlt = new Color32(129, 161, 193, 255),
            CLog = new Color32(136, 192, 208, 255),
            CWarn = new Color32(235, 203, 139, 255),
            CError = new Color32(191, 97, 106, 255),
            CAssert = new Color32(180, 142, 173, 255),
            CException = new Color32(208, 135, 112, 255),
            BtnEnable = new Color32(163, 190, 140, 255),
            BtnDisable = new Color32(191, 97, 106, 255),
        };

        //public static WindowTheme Solarized => new WindowTheme
        //{
        //    // Solarized Dark — authentic palette with better visual contrast
        //    Name = "Solarized",
        //    BG = new Color32(0, 43, 54, 255),   // base03
        //    Panel = new Color32(7, 54, 66, 255),   // base02
        //    PanelAlt = new Color32(0, 43, 54, 255),   // base03
        //    Divider = new Color32(42, 78, 88, 255),   // base01 (darker dividers)
        //    Entry = new Color32(7, 54, 66, 255),   // base02
        //    EntryDisabled = new Color32(0, 36, 47, 255),   // below base03
        //    EntryHover = new Color32(24, 76, 96, 255),   // brightened base02
        //    GroupHeader = new Color32(0, 29, 40, 255),   // deep teal
        //    FileHeader = new Color32(7, 54, 66, 255),   // base02
        //    Text = new Color32(147, 161, 161, 255),   // base1 — readable on dark teal
        //    TextDim = new Color32(88, 110, 117, 255),   // base01
        //    TextDisabled = new Color32(50, 78, 88, 255),   // muted
        //    Accent = new Color32(42, 161, 212, 255),   // cyan — bright & punchy
        //    AccentAlt = new Color32(108, 113, 196, 255),   // violet
        //    CLog = new Color32(42, 161, 212, 255),   // cyan
        //    CWarn = new Color32(181, 137, 0, 255),   // yellow
        //    CError = new Color32(220, 50, 47, 255),   // red
        //    CAssert = new Color32(108, 113, 196, 255),   // violet
        //    CException = new Color32(203, 75, 22, 255),   // orange
        //    BtnEnable = new Color32(133, 153, 0, 255),   // green
        //    BtnDisable = new Color32(220, 50, 47, 255),   // red
        //};

        public static WindowTheme Light => new WindowTheme
        {
            // Light — warm off-white with clear card depth and rich type accents
            Name = "Light",
            BG = new Color32(236, 237, 242, 255),   // warm cool-grey page
            Panel = new Color32(248, 249, 252, 255),   // near-white panels
            PanelAlt = new Color32(228, 230, 238, 255),   // slightly darker alt panels
            Divider = new Color32(196, 199, 214, 255),   // visible but soft
            Entry = new Color32(255, 255, 255, 255),   // crisp white cards
            EntryDisabled = new Color32(238, 239, 245, 255),   // dimmed card
            EntryHover = new Color32(226, 232, 255, 255),   // soft blue tint on hover
            GroupHeader = new Color32(210, 214, 228, 255),   // clearly darker group rows
            FileHeader = new Color32(222, 226, 240, 255),   // file sub-header
            Text = new Color32(28, 30, 45, 255),   // near-black — high contrast
            TextDim = new Color32(88, 95, 120, 255),   // medium slate
            TextDisabled = new Color32(158, 162, 180, 255),   // light slate
            Accent = new Color32(58, 112, 230, 255),   // vivid blue
            AccentAlt = new Color32(110, 60, 210, 255),   // vivid purple
            CLog = new Color32(22, 96, 200, 255),   // deep blue
            CWarn = new Color32(172, 110, 0, 255),   // amber — dark enough on white
            CError = new Color32(196, 30, 38, 255),   // saturated red
            CAssert = new Color32(110, 50, 190, 255),   // violet
            CException = new Color32(186, 80, 10, 255),   // burnt orange
            BtnEnable = new Color32(22, 128, 56, 255),   // forest green
            BtnDisable = new Color32(196, 30, 38, 255),   // red
        };

        public static WindowTheme FromPreset(ThemePreset p)
        {
            switch (p)
            {
                case ThemePreset.Dracula: return Dracula;
                case ThemePreset.Nord: return Nord;
                //case ThemePreset.Solarized: return Solarized;
                case ThemePreset.Light: return Light;
                default: return Dark;
            }
        }
    }

    // ── Window ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Main editor window for Debug Log Manager.
    /// Provides scan, filter, search, toggle, bulk-toggle, theme, and settings tabs.
    /// </summary>
    public class DebugLogManagerWindow : EditorWindow
    {
        // ── Menu ──────────────────────────────────────────────────────────────

        [MenuItem("Tools/Debug Log Manager", priority = 50)]
        public static void ShowWindow()
        {
            var w = GetWindow<DebugLogManagerWindow>();
            w.titleContent = new GUIContent(
                " Debug Log Manager",
                EditorGUIUtility.IconContent("d_UnityEditor.ConsoleWindow").image);
            w.minSize = new Vector2(640, 480);
            w.Show();
        }

        // ── State ─────────────────────────────────────────────────────────────

        private List<DebugLogEntry> _entries = new List<DebugLogEntry>();
        private List<DebugLogEntry> _filtered = new List<DebugLogEntry>();
        private DebugLogSettings _settings;
        private Vector2 _scrollPos;
        private bool _hasScanned;
        private bool _isScanning;
        private float _scanProgress;
        private string _scanProgressFile = string.Empty;
        private string _statusMessage = string.Empty;
        private double _statusClearTime;

        // Grouping
        private enum GroupMode { Folder, Assembly, File }
        private GroupMode _groupMode = GroupMode.Assembly;

        // Collapsed state — key is either assembly name or folder path
        private readonly Dictionary<string, bool> _collapsedGroups = new Dictionary<string, bool>();
        // Collapsed file sub-groups inside assembly/folder view
        private readonly Dictionary<string, bool> _collapsedFiles = new Dictionary<string, bool>();

        // Tabs
        private enum Tab { Logs, Settings, About }
        private Tab _activeTab = Tab.Logs;

        // Theme
        private ThemePreset _themePreset = ThemePreset.Dark;
        private WindowTheme T;   // active theme shorthand

        // Style cache
        private bool _stylesReady;
        private GUIStyle _styleTitle;
        private GUIStyle _styleSubLabel;
        private GUIStyle _styleCode;
        private GUIStyle _styleTab;
        private GUIStyle _styleTabActive;
        private GUIStyle _stylePill;
        private GUIStyle _styleGroupHeader;
        private GUIStyle _styleFileHeader;
        private GUIStyle _styleHelpBox;

        // Textures per-theme
        private Texture2D _texEntry;
        private Texture2D _texEntryDisabled;

        // EditorPrefs key for theme
        private const string PrefTheme = "DLM_Theme";

        // Auto-rescan debounce — seconds to wait after last toggle before rescanning
        private const double RescanDelay = 1.5;
        private double _rescanScheduledAt = -1;

        // ── Unity messages ────────────────────────────────────────────────────

        private void OnEnable()
        {
            _themePreset = (ThemePreset)EditorPrefs.GetInt(PrefTheme, 0);
            T = WindowTheme.FromPreset(_themePreset);
            _settings = DebugLogSettings.Load();

            EditorApplication.update += OnEditorUpdate;

            var cached = DebugLogCache.TryLoad(_settings.IncludePackages);
            if (cached != null)
            {
                _entries = cached;
                _hasScanned = true;
                RebuildFilteredList();
                string ts = DebugLogCache.LastScanTime;
                string dirty = DebugLogCache.IsDirty ? "  ⚠ Scripts changed — rescan recommended." : "";
                SetStatus($"Loaded {_entries.Count} cached entries from {ts}.{dirty}");
            }
            else if (_settings.AutoscanOnOpen)
            {
                RunScan();
            }
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
            _settings?.Save();
            EditorPrefs.SetInt(PrefTheme, (int)_themePreset);
            DestroyTextures();
        }

        private void OnGUI()
        {
            EnsureTheme();
            EnsureStyles();
            EnsureTextures();
            ClearStatusIfExpired();

            // Full-window background
            EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height), T.BG);

            DrawTitleBar();
            DrawTabs();
            DrawDivider();

            switch (_activeTab)
            {
                case Tab.Logs: DrawLogsTab(); break;
                case Tab.Settings: DrawSettingsTab(); break;
                case Tab.About: DrawAboutTab(); break;
            }

            DrawStatusBar();
        }

        // ── Title bar ─────────────────────────────────────────────────────────

        private void DrawTitleBar()
        {
            // Gradient-ish header panel
            Rect headerBg = GUILayoutUtility.GetRect(0, position.width, 52, 52, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(headerBg, T.Panel);
            // Subtle accent line on top
            EditorGUI.DrawRect(new Rect(headerBg.x, headerBg.y, headerBg.width, 2), T.Accent);

            GUILayout.BeginHorizontal(GUILayout.Height(0)); // height already consumed
            GUILayout.Space(16);

            // Title
            GUILayout.BeginVertical();
            GUILayout.Space(14);
            GUI.color = T.Text;
            GUILayout.Label("⚙  Debug Log Manager", _styleTitle);
            GUI.color = Color.white;
            GUILayout.EndVertical();

            GUILayout.FlexibleSpace();

            // Stats pills
            if (_hasScanned && _entries.Count > 0)
            {
                GUILayout.BeginVertical();
                GUILayout.Space(16);
                GUILayout.BeginHorizontal();
                DrawStatPill($"● {CountType(DebugLogType.Log)}", T.CLog, "Logs");
                GUILayout.Space(4);
                DrawStatPill($"▲ {CountType(DebugLogType.Warning)}", T.CWarn, "Warnings");
                GUILayout.Space(4);
                DrawStatPill($"✕ {CountType(DebugLogType.Error)}", T.CError, "Errors");
                GUILayout.Space(4);
                DrawStatPill($"◆ {CountType(DebugLogType.Assert)}", T.CAssert, "Asserts");
                GUILayout.Space(4);
                DrawStatPill($"— {_entries.Count(e => e.IsCommentedOut)}", T.TextDisabled, "Disabled");
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
                GUILayout.Space(8);
            }

            // Theme switcher (compact dropdown)
            GUILayout.BeginVertical();
            GUILayout.Space(16);
            GUILayout.BeginHorizontal();
            GUI.color = T.TextDim;
            GUILayout.Label("Theme:", _styleSubLabel, GUILayout.Width(46));
            GUI.color = Color.white;

            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = T.AccentAlt * 0.3f;
            ThemePreset newPreset = (ThemePreset)EditorGUILayout.EnumPopup(
                _themePreset,
                GUILayout.Width(90), GUILayout.Height(20));
            GUI.backgroundColor = prevBg;

            if (newPreset != _themePreset)
            {
                _themePreset = newPreset;
                T = WindowTheme.FromPreset(_themePreset);
                _stylesReady = false;
                DestroyTextures();
                Repaint();
            }
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.Space(8);

            // Scan button
            GUILayout.BeginVertical();
            GUILayout.Space(14);
            prevBg = GUI.backgroundColor;
            GUI.backgroundColor = _isScanning ? T.TextDim : T.Accent;
            GUI.color = _isScanning ? T.TextDim : Color.white;
            if (GUILayout.Button(
                    _isScanning ? "  Scanning…" : "  ⟳  Scan Scripts",
                    GUILayout.Height(26), GUILayout.Width(140)))
            {
                if (!_isScanning) RunScan();
            }
            GUI.backgroundColor = prevBg;
            GUI.color = Color.white;
            GUILayout.EndVertical();

            GUILayout.Space(16);
            GUILayout.EndHorizontal();

            // Scan progress bar
            if (_isScanning)
            {
                Rect pbRect = GUILayoutUtility.GetRect(position.width, 3);
                EditorGUI.DrawRect(pbRect, T.Panel);
                EditorGUI.DrawRect(new Rect(pbRect.x, pbRect.y, pbRect.width * _scanProgress, pbRect.height), T.Accent);
                Repaint();
            }
        }

        // ── Tabs ──────────────────────────────────────────────────────────────

        private void DrawTabs()
        {
            Rect tabBg = GUILayoutUtility.GetRect(0, position.width, 30, 30, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(tabBg, T.PanelAlt);

            GUILayout.BeginHorizontal(GUILayout.Height(0));
            GUILayout.Space(10);
            DrawTabButton("  📋  Logs", Tab.Logs);
            DrawTabButton("  ⚙  Settings", Tab.Settings);
            DrawTabButton("  ℹ  About", Tab.About);
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }

        private void DrawTabButton(string label, Tab tab)
        {
            bool isActive = _activeTab == tab;
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = isActive ? T.Accent * 0.3f : Color.clear;
            GUI.color = isActive ? T.Text : T.TextDim;

            GUIStyle s = isActive ? _styleTabActive : _styleTab;
            if (GUILayout.Button(label, s, GUILayout.Height(28), GUILayout.MinWidth(90)))
                _activeTab = tab;

            GUI.backgroundColor = prevBg;
            GUI.color = Color.white;

            // Active indicator line
            if (isActive)
            {
                Rect r = GUILayoutUtility.GetLastRect();
                EditorGUI.DrawRect(new Rect(r.x, r.yMax - 2, r.width, 2), T.Accent);
            }
        }

        // ── Logs tab ──────────────────────────────────────────────────────────

        private void DrawLogsTab()
        {
            DrawFilterBar();
            DrawSearchBar();
            DrawBulkActionBar();
            DrawDivider();

            if (!_hasScanned)
            {
                DrawEmptyState("No scan yet",
                    "Click  ⟳ Scan Scripts  to search all C# files for Debug calls.");
                return;
            }

            // Stale-cache banner
            if (DebugLogCache.IsDirty)
            {
                Rect br = GUILayoutUtility.GetRect(0, position.width, 28, 28, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(br, new Color(0.45f, 0.30f, 0.05f));
                GUI.color = new Color(1f, 0.8f, 0.2f);
                GUI.Label(new Rect(br.x + 10, br.y + 6, br.width - 120, 18),
                    "⚠  Scripts changed since last scan — results may be outdated.",
                    EditorStyles.miniLabel);
                GUI.color = Color.white;
                Color prevBg2 = GUI.backgroundColor;
                GUI.backgroundColor = new Color(0.6f, 0.35f, 0.05f);
                if (GUI.Button(new Rect(br.xMax - 110, br.y + 4, 100, 20), "Rescan Now"))
                    RunScan();
                GUI.backgroundColor = prevBg2;
            }

            if (_entries.Count == 0)
            {
                DrawEmptyState("All clean! ✓", "No debug calls were found in your project.");
                return;
            }

            RebuildFilteredList();

            if (_filtered.Count == 0)
            {
                DrawEmptyState("No matches", "Try adjusting your filters or search query.");
                return;
            }

            // Count row + group mode selector
            GUILayout.BeginHorizontal(GUILayout.Height(24));
            GUILayout.Space(14);
            GUI.color = T.TextDim;
            GUILayout.Label($"Showing {_filtered.Count} of {_entries.Count} entries", _styleSubLabel);
            GUI.color = Color.white;
            GUILayout.FlexibleSpace();

            GUI.color = T.TextDim;
            GUILayout.Label("Group by:", _styleSubLabel, GUILayout.Width(58));
            GUI.color = Color.white;

            DrawGroupModeButton("Assembly", GroupMode.Assembly);
            DrawGroupModeButton("Folder", GroupMode.Folder);
            DrawGroupModeButton("File", GroupMode.File);

            GUILayout.Space(14);
            GUILayout.EndHorizontal();
            GUILayout.Space(2);

            _scrollPos = GUILayout.BeginScrollView(_scrollPos, GUILayout.ExpandHeight(true));

            switch (_groupMode)
            {
                case GroupMode.Assembly: DrawGroupedByAssembly(); break;
                case GroupMode.Folder: DrawGroupedByFolder(); break;
                case GroupMode.File: DrawGroupedByFile(); break;
            }

            GUILayout.Space(12);
            GUILayout.EndScrollView();
        }

        private void DrawGroupModeButton(string label, GroupMode mode)
        {
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = _groupMode == mode ? T.Accent * 0.35f : Color.clear;
            GUI.color = _groupMode == mode ? T.Text : T.TextDim;
            if (GUILayout.Button(label, _styleTab, GUILayout.Height(22)))
                _groupMode = mode;
            GUI.backgroundColor = prevBg;
            GUI.color = Color.white;
        }

        // ── Group: Assembly ───────────────────────────────────────────────────

        private void DrawGroupedByAssembly()
        {
            var assemblyOrder = new List<string>();
            var byAssembly = new Dictionary<string, List<DebugLogEntry>>();

            foreach (var e in _filtered)
            {
                string asmName = e.AssemblyName ?? "Assembly-CSharp";
                if (!byAssembly.ContainsKey(asmName))
                {
                    byAssembly[asmName] = new List<DebugLogEntry>();
                    assemblyOrder.Add(asmName);
                }
                byAssembly[asmName].Add(e);
            }

            foreach (string asmName in assemblyOrder)
            {
                var asmEntries = byAssembly[asmName];
                bool collapsed = DrawAssemblyGroupHeader(asmName, asmEntries);
                if (collapsed) continue;

                // Sub-group by file within the assembly
                var fileOrder = new List<string>();
                var byFile = new Dictionary<string, List<DebugLogEntry>>();
                foreach (var e in asmEntries)
                {
                    if (!byFile.ContainsKey(e.FilePath))
                    {
                        byFile[e.FilePath] = new List<DebugLogEntry>();
                        fileOrder.Add(e.FilePath);
                    }
                    byFile[e.FilePath].Add(e);
                }

                foreach (string fp in fileOrder)
                {
                    var fileEntries = byFile[fp];
                    bool fileKey = GetFileCollapsed(fp);
                    DrawFileSubGroupHeader(fileEntries[0], fileEntries, indent: 20, ref fileKey);
                    SetFileCollapsed(fp, fileKey);
                    if (!fileKey)
                    {
                        foreach (var entry in fileEntries)
                            DrawEntryRow(entry, indent: 30);
                    }
                }
                GUILayout.Space(6);
            }
        }

        // ── Group: Folder ─────────────────────────────────────────────────────

        private void DrawGroupedByFolder()
        {
            // Group by top-level folder (first segment after Assets/ or Packages/)
            var folderOrder = new List<string>();
            var byFolder = new Dictionary<string, List<DebugLogEntry>>();

            foreach (var e in _filtered)
            {
                string folder = GetFolderGroup(e.RelativePath);
                if (!byFolder.ContainsKey(folder))
                {
                    byFolder[folder] = new List<DebugLogEntry>();
                    folderOrder.Add(folder);
                }
                byFolder[folder].Add(e);
            }

            foreach (string folder in folderOrder)
            {
                var folderEntries = byFolder[folder];
                bool collapsed = DrawFolderGroupHeader(folder, folderEntries);
                if (collapsed) continue;

                // Sub-group by file within folder
                var fileOrder = new List<string>();
                var byFile = new Dictionary<string, List<DebugLogEntry>>();
                foreach (var e in folderEntries)
                {
                    if (!byFile.ContainsKey(e.FilePath))
                    {
                        byFile[e.FilePath] = new List<DebugLogEntry>();
                        fileOrder.Add(e.FilePath);
                    }
                    byFile[e.FilePath].Add(e);
                }

                foreach (string fp in fileOrder)
                {
                    var fileEntries = byFile[fp];
                    bool fileKey = GetFileCollapsed(fp);
                    DrawFileSubGroupHeader(fileEntries[0], fileEntries, indent: 20, ref fileKey);
                    SetFileCollapsed(fp, fileKey);
                    if (!fileKey)
                    {
                        foreach (var entry in fileEntries)
                            DrawEntryRow(entry, indent: 30);
                    }
                }
                GUILayout.Space(6);
            }
        }

        // ── Group: File ───────────────────────────────────────────────────────

        private void DrawGroupedByFile()
        {
            var fileOrder = new List<string>();
            var byFile = new Dictionary<string, List<DebugLogEntry>>();

            foreach (var e in _filtered)
            {
                if (!byFile.ContainsKey(e.FilePath))
                {
                    byFile[e.FilePath] = new List<DebugLogEntry>();
                    fileOrder.Add(e.FilePath);
                }
                byFile[e.FilePath].Add(e);
            }

            foreach (string fp in fileOrder)
            {
                var fileEntries = byFile[fp];
                bool fileKey = GetFileCollapsed(fp);
                DrawFileSubGroupHeader(fileEntries[0], fileEntries, indent: 14, ref fileKey);
                SetFileCollapsed(fp, fileKey);
                if (!fileKey)
                {
                    foreach (var entry in fileEntries)
                        DrawEntryRow(entry, indent: 22);
                }
                GUILayout.Space(2);
            }
        }

        // ── Group header: Assembly ────────────────────────────────────────────

        private bool DrawAssemblyGroupHeader(string asmName, List<DebugLogEntry> entries)
        {
            if (!_collapsedGroups.ContainsKey(asmName))
                _collapsedGroups[asmName] = false;

            bool collapsed = _collapsedGroups[asmName];

            int total = entries.Count;
            int disabled = entries.Count(e => e.IsCommentedOut);
            int active = total - disabled;

            Rect hr = GUILayoutUtility.GetRect(0, position.width, 26, 26, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(hr, T.GroupHeader);

            // Accent left bar
            EditorGUI.DrawRect(new Rect(hr.x, hr.y, 3, hr.height), T.Accent);

            // Arrow
            string arrow = collapsed ? "▶" : "▼";
            GUI.color = T.Accent;
            if (GUI.Button(new Rect(hr.x + 8, hr.y + 5, 16, 16), arrow, EditorStyles.label))
                _collapsedGroups[asmName] = !collapsed;
            GUI.color = Color.white;

            // Assembly icon + name
            GUI.color = T.Accent;
            GUI.Label(new Rect(hr.x + 26, hr.y + 5, 280, 16), $"⬡  {asmName}", _styleGroupHeader);
            GUI.color = Color.white;

            // File count badge
            int fileCount = entries.Select(e => e.FilePath).Distinct().Count();
            DrawInlineTag(new Rect(hr.x + 26 + 280, hr.y + 7, 72, 14), $"{fileCount} files", T.AccentAlt);

            // Stat counts (right-aligned)
            float statX = hr.xMax - 210;
            DrawTypeCountBar(hr, statX, active, disabled, total);

            EditorGUI.DrawRect(new Rect(hr.x, hr.yMax - 1, hr.width, 1), T.Divider);

            return _collapsedGroups[asmName];
        }

        // ── Group header: Folder ──────────────────────────────────────────────

        private bool DrawFolderGroupHeader(string folder, List<DebugLogEntry> entries)
        {
            string key = "folder:" + folder;
            if (!_collapsedGroups.ContainsKey(key))
                _collapsedGroups[key] = false;

            bool collapsed = _collapsedGroups[key];

            int total = entries.Count;
            int disabled = entries.Count(e => e.IsCommentedOut);
            int active = total - disabled;

            Rect hr = GUILayoutUtility.GetRect(0, position.width, 26, 26, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(hr, T.GroupHeader);

            // Accent left bar (slightly different hue to distinguish from assembly)
            EditorGUI.DrawRect(new Rect(hr.x, hr.y, 3, hr.height), T.AccentAlt);

            string arrow = collapsed ? "▶" : "▼";
            GUI.color = T.AccentAlt;
            if (GUI.Button(new Rect(hr.x + 8, hr.y + 5, 16, 16), arrow, EditorStyles.label))
                _collapsedGroups[key] = !collapsed;
            GUI.color = Color.white;

            // Breadcrumb-style folder display
            string[] parts = folder.Replace('\\', '/').Split('/');
            float curX = hr.x + 26;
            for (int i = 0; i < parts.Length; i++)
            {
                bool isLast = (i == parts.Length - 1);
                GUI.color = isLast ? T.AccentAlt : T.TextDim;
                float partW = Mathf.Min(EditorStyles.miniLabel.CalcSize(new GUIContent(parts[i])).x + 4, 180);
                GUI.Label(new Rect(curX, hr.y + 5, partW, 16), parts[i], _styleGroupHeader);
                curX += partW;
                if (!isLast)
                {
                    GUI.color = T.TextDisabled;
                    GUI.Label(new Rect(curX, hr.y + 5, 12, 16), "/", EditorStyles.miniLabel);
                    curX += 12;
                }
            }
            GUI.color = Color.white;

            // File count badge
            int fileCount = entries.Select(e => e.FilePath).Distinct().Count();
            DrawInlineTag(new Rect(curX + 6, hr.y + 7, 66, 14), $"{fileCount} files", T.AccentAlt);

            DrawTypeCountBar(hr, hr.xMax - 210, active, disabled, total);
            EditorGUI.DrawRect(new Rect(hr.x, hr.yMax - 1, hr.width, 1), T.Divider);

            return _collapsedGroups[key];
        }

        // ── File sub-group header ─────────────────────────────────────────────

        private void DrawFileSubGroupHeader(
            DebugLogEntry representative,
            List<DebugLogEntry> entries,
            int indent,
            ref bool collapsed)
        {
            int total = entries.Count;
            int disabled = entries.Count(e => e.IsCommentedOut);
            int active = total - disabled;

            Rect hr = GUILayoutUtility.GetRect(0, position.width, 22, 22, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(hr, T.FileHeader);

            // Collapse toggle
            string arrow = collapsed ? "▶" : "▼";
            GUI.color = T.TextDim;
            if (GUI.Button(new Rect(hr.x + indent, hr.y + 4, 14, 14), arrow, EditorStyles.label))
                collapsed = !collapsed;
            GUI.color = Color.white;

            // File icon + name
            GUI.color = T.Text;
            GUI.Label(new Rect(hr.x + indent + 16, hr.y + 4, 220, 14),
                $"📄  {representative.FileName}", _styleFileHeader);
            GUI.color = Color.white;

            // Relative path truncated
            string shortPath = representative.RelativePath ?? string.Empty;
            if (shortPath.Length > 55) shortPath = "…" + shortPath.Substring(shortPath.Length - 52);
            GUI.color = T.TextDisabled;
            GUI.Label(new Rect(hr.x + indent + 242, hr.y + 4, 200, 14), shortPath, EditorStyles.miniLabel);
            GUI.color = Color.white;

            // Type pip summary (small colored squares for each entry type)
            float pipX = hr.xMax - 210;
            DrawTypeCountBar(hr, pipX, active, disabled, total);

            EditorGUI.DrawRect(new Rect(hr.x, hr.yMax - 1, hr.width, 1), T.Divider * 0.6f);
        }

        // ── Entry row ─────────────────────────────────────────────────────────

        private void DrawEntryRow(DebugLogEntry entry, int indent = 24)
        {
            Color typeColor = GetTypeColor(entry.LogType);
            bool disabled = entry.IsCommentedOut;

            Rect cardRect = GUILayoutUtility.GetRect(0, position.width, 50, 50, GUILayout.ExpandWidth(true));

            bool hovered = cardRect.Contains(Event.current.mousePosition);
            Color cardBg = disabled
                ? (hovered ? T.EntryDisabled + new Color(0.03f, 0.03f, 0.04f) : T.EntryDisabled)
                : (hovered ? T.EntryHover : T.Entry);

            EditorGUI.DrawRect(cardRect, cardBg);

            // Colored left stripe
            EditorGUI.DrawRect(
                new Rect(cardRect.x + indent, cardRect.y + 3, 3, cardRect.height - 6),
                disabled ? T.TextDisabled : typeColor);

            float x = cardRect.x + indent + 12;
            float y = cardRect.y;
            float bw = 140;   // button column width
            float cw = cardRect.width - x - bw - 10;

            // ── Type badge ──
            GUI.color = disabled ? T.TextDisabled : typeColor;
            GUI.Label(new Rect(x, y + 6, 64, 16), entry.TypeLabel, EditorStyles.miniBoldLabel);
            GUI.color = Color.white;

            // ── Line number pill ──
            DrawInlineTag(new Rect(x + 64, y + 8, 58, 14), $":{entry.LineNumber}", T.TextDim * 1.2f);

            // ── Code preview ──
            GUI.color = disabled ? T.TextDisabled : T.Text;
            GUI.Label(new Rect(x, y + 26, cw, 18), entry.Preview, _styleCode);
            GUI.color = Color.white;

            // ── Right: relative path ──
            GUI.color = T.TextDim;
            string shortPath = entry.RelativePath ?? string.Empty;
            if (shortPath.Length > 50) shortPath = "…" + shortPath.Substring(shortPath.Length - 47);
            GUI.Label(new Rect(x + 126, y + 7, cw - 126, 14), shortPath, EditorStyles.miniLabel);
            GUI.color = Color.white;

            // ── Buttons ──
            float btnY = y + (cardRect.height - 22) / 2f;
            float btnRight = cardRect.x + cardRect.width - 10;

            // Open in IDE
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = T.Panel;
            GUI.color = T.TextDim;
            if (GUI.Button(new Rect(btnRight - 26, btnY, 22, 22),
                    new GUIContent("↗", "Open in IDE at this line")))
            {
                UnityEditorInternal.InternalEditorUtility.OpenFileAtLineExternal(
                    entry.FilePath, entry.LineNumber);
            }
            GUI.color = Color.white;

            // Toggle button
            bool isOff = entry.IsCommentedOut;
            string btnLabel = isOff ? "Enable" : "Disable";
            Color btnColor = isOff ? T.BtnEnable : T.BtnDisable;
            GUI.backgroundColor = btnColor * 0.7f;
            if (GUI.Button(new Rect(btnRight - 100, btnY, 70, 22), btnLabel))
            {
                string actionLabel = $"{(isOff ? "Enable" : "Disable")} {entry.FileName}:{entry.LineNumber}";
                var record = DebugLogUndoStack.Instance.BeginRecord(new[] { entry }, actionLabel);
                if (DebugLogScanner.ToggleEntry(entry))
                {
                    DebugLogUndoStack.Instance.CommitRecord(record);
                    SetStatus($"[{(entry.IsCommentedOut ? "Disabled" : "Enabled")}] {entry.FileName}:{entry.LineNumber}");
                    ScheduleRescan();
                    Repaint();
                }
            }
            GUI.backgroundColor = prevBg;

            // Bottom divider
            EditorGUI.DrawRect(
                new Rect(cardRect.x, cardRect.yMax - 1, cardRect.width, 1),
                T.Divider * 0.5f);

            if (hovered) Repaint();
        }

        // ── Filter bar ────────────────────────────────────────────────────────

        private void DrawFilterBar()
        {
            Rect barBg = GUILayoutUtility.GetRect(0, position.width, 32, 32, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(barBg, T.PanelAlt);

            GUILayout.BeginHorizontal(GUILayout.Height(0));
            GUILayout.Space(14);

            GUI.color = T.TextDim;
            GUILayout.Label("Type:", _styleSubLabel, GUILayout.Width(36));
            GUI.color = Color.white;

            bool changed = false;

            bool showLogs = _settings.ShowLogs;
            bool showWarnings = _settings.ShowWarnings;
            bool showErrors = _settings.ShowErrors;
            bool showAsserts = _settings.ShowAsserts;
            bool showExceptions = _settings.ShowExceptions;
            bool showActive = _settings.ShowActive;
            bool showDisabled = _settings.ShowDisabled;

            changed |= DrawFilterToggle("● Log", ref showLogs, T.CLog);
            changed |= DrawFilterToggle("▲ Warn", ref showWarnings, T.CWarn);
            changed |= DrawFilterToggle("✕ Error", ref showErrors, T.CError);
            changed |= DrawFilterToggle("◆ Assert", ref showAsserts, T.CAssert);
            changed |= DrawFilterToggle("⚡ Exception", ref showExceptions, T.CException);

            GUILayout.Space(12);
            GUI.color = T.TextDim;
            GUILayout.Label("State:", _styleSubLabel, GUILayout.Width(40));
            GUI.color = Color.white;
            changed |= DrawFilterToggle("Active", ref showActive, T.BtnEnable);
            changed |= DrawFilterToggle("Disabled", ref showDisabled, T.BtnDisable);

            _settings.ShowLogs = showLogs;
            _settings.ShowWarnings = showWarnings;
            _settings.ShowErrors = showErrors;
            _settings.ShowAsserts = showAsserts;
            _settings.ShowExceptions = showExceptions;
            _settings.ShowActive = showActive;
            _settings.ShowDisabled = showDisabled;

            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            if (changed) _settings.Save();
        }

        // ── Search bar ────────────────────────────────────────────────────────

        private void DrawSearchBar()
        {
            GUILayout.BeginHorizontal(GUILayout.Height(26));
            GUILayout.Space(14);

            GUI.color = T.TextDim;
            GUILayout.Label("🔍", GUILayout.Width(18));
            GUI.color = Color.white;

            EditorGUI.BeginChangeCheck();
            _settings.SearchQuery = GUILayout.TextField(
                _settings.SearchQuery ?? string.Empty,
                GUILayout.ExpandWidth(true), GUILayout.Height(22));
            if (EditorGUI.EndChangeCheck()) _settings.Save();

            if (!string.IsNullOrEmpty(_settings.SearchQuery))
            {
                Color prevBg = GUI.backgroundColor;
                GUI.backgroundColor = T.BtnDisable * 0.4f;
                if (GUILayout.Button("✕", GUILayout.Width(22), GUILayout.Height(22)))
                {
                    _settings.SearchQuery = string.Empty;
                    _settings.Save();
                    GUI.FocusControl(null);
                }
                GUI.backgroundColor = prevBg;
            }
            GUILayout.Space(14);
            GUILayout.EndHorizontal();
            GUILayout.Space(2);
        }

        // ── Bulk action bar ───────────────────────────────────────────────────

        private void DrawBulkActionBar()
        {
            if (!_hasScanned || _entries.Count == 0) return;

            Rect barBg = GUILayoutUtility.GetRect(0, position.width, 28, 28, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(barBg, T.PanelAlt);

            GUILayout.BeginHorizontal(GUILayout.Height(0));
            GUILayout.Space(14);
            GUI.color = T.TextDim;
            GUILayout.Label("Bulk:", _styleSubLabel, GUILayout.Width(36));
            GUI.color = Color.white;

            DrawBulkButton("⊘ Logs Off", T.BtnDisable, () => BulkToggle(DebugLogType.Log, true));
            GUILayout.Space(2);
            DrawBulkButton("✓ Logs On", T.BtnEnable, () => BulkToggle(DebugLogType.Log, false));
            GUILayout.Space(6);
            DrawBulkButton("⊘ Warns Off", T.BtnDisable, () => BulkToggle(DebugLogType.Warning, true));
            GUILayout.Space(2);
            DrawBulkButton("✓ Warns On", T.BtnEnable, () => BulkToggle(DebugLogType.Warning, false));
            GUILayout.Space(6);
            DrawBulkButton("⊘ Errors Off", T.BtnDisable, () => BulkToggle(DebugLogType.Error, true));
            GUILayout.Space(2);
            DrawBulkButton("✓ Errors On", T.BtnEnable, () => BulkToggle(DebugLogType.Error, false));

            GUILayout.FlexibleSpace();

            // ── Undo / Redo ──
            var undoStack = DebugLogUndoStack.Instance;
            Color prevBg2 = GUI.backgroundColor;

            EditorGUI.BeginDisabledGroup(!undoStack.CanUndo);
            GUI.backgroundColor = undoStack.CanUndo ? T.Accent * 0.45f : T.Panel * 0.5f;
            string undoTip = undoStack.CanUndo ? $"Undo: {undoStack.UndoDescription}" : "Nothing to undo";
            if (GUILayout.Button(new GUIContent("↩ Undo", undoTip), GUILayout.Height(22), GUILayout.Width(72)))
            {
                string msg = undoStack.Undo(_entries);
                RebuildFilteredList();
                SetStatus(msg);
                ScheduleRescan();
                Repaint();
            }
            EditorGUI.EndDisabledGroup();

            GUILayout.Space(2);

            EditorGUI.BeginDisabledGroup(!undoStack.CanRedo);
            GUI.backgroundColor = undoStack.CanRedo ? T.AccentAlt * 0.45f : T.Panel * 0.5f;
            string redoTip = undoStack.CanRedo ? $"Redo: {undoStack.RedoDescription}" : "Nothing to redo";
            if (GUILayout.Button(new GUIContent("↪ Redo", redoTip), GUILayout.Height(22), GUILayout.Width(72)))
            {
                string msg = undoStack.Redo(_entries);
                RebuildFilteredList();
                SetStatus(msg);
                ScheduleRescan();
                Repaint();
            }
            EditorGUI.EndDisabledGroup();

            GUI.backgroundColor = prevBg2;
            GUILayout.Space(8);
            GUILayout.EndHorizontal();
            GUILayout.Space(2);
        }

        // ── Settings tab ──────────────────────────────────────────────────────

        private void DrawSettingsTab()
        {
            _scrollPos = GUILayout.BeginScrollView(_scrollPos);
            GUILayout.Space(16);

            DrawSettingsSection("🎨  Theme", () =>
            {
                GUILayout.Space(4);
                GUILayout.BeginHorizontal();
                foreach (ThemePreset p in System.Enum.GetValues(typeof(ThemePreset)))
                {
                    bool isActive = _themePreset == p;
                    Color prevBg = GUI.backgroundColor;
                    GUI.backgroundColor = isActive ? T.Accent * 0.4f : T.Panel;
                    GUI.color = isActive ? T.Text : T.TextDim;

                    if (GUILayout.Button(p.ToString(), GUILayout.Height(28), GUILayout.MinWidth(90)))
                    {
                        _themePreset = p;
                        T = WindowTheme.FromPreset(p);
                        _stylesReady = false;
                        DestroyTextures();
                        EditorPrefs.SetInt(PrefTheme, (int)p);
                        Repaint();
                    }
                    GUI.backgroundColor = prevBg;
                    GUI.color = Color.white;
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                GUILayout.Space(4);
                GUI.color = T.TextDim;
                GUILayout.Label("Choose a colour theme for the window. Your choice is saved per-machine.",
                    EditorStyles.wordWrappedMiniLabel);
                GUI.color = Color.white;
            });

            GUILayout.Space(12);

            DrawSettingsSection("🔍  Scan Options", () =>
            {
                EditorGUI.BeginChangeCheck();
                _settings.IncludePackages = EditorGUILayout.Toggle(
                    new GUIContent("Scan Packages/ folder",
                        "Also scan C# files inside the Packages/ directory."),
                    _settings.IncludePackages);
                _settings.AutoscanOnOpen = EditorGUILayout.Toggle(
                    new GUIContent("Auto-scan on open",
                        "Run a scan automatically every time the window is opened."),
                    _settings.AutoscanOnOpen);
                if (EditorGUI.EndChangeCheck()) _settings.Save();
            });

            GUILayout.Space(12);

            DrawSettingsSection("🗃  Scan Cache", () =>
            {
                string ts = DebugLogCache.LastScanTime;
                string dirty = DebugLogCache.IsDirty ? "  ⚠ Stale" : "  ✓ Up to date";
                EditorGUILayout.HelpBox(
                    ts != null
                        ? $"Last scan: {ts}{dirty}\n\nResults are cached in Library/ so the window loads instantly. Cache is auto-invalidated when any .cs file changes."
                        : "No cache found. Click  ⟳ Scan Scripts  to create one.",
                    MessageType.None);
                GUILayout.Space(4);
                Color prevBg = GUI.backgroundColor;
                GUI.backgroundColor = T.BtnDisable * 0.45f;
                if (GUILayout.Button("Clear Cache", GUILayout.Height(24)))
                {
                    DebugLogCache.Clear();
                    _entries.Clear();
                    _filtered.Clear();
                    _hasScanned = false;
                    SetStatus("Cache cleared — click Scan Scripts to rebuild.");
                }
                GUI.backgroundColor = prevBg;
            });

            GUILayout.Space(12);

            DrawSettingsSection("🏗  Build Strip Options", () =>
            {
                EditorGUI.BeginChangeCheck();
                EditorGUILayout.HelpBox(
                    "When enabled, selected debug call types are automatically commented out " +
                    "before a build and restored afterwards. Source files are never permanently modified.",
                    MessageType.Info);

                _settings.StripOnBuild = EditorGUILayout.Toggle(
                    new GUIContent("Strip debug calls on build"), _settings.StripOnBuild);

                EditorGUI.BeginDisabledGroup(!_settings.StripOnBuild);
                GUILayout.Space(4);
                GUILayout.Label("Strip which types:", EditorStyles.boldLabel);
                _settings.StripLogs = EditorGUILayout.Toggle("Debug.Log", _settings.StripLogs);
                _settings.StripWarnings = EditorGUILayout.Toggle("Debug.LogWarning", _settings.StripWarnings);
                _settings.StripErrors = EditorGUILayout.Toggle("Debug.LogError", _settings.StripErrors);
                _settings.StripAsserts = EditorGUILayout.Toggle("Debug.Assert", _settings.StripAsserts);
                _settings.StripExceptions = EditorGUILayout.Toggle("Debug.LogException", _settings.StripExceptions);
                EditorGUI.EndDisabledGroup();

                if (EditorGUI.EndChangeCheck()) _settings.Save();
            });

            GUILayout.Space(12);

            DrawSettingsSection("⚠  Reset", () =>
            {
                GUILayout.Space(4);
                Color prevBg = GUI.backgroundColor;
                GUI.backgroundColor = T.BtnDisable * 0.6f;
                if (GUILayout.Button("Reset All Settings to Defaults", GUILayout.Height(28)))
                {
                    if (EditorUtility.DisplayDialog("Reset Settings",
                            "This will reset all Debug Log Manager preferences. Are you sure?",
                            "Reset", "Cancel"))
                    {
                        DebugLogSettings.ResetAll();
                        _settings = DebugLogSettings.Load();
                        SetStatus("Settings reset to defaults.");
                    }
                }
                GUI.backgroundColor = prevBg;
            });

            GUILayout.Space(16);
            GUILayout.EndScrollView();
        }

        private void DrawSettingsSection(string title, System.Action content)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(14);
            GUILayout.BeginVertical();

            GUI.color = T.Text;
            GUILayout.Label(title, EditorStyles.boldLabel);
            GUI.color = Color.white;

            EditorGUI.DrawRect(GUILayoutUtility.GetRect(0, 1, GUILayout.ExpandWidth(true)), T.Divider);
            GUILayout.Space(6);
            content?.Invoke();
            GUILayout.EndVertical();
            GUILayout.Space(14);
            GUILayout.EndHorizontal();
        }

        // ── About tab ─────────────────────────────────────────────────────────

        private void DrawAboutTab()
        {
            GUILayout.Space(24);
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical(GUILayout.MaxWidth(560));

            GUI.color = T.Text;
            GUILayout.Label("Debug Log Manager", _styleTitle);
            GUI.color = T.TextDim;
            GUILayout.Label("Version 1.2.0  •  Unity 2020.3+", _styleSubLabel);
            GUI.color = Color.white;

            GUILayout.Space(16);

            EditorGUILayout.HelpBox(
                "Debug Log Manager lets you scan all C# scripts in your Unity project and " +
                "selectively enable or disable Debug.Log, LogWarning, LogError, Assert, and " +
                "LogException calls — without deleting any code.\n\n" +
                "Build stripping automatically comments out chosen call types before a build " +
                "and restores them after, keeping your source clean.\n\n" +
                "Settings are persisted per-machine via EditorPrefs.",
                MessageType.None);

            GUILayout.Space(16);
            GUI.color = T.Text;
            GUILayout.Label("How to use:", EditorStyles.boldLabel);
            GUI.color = Color.white;
            GUILayout.Space(4);

            string[] steps = {
                "1.  Click  ⟳ Scan Scripts  to discover all debug calls.",
                "2.  Use the filter bar to focus on specific types or states.",
                "3.  Use the Group by selector: Assembly / Folder / File.",
                "4.  Click ▶/▼ on group headers to collapse or expand them.",
                "5.  Click Disable / Enable on individual lines to toggle them.",
                "6.  Use Bulk actions to toggle all calls of a type at once.",
                "7.  Enable  Strip on Build  in Settings to auto-strip before shipping.",
                "8.  Switch themes from the title bar or the Settings tab."
            };

            foreach (string step in steps)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Space(8);
                GUI.color = T.TextDim;
                GUILayout.Label(step, _styleSubLabel);
                GUI.color = Color.white;
                GUILayout.EndHorizontal();
                GUILayout.Space(3);
            }

            GUILayout.Space(20);
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = T.Accent * 0.5f;
            if (GUILayout.Button("View Documentation on GitHub", GUILayout.Height(30)))
                Application.OpenURL("https://github.com/ninaddixit14/debug-log-manager");
            GUI.backgroundColor = prevBg;

            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }

        // ── Status bar ────────────────────────────────────────────────────────

        private void DrawStatusBar()
        {
            EditorGUI.DrawRect(
                new Rect(0, position.height - 22, position.width, 22),
                T.Panel);
            EditorGUI.DrawRect(
                new Rect(0, position.height - 23, position.width, 1),
                T.Divider);

            if (!string.IsNullOrEmpty(_statusMessage))
            {
                GUI.color = T.TextDim;
                GUI.Label(
                    new Rect(14, position.height - 19, position.width - 28, 18),
                    _statusMessage, EditorStyles.miniLabel);
                GUI.color = Color.white;
            }
        }

        // ── Drawing helpers ───────────────────────────────────────────────────

        private void DrawDivider()
        {
            EditorGUI.DrawRect(GUILayoutUtility.GetRect(position.width, 1), T.Divider);
        }

        private void DrawEmptyState(string headline, string body)
        {
            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.BeginVertical();
            GUI.color = T.Text;
            GUILayout.Label(headline, _styleTitle);
            GUI.color = T.TextDim;
            GUILayout.Label(body, EditorStyles.wordWrappedMiniLabel);
            GUI.color = Color.white;
            GUILayout.EndVertical();
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            GUILayout.FlexibleSpace();
        }

        private void DrawStatPill(string label, Color color, string tooltip = "")
        {
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = color * 0.18f;
            GUI.color = color;
            GUILayout.Label(new GUIContent(label, tooltip), _stylePill, GUILayout.Height(20));
            GUI.color = Color.white;
            GUI.backgroundColor = prevBg;
        }

        private bool DrawFilterToggle(string label, ref bool value, Color activeColor)
        {
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = value ? activeColor * 0.3f : T.Panel * 0.8f;
            GUI.color = value ? activeColor : T.TextDim;
            bool next = GUILayout.Toggle(value, label, _stylePill, GUILayout.Height(22), GUILayout.MinWidth(60));
            GUI.backgroundColor = prevBg;
            GUI.color = Color.white;
            bool changed = next != value;
            value = next;
            return changed;
        }

        private void DrawBulkButton(string label, Color color, System.Action action)
        {
            Color prevBg = GUI.backgroundColor;
            GUI.backgroundColor = color * 0.28f;
            GUI.color = color;
            if (GUILayout.Button(label, GUILayout.Height(22)))
                action?.Invoke();
            GUI.backgroundColor = prevBg;
            GUI.color = Color.white;
        }

        /// <summary>Draws a small pill tag inline (non-layout rect).</summary>
        private void DrawInlineTag(Rect r, string text, Color color)
        {
            EditorGUI.DrawRect(r, color * 0.2f);
            GUI.color = color;
            GUI.Label(r, text, EditorStyles.centeredGreyMiniLabel);
            GUI.color = Color.white;
        }

        /// <summary>Draws a mini active/disabled/total stat string right-aligned in a header rect.</summary>
        private void DrawTypeCountBar(Rect headerRect, float startX, int active, int disabled, int total)
        {
            float w = headerRect.xMax - startX - 14;
            string text = $"{active} active  /  {disabled} off  /  {total} total";
            GUI.color = T.TextDim;
            GUI.Label(new Rect(startX, headerRect.y + 6, w, 14), text, EditorStyles.miniLabel);
            GUI.color = Color.white;
        }

        // ── Logic helpers ─────────────────────────────────────────────────────

        /// <summary>Extracts a folder group key from a relative path.</summary>
        private static string GetFolderGroup(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return "Other";
            string norm = relativePath.Replace('\\', '/');

            // Return the containing directory (not the file name)
            int lastSlash = norm.LastIndexOf('/');
            return lastSlash > 0 ? norm.Substring(0, lastSlash) : "Root";
        }

        private bool GetFileCollapsed(string filePath)
        {
            _collapsedFiles.TryGetValue(filePath, out bool v);
            return v;
        }

        private void SetFileCollapsed(string filePath, bool v)
        {
            _collapsedFiles[filePath] = v;
        }

        /// <summary>
        /// Schedules an auto-rescan to run after <see cref="RescanDelay"/> seconds.
        /// Calling this repeatedly resets the timer (debounce), so rapid toggles
        /// only produce one rescan once the user stops.
        /// </summary>
        private void ScheduleRescan()
        {
            _rescanScheduledAt = EditorApplication.timeSinceStartup + RescanDelay;
        }

        /// <summary>
        /// Polled every editor frame. Fires the pending rescan once the debounce
        /// delay has elapsed and no new toggles have been made.
        /// </summary>
        private void OnEditorUpdate()
        {
            if (_rescanScheduledAt < 0) return;
            if (EditorApplication.timeSinceStartup < _rescanScheduledAt) return;

            _rescanScheduledAt = -1;
            if (!_isScanning)
            {
                SetStatus("Auto-rescanning after changes…");
                RunScan();
            }
        }

        private void RunScan()
        {
            _isScanning = true;
            _scanProgress = 0f;
            _hasScanned = false;
            Repaint();

            _entries = DebugLogScanner.ScanAllScripts(
                includePackages: _settings.IncludePackages,
                onProgress: (current, total, name) =>
                {
                    _scanProgress = total > 0 ? (float)current / total : 0f;
                    _scanProgressFile = name;
                    return true;
                });

            DebugLogCache.Save(_entries, _settings.IncludePackages);

            _hasScanned = true;
            _isScanning = false;
            _scanProgress = 1f;

            RebuildFilteredList();

            SetStatus($"Scan complete — {_entries.Count} debug call(s) found across " +
                      $"{_entries.Select(e => e.FilePath).Distinct().Count()} file(s).");
            Repaint();
        }

        private void RebuildFilteredList()
        {
            _filtered = _entries.Where(e =>
            {
                if (e.LogType == DebugLogType.Log && !_settings.ShowLogs) return false;
                if (e.LogType == DebugLogType.Warning && !_settings.ShowWarnings) return false;
                if (e.LogType == DebugLogType.Error && !_settings.ShowErrors) return false;
                if (e.LogType == DebugLogType.Assert && !_settings.ShowAsserts) return false;
                if (e.LogType == DebugLogType.Exception && !_settings.ShowExceptions) return false;
                if (e.IsCommentedOut && !_settings.ShowDisabled) return false;
                if (!e.IsCommentedOut && !_settings.ShowActive) return false;

                if (!string.IsNullOrEmpty(_settings.SearchQuery))
                {
                    string q = _settings.SearchQuery.ToLowerInvariant();
                    if (!e.FileName.ToLowerInvariant().Contains(q) &&
                        !e.LineContent.ToLowerInvariant().Contains(q) &&
                        !e.RelativePath.ToLowerInvariant().Contains(q))
                        return false;
                }
                return true;
            }).ToList();
        }

        private void BulkToggle(DebugLogType type, bool commentOut)
        {
            // Count how many entries will actually be affected
            int affected = _entries.Count(e =>
                e.LogType == type && e.IsCommentedOut != commentOut);

            if (affected == 0)
            {
                SetStatus($"No {type} calls to {(commentOut ? "disable" : "enable")}.");
                return;
            }

            string action = commentOut ? "Disable" : "Enable";
            string typeStr = type.ToString();

            bool confirmed = EditorUtility.DisplayDialog(
                $"{action} All {typeStr} Calls?",
                $"This will {action.ToLower()} {affected} Debug.{typeStr} call(s) across your project.\n\n" +
                $"All affected lines will be {(commentOut ? "commented out" : "uncommented")} in their source files. " +
                "You can undo this action via individual toggles or by running it in reverse.",
                $"{action} {affected} Call(s)",
                "Cancel");

            if (!confirmed) return;

            // Collect only the entries that will actually change so the snapshot is minimal
            var toToggle = _entries.Where(e => e.LogType == type && e.IsCommentedOut != commentOut).ToList();
            string undoLabel = $"{action} All {typeStr} ({affected})";
            var record = DebugLogUndoStack.Instance.BeginRecord(toToggle, undoLabel);
            int changed = DebugLogScanner.ToggleAllOfType(_entries, type, commentOut);
            if (changed > 0)
            {
                DebugLogUndoStack.Instance.CommitRecord(record);
                SetStatus($"[{(commentOut ? "Disabled" : "Enabled")}] {changed} Debug.{typeStr} call(s).");
                ScheduleRescan();
                Repaint();
            }
        }

        private int CountType(DebugLogType t) => _entries.Count(e => e.LogType == t);

        private Color GetTypeColor(DebugLogType t)
        {
            switch (t)
            {
                case DebugLogType.Log: return T.CLog;
                case DebugLogType.Warning: return T.CWarn;
                case DebugLogType.Error: return T.CError;
                case DebugLogType.Assert: return T.CAssert;
                case DebugLogType.Exception: return T.CException;
                default: return T.CLog;
            }
        }

        private void SetStatus(string msg)
        {
            _statusMessage = msg;
            _statusClearTime = EditorApplication.timeSinceStartup + 7.0;
        }

        private void ClearStatusIfExpired()
        {
            if (!string.IsNullOrEmpty(_statusMessage) &&
                EditorApplication.timeSinceStartup > _statusClearTime)
            {
                _statusMessage = string.Empty;
                Repaint();
            }
        }

        // ── Style / texture init ──────────────────────────────────────────────

        private void EnsureTheme()
        {
            // Re-apply if theme was changed externally
            T = WindowTheme.FromPreset(_themePreset);
        }

        private void EnsureStyles()
        {
            if (_stylesReady) return;

            _styleTitle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 15,
                normal = { textColor = T.Text }
            };

            _styleSubLabel = new GUIStyle(EditorStyles.miniLabel)
            {
                normal = { textColor = T.TextDim }
            };

            _styleCode = new GUIStyle(EditorStyles.label)
            {
                fontSize = 10,
                wordWrap = false,
                normal = { textColor = T.Text },
                richText = false
            };

            _styleTab = new GUIStyle(EditorStyles.toolbarButton)
            {
                fontSize = 11,
                fontStyle = FontStyle.Normal,
                normal = { textColor = T.TextDim },
                padding = new RectOffset(10, 10, 4, 4)
            };

            _styleTabActive = new GUIStyle(_styleTab)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = T.Text }
            };

            _stylePill = new GUIStyle(EditorStyles.miniButton)
            {
                fontSize = 10,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(8, 8, 2, 2),
                normal = { textColor = T.Text }
            };

            _styleGroupHeader = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 11,
                normal = { textColor = T.Accent }
            };

            _styleFileHeader = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 10,
                normal = { textColor = T.Text }
            };

            _stylesReady = true;
        }

        private void EnsureTextures()
        {
            if (_texEntry != null) return;
            _texEntry = MakeTex(1, 1, T.Entry);
            _texEntryDisabled = MakeTex(1, 1, T.EntryDisabled);
        }

        private static Texture2D MakeTex(int w, int h, Color col)
        {
            var tex = new Texture2D(w, h);
            tex.SetPixel(0, 0, col);
            tex.Apply();
            return tex;
        }

        private void DestroyTextures()
        {
            if (_texEntry != null) { DestroyImmediate(_texEntry); _texEntry = null; }
            if (_texEntryDisabled != null) { DestroyImmediate(_texEntryDisabled); _texEntryDisabled = null; }
        }
    }
}