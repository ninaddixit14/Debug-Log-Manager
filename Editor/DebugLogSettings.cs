// ============================================================
//  DebugLogSettings.cs
//  Part of the Debug Log Manager package
//  Namespace: DebugLogManager
// ============================================================
//  Persists all user preferences across Unity sessions using
//  EditorPrefs (Editor-only key-value store, per-machine).
// ============================================================

using UnityEditor;
using UnityEngine;

namespace DebugLogManager
{
    /// <summary>
    /// All user-configurable preferences for the Debug Log Manager.
    /// Settings survive domain reloads and Unity restarts via EditorPrefs.
    /// </summary>
    [System.Serializable]
    public class DebugLogSettings
    {
        // ── EditorPrefs keys ──────────────────────────────────────────────────

        private const string KeyPrefix          = "DLM_";
        private const string KeyShowLogs        = KeyPrefix + "ShowLogs";
        private const string KeyShowWarnings    = KeyPrefix + "ShowWarnings";
        private const string KeyShowErrors      = KeyPrefix + "ShowErrors";
        private const string KeyShowAsserts     = KeyPrefix + "ShowAsserts";
        private const string KeyShowExceptions  = KeyPrefix + "ShowExceptions";
        private const string KeyShowActive      = KeyPrefix + "ShowActive";
        private const string KeyShowDisabled    = KeyPrefix + "ShowDisabled";
        private const string KeySearchQuery     = KeyPrefix + "SearchQuery";
        private const string KeyIncludePackages = KeyPrefix + "IncludePackages";
        private const string KeyAutoscanOnOpen  = KeyPrefix + "AutoscanOnOpen";
        private const string KeyStripOnBuild    = KeyPrefix + "StripOnBuild";
        private const string KeyStripLogs       = KeyPrefix + "StripLogs";
        private const string KeyStripWarnings   = KeyPrefix + "StripWarnings";
        private const string KeyStripErrors     = KeyPrefix + "StripErrors";
        private const string KeyStripAsserts    = KeyPrefix + "StripAsserts";
        private const string KeyStripExceptions = KeyPrefix + "StripExceptions";

        // ── Properties ────────────────────────────────────────────────────────

        // Filter: which types to show
        public bool ShowLogs        { get; set; }
        public bool ShowWarnings    { get; set; }
        public bool ShowErrors      { get; set; }
        public bool ShowAsserts     { get; set; }
        public bool ShowExceptions  { get; set; }

        // Filter: which states to show
        public bool ShowActive      { get; set; }
        public bool ShowDisabled    { get; set; }

        // Search
        public string SearchQuery   { get; set; }

        // Scan options
        public bool IncludePackages { get; set; }
        public bool AutoscanOnOpen  { get; set; }

        // Build strip options
        public bool StripOnBuild    { get; set; }
        public bool StripLogs       { get; set; }
        public bool StripWarnings   { get; set; }
        public bool StripErrors     { get; set; }
        public bool StripAsserts    { get; set; }
        public bool StripExceptions { get; set; }

        // ── Load / Save ───────────────────────────────────────────────────────

        /// <summary>Loads settings from EditorPrefs. Returns a new instance with defaults if not yet saved.</summary>
        public static DebugLogSettings Load()
        {
            return new DebugLogSettings
            {
                ShowLogs        = EditorPrefs.GetBool(KeyShowLogs,        true),
                ShowWarnings    = EditorPrefs.GetBool(KeyShowWarnings,    true),
                ShowErrors      = EditorPrefs.GetBool(KeyShowErrors,      true),
                ShowAsserts     = EditorPrefs.GetBool(KeyShowAsserts,     true),
                ShowExceptions  = EditorPrefs.GetBool(KeyShowExceptions,  true),
                ShowActive      = EditorPrefs.GetBool(KeyShowActive,      true),
                ShowDisabled    = EditorPrefs.GetBool(KeyShowDisabled,    true),
                SearchQuery     = EditorPrefs.GetString(KeySearchQuery,   string.Empty),
                IncludePackages = EditorPrefs.GetBool(KeyIncludePackages, false),
                AutoscanOnOpen  = EditorPrefs.GetBool(KeyAutoscanOnOpen,  false),
                StripOnBuild    = EditorPrefs.GetBool(KeyStripOnBuild,    false),
                StripLogs       = EditorPrefs.GetBool(KeyStripLogs,       true),
                StripWarnings   = EditorPrefs.GetBool(KeyStripWarnings,   false),
                StripErrors     = EditorPrefs.GetBool(KeyStripErrors,     false),
                StripAsserts    = EditorPrefs.GetBool(KeyStripAsserts,    false),
                StripExceptions = EditorPrefs.GetBool(KeyStripExceptions, false),
            };
        }

        /// <summary>Persists current settings to EditorPrefs.</summary>
        public void Save()
        {
            EditorPrefs.SetBool(KeyShowLogs,        ShowLogs);
            EditorPrefs.SetBool(KeyShowWarnings,    ShowWarnings);
            EditorPrefs.SetBool(KeyShowErrors,      ShowErrors);
            EditorPrefs.SetBool(KeyShowAsserts,     ShowAsserts);
            EditorPrefs.SetBool(KeyShowExceptions,  ShowExceptions);
            EditorPrefs.SetBool(KeyShowActive,      ShowActive);
            EditorPrefs.SetBool(KeyShowDisabled,    ShowDisabled);
            EditorPrefs.SetString(KeySearchQuery,   SearchQuery ?? string.Empty);
            EditorPrefs.SetBool(KeyIncludePackages, IncludePackages);
            EditorPrefs.SetBool(KeyAutoscanOnOpen,  AutoscanOnOpen);
            EditorPrefs.SetBool(KeyStripOnBuild,    StripOnBuild);
            EditorPrefs.SetBool(KeyStripLogs,       StripLogs);
            EditorPrefs.SetBool(KeyStripWarnings,   StripWarnings);
            EditorPrefs.SetBool(KeyStripErrors,     StripErrors);
            EditorPrefs.SetBool(KeyStripAsserts,    StripAsserts);
            EditorPrefs.SetBool(KeyStripExceptions, StripExceptions);
        }

        /// <summary>Resets all EditorPrefs keys to their defaults.</summary>
        public static void ResetAll()
        {
            string[] keys = {
                KeyShowLogs, KeyShowWarnings, KeyShowErrors, KeyShowAsserts, KeyShowExceptions,
                KeyShowActive, KeyShowDisabled, KeySearchQuery, KeyIncludePackages,
                KeyAutoscanOnOpen, KeyStripOnBuild, KeyStripLogs, KeyStripWarnings,
                KeyStripErrors, KeyStripAsserts, KeyStripExceptions
            };
            foreach (string key in keys)
                EditorPrefs.DeleteKey(key);
        }
    }
}
