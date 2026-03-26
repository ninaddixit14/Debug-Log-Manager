// ============================================================
//  DebugLogBuildProcessor.cs
//  Part of the Debug Log Manager package
//  Namespace: DebugLogManager
// ============================================================
//  Hooks into Unity's build pipeline via IPreprocessBuildWithReport.
//  When "Strip on Build" is enabled in settings, it comments out
//  (or fully removes) the selected Debug call types before the
//  build compiles — and restores them afterwards.
// ============================================================

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DebugLogManager
{
    /// <summary>
    /// Unity build pre/post processor.
    /// Runs automatically before and after every player build.
    /// </summary>
    public class DebugLogBuildProcessor : IPreprocessBuildWithReport, IPostprocessBuild
    {
        // IOrderedCallback — run early in the pipeline
        public int callbackOrder => -100;

        // We keep a snapshot of what we toggled so we can restore it
        private static List<DebugLogEntry> _strippedEntries;

        // ── Pre-build ─────────────────────────────────────────────────────────

        public void OnPreprocessBuild(BuildReport report)
        {
            DebugLogSettings settings = DebugLogSettings.Load();
            if (!settings.StripOnBuild) return;

            Debug.Log("[DebugLogManager] Build pre-processor: scanning scripts…");

            List<DebugLogEntry> allEntries = DebugLogScanner.ScanAllScripts(
                includePackages: false);

            // Build a set of types to strip
            var typesToStrip = new HashSet<DebugLogType>();
            if (settings.StripLogs)       typesToStrip.Add(DebugLogType.Log);
            if (settings.StripWarnings)   typesToStrip.Add(DebugLogType.Warning);
            if (settings.StripErrors)     typesToStrip.Add(DebugLogType.Error);
            if (settings.StripAsserts)    typesToStrip.Add(DebugLogType.Assert);
            if (settings.StripExceptions) typesToStrip.Add(DebugLogType.Exception);

            if (typesToStrip.Count == 0)
            {
                Debug.Log("[DebugLogManager] No types selected for stripping — skipping.");
                return;
            }

            // Only target active (non-commented) lines of the chosen types
            _strippedEntries = allEntries
                .Where(e => !e.IsCommentedOut && typesToStrip.Contains(e.LogType))
                .ToList();

            int count = 0;
            foreach (var type in typesToStrip)
                count += DebugLogScanner.ToggleAllOfType(_strippedEntries, type, commentOut: true);

            AssetDatabase.Refresh();

            Debug.Log($"[DebugLogManager] Stripped {count} debug line(s) for build.");
        }

        // ── Post-build ────────────────────────────────────────────────────────

        public void OnPostprocessBuild(BuildTarget target, string path)
        {
            RestoreStrippedEntries();
        }

        // ── Restore helper (also called if build fails mid-way) ───────────────

        [InitializeOnLoadMethod]
        private static void RegisterDomainReloadRestore()
        {
            // If Unity reloads the domain (e.g. compile error during build)
            // we still want to restore the stripped lines.
            AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;
        }

        private static void OnBeforeAssemblyReload()
        {
            // This only matters if we have entries that were stripped but not yet restored
            // (i.e. a crash or compile error interrupted the build post-process step).
            RestoreStrippedEntries();
        }

        private static void RestoreStrippedEntries()
        {
            if (_strippedEntries == null || _strippedEntries.Count == 0) return;

            int restored = 0;
            foreach (var entry in _strippedEntries)
            {
                if (entry.IsCommentedOut)
                {
                    if (DebugLogScanner.ToggleEntry(entry))
                        restored++;
                }
            }

            _strippedEntries = null;

            if (restored > 0)
            {
                AssetDatabase.Refresh();
                Debug.Log($"[DebugLogManager] Restored {restored} debug line(s) after build.");
            }
        }
    }
}
