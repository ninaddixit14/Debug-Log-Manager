// ============================================================
//  DebugLogCache.cs
//  Part of the Debug Log Manager package
//  Namespace: DebugLogManager
// ============================================================
//  Caches scan results to disk (JSON) so large projects do not
//  need a full re-scan every time the window is opened.
//
//  Cache is invalidated automatically via DebugLogCacheInvalidator
//  (an AssetPostprocessor) whenever any .cs file in the project
//  is imported/modified.
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DebugLogManager
{
    /// <summary>
    /// Serialisable wrapper so JsonUtility can round-trip the entry list.
    /// </summary>
    [Serializable]
    internal class DebugLogCacheData
    {
        public string       scanTimestamp;          // ISO-8601 for display
        public bool         includePackages;
        public List<DebugLogEntryData> entries = new List<DebugLogEntryData>();
    }

    /// <summary>
    /// Plain-old-data mirror of <see cref="DebugLogEntry"/> that JsonUtility
    /// can serialise (no properties, no nullable fields).
    /// </summary>
    [Serializable]
    internal class DebugLogEntryData
    {
        public string filePath;
        public string relativePath;
        public string fileName;
        public string assemblyName;
        public int    lineNumber;
        public string lineContent;
        public int    logType;
        public bool   isCommentedOut;
    }

    /// <summary>
    /// Static service for reading and writing the scan cache.
    /// </summary>
    public static class DebugLogCache
    {
        // ── Paths ─────────────────────────────────────────────────────────────

        /// <summary>Cache file stored in Library/ (not under version control).</summary>
        private static string CacheFilePath =>
            Path.Combine(Application.dataPath, "..", "Library", "DebugLogManagerCache.json");

        /// <summary>
        /// Flag file written by <see cref="DebugLogCacheInvalidator"/> whenever a .cs
        /// file changes. Existence of this file means the cache is stale.
        /// </summary>
        internal static string DirtyFlagPath =>
            Path.Combine(Application.dataPath, "..", "Library", "DebugLogManagerDirty.flag");

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>
        /// True when a .cs file has been saved since the last successful scan.
        /// Checked by the window so it can show a "Rescan needed" banner.
        /// </summary>
        public static bool IsDirty => File.Exists(DirtyFlagPath);

        /// <summary>
        /// Timestamp string of the last successful scan, or null if no cache exists.
        /// </summary>
        public static string LastScanTime
        {
            get
            {
                var data = TryLoadRaw();
                return data?.scanTimestamp;
            }
        }

        /// <summary>
        /// Attempts to load a valid, non-dirty cache.
        /// Returns null if no cache exists, the cache is dirty, or the scan
        /// settings have changed (e.g. IncludePackages toggled).
        /// </summary>
        public static List<DebugLogEntry> TryLoad(bool includePackages)
        {
            if (IsDirty) return null;

            var data = TryLoadRaw();
            if (data == null) return null;

            // Invalidate if the scan scope changed
            if (data.includePackages != includePackages) return null;

            return Hydrate(data.entries);
        }

        /// <summary>
        /// Saves the entry list to disk and clears the dirty flag.
        /// </summary>
        public static void Save(List<DebugLogEntry> entries, bool includePackages)
        {
            try
            {
                var data = new DebugLogCacheData
                {
                    scanTimestamp  = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    includePackages = includePackages,
                    entries        = Dehydrate(entries)
                };

                string json = JsonUtility.ToJson(data, prettyPrint: false);
                File.WriteAllText(CacheFilePath, json, System.Text.Encoding.UTF8);

                // Clear the dirty flag — we are now up-to-date
                if (File.Exists(DirtyFlagPath))
                    File.Delete(DirtyFlagPath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DebugLogManager] Could not write cache: {ex.Message}");
            }
        }

        /// <summary>Deletes both the cache and dirty-flag files.</summary>
        public static void Clear()
        {
            TryDelete(CacheFilePath);
            TryDelete(DirtyFlagPath);
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private static DebugLogCacheData TryLoadRaw()
        {
            if (!File.Exists(CacheFilePath)) return null;
            try
            {
                string json = File.ReadAllText(CacheFilePath, System.Text.Encoding.UTF8);
                return JsonUtility.FromJson<DebugLogCacheData>(json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DebugLogManager] Could not read cache: {ex.Message}");
                return null;
            }
        }

        private static List<DebugLogEntry> Hydrate(List<DebugLogEntryData> raw)
        {
            var list = new List<DebugLogEntry>(raw.Count);
            foreach (var d in raw)
            {
                list.Add(new DebugLogEntry
                {
                    FilePath       = d.filePath,
                    RelativePath   = d.relativePath,
                    FileName       = d.fileName,
                    AssemblyName   = d.assemblyName,
                    LineNumber     = d.lineNumber,
                    LineContent    = d.lineContent,
                    LogType        = (DebugLogType)d.logType,
                    IsCommentedOut = d.isCommentedOut
                });
            }
            return list;
        }

        private static List<DebugLogEntryData> Dehydrate(List<DebugLogEntry> entries)
        {
            var list = new List<DebugLogEntryData>(entries.Count);
            foreach (var e in entries)
            {
                list.Add(new DebugLogEntryData
                {
                    filePath       = e.FilePath,
                    relativePath   = e.RelativePath,
                    fileName       = e.FileName,
                    assemblyName   = e.AssemblyName,
                    lineNumber     = e.LineNumber,
                    lineContent    = e.LineContent,
                    logType        = (int)e.LogType,
                    isCommentedOut = e.IsCommentedOut
                });
            }
            return list;
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch { /* best-effort */ }
        }
    }

    /// <summary>
    /// Watches for any .cs file import and marks the cache as dirty.
    /// Unity calls <see cref="OnPostprocessAllAssets"/> on every asset import.
    /// </summary>
    internal class DebugLogCacheInvalidator : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(
            string[] imported,
            string[] deleted,
            string[] moved,
            string[] movedFrom)
        {
            bool needsInvalidate = false;

            foreach (string p in imported) if (p.EndsWith(".cs")) { needsInvalidate = true; break; }
            if (!needsInvalidate)
                foreach (string p in deleted)  if (p.EndsWith(".cs")) { needsInvalidate = true; break; }
            if (!needsInvalidate)
                foreach (string p in moved)    if (p.EndsWith(".cs")) { needsInvalidate = true; break; }

            if (!needsInvalidate) return;

            try
            {
                // Writing this file is enough — IsDirty checks File.Exists()
                File.WriteAllText(DebugLogCache.DirtyFlagPath, DateTime.Now.ToString("O"));
            }
            catch { /* best-effort */ }
        }
    }
}
