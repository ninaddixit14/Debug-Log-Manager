// ============================================================
//  DebugLogScanner.cs
//  Part of the Debug Log Manager package
//  Namespace: DebugLogManager
// ============================================================
//  Responsible for:
//   • Discovering all .cs files in the project
//   • Detecting Debug.Log / LogWarning / LogError / LogAssert /
//     LogException calls (both active and commented-out)
//   • Toggling individual lines or entire type groups
//   • Exposing progress callbacks for long scans
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace DebugLogManager
{
    /// <summary>
    /// Static service that scans and mutates C# script files.
    /// All file I/O is UTF-8 and preserves original line endings.
    /// </summary>
    public static class DebugLogScanner
    {
        // ── Constants ─────────────────────────────────────────────────────────

        /// <summary>
        /// We skip any path that contains this segment to avoid the plugin
        /// scanning and accidentally disabling its own code.
        /// </summary>
        private const string SelfFolderSegment = "DebugLogManager";

        // ── Regex ─────────────────────────────────────────────────────────────
        // Each pattern optionally matches a leading // so we can detect lines
        // that have already been commented out by this tool.

        private static readonly Regex RxLog = new Regex(
            @"(//\s*)?Debug\.Log\s*\(",
            RegexOptions.Compiled);

        private static readonly Regex RxWarning = new Regex(
            @"(//\s*)?Debug\.LogWarning\s*\(",
            RegexOptions.Compiled);

        private static readonly Regex RxError = new Regex(
            @"(//\s*)?Debug\.LogError\s*\(",
            RegexOptions.Compiled);

        private static readonly Regex RxAssert = new Regex(
            @"(//\s*)?Debug\.Assert\s*\(",
            RegexOptions.Compiled);

        private static readonly Regex RxException = new Regex(
            @"(//\s*)?Debug\.LogException\s*\(",
            RegexOptions.Compiled);

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>
        /// Scans every .cs file under Assets/ (and Packages/ if requested).
        /// </summary>
        /// <param name="includePackages">Also scan files inside the Packages/ folder.</param>
        /// <param name="onProgress">
        ///   Optional progress callback: (currentFile, totalFiles, fileName).
        ///   Return <c>false</c> from this callback to abort the scan early.
        /// </param>
        /// <returns>All found entries, sorted by file then line number.</returns>
        public static List<DebugLogEntry> ScanAllScripts(
            bool includePackages = false,
            Func<int, int, string, bool> onProgress = null)
        {
            var results = new List<DebugLogEntry>();

            string assetsRoot = Application.dataPath;                    // …/Assets
            string projectRoot = Path.GetDirectoryName(assetsRoot);      // …/

            var searchRoots = new List<string> { assetsRoot };
            if (includePackages)
            {
                string packagesRoot = Path.Combine(projectRoot, "Packages");
                if (Directory.Exists(packagesRoot))
                    searchRoots.Add(packagesRoot);
            }

            // Collect all .cs files first so we can show accurate progress
            var allFiles = new List<string>();
            foreach (string root in searchRoots)
                allFiles.AddRange(Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories));

            // Assembly resolver — one instance shared across all files for efficient caching
            var assemblyResolver = new DebugLogAssemblyResolver();

            int total = allFiles.Count;
            for (int i = 0; i < total; i++)
            {
                string filePath = allFiles[i];

                // Skip our own plugin files
                if (filePath.Replace('\\', '/').Contains("/" + SelfFolderSegment + "/"))
                    continue;

                string fileName = Path.GetFileName(filePath);

                // Fire progress callback; abort if it returns false
                if (onProgress != null && !onProgress(i, total, fileName))
                    break;

                ScanFile(filePath, projectRoot, results, assemblyResolver);
            }

            // Sort: file name → line number
            results.Sort((a, b) =>
            {
                int c = string.Compare(a.FileName, b.FileName, StringComparison.OrdinalIgnoreCase);
                return c != 0 ? c : a.LineNumber.CompareTo(b.LineNumber);
            });

            return results;
        }

        /// <summary>
        /// Toggles a single entry between commented-out and active.
        /// Updates the entry object in place on success.
        /// Returns <c>true</c> if the file was modified successfully.
        /// </summary>
        public static bool ToggleEntry(DebugLogEntry entry)
        {
            if (entry == null) throw new ArgumentNullException("entry");

            string[] lines = SafeReadLines(entry.FilePath);
            if (lines == null) return false;

            int idx = entry.LineNumber - 1;
            if (idx < 0 || idx >= lines.Length)
            {
                Debug.LogError($"[DebugLogManager] Line {entry.LineNumber} is out of range in '{entry.FilePath}'.");
                return false;
            }

            string original = lines[idx];
            lines[idx] = entry.IsCommentedOut
                ? Uncomment(original)
                : Comment(original);

            if (!SafeWriteLines(entry.FilePath, lines)) return false;

            // Update the in-memory entry so the window reflects the change immediately
            entry.IsCommentedOut  = !entry.IsCommentedOut;
            entry.LineContent     = lines[idx];
            return true;
        }

        /// <summary>
        /// Toggles all entries of the specified type.
        /// </summary>
        /// <param name="entries">The full list of entries (from a scan).</param>
        /// <param name="type">Which type to target.</param>
        /// <param name="commentOut"><c>true</c> → disable; <c>false</c> → enable.</param>
        /// <returns>Number of entries that were actually changed.</returns>
        public static int ToggleAllOfType(
            List<DebugLogEntry> entries,
            DebugLogType type,
            bool commentOut)
        {
            if (entries == null) return 0;

            // Group by file path to minimise file read/write operations
            var byFile = new Dictionary<string, List<DebugLogEntry>>();
            foreach (var entry in entries)
            {
                if (entry.LogType != type) continue;
                if (entry.IsCommentedOut == commentOut) continue; // already in target state

                if (!byFile.ContainsKey(entry.FilePath))
                    byFile[entry.FilePath] = new List<DebugLogEntry>();

                byFile[entry.FilePath].Add(entry);
            }

            int changed = 0;

            foreach (var kv in byFile)
            {
                string filePath = kv.Key;
                string[] lines = SafeReadLines(filePath);
                if (lines == null) continue;

                foreach (var entry in kv.Value)
                {
                    int idx = entry.LineNumber - 1;
                    if (idx < 0 || idx >= lines.Length) continue;

                    lines[idx] = commentOut
                        ? Comment(lines[idx])
                        : Uncomment(lines[idx]);

                    entry.IsCommentedOut = commentOut;
                    entry.LineContent    = lines[idx];
                    changed++;
                }

                SafeWriteLines(filePath, lines);
            }

            return changed;
        }

        /// <summary>
        /// Permanently removes (does NOT comment out) all active debug calls of every
        /// type from every file. Used by the build pre-processor as a nuclear option.
        /// DESTRUCTIVE — back up first.
        /// </summary>
        public static int StripAllDebugCalls(List<DebugLogEntry> entries)
        {
            if (entries == null) return 0;

            var byFile = new Dictionary<string, List<DebugLogEntry>>();
            foreach (var entry in entries)
            {
                if (entry.IsCommentedOut) continue;
                if (!byFile.ContainsKey(entry.FilePath))
                    byFile[entry.FilePath] = new List<DebugLogEntry>();
                byFile[entry.FilePath].Add(entry);
            }

            int stripped = 0;

            foreach (var kv in byFile)
            {
                string[] lines = SafeReadLines(kv.Key);
                if (lines == null) continue;

                // Process in reverse order so line indices remain valid
                var sortedDesc = new List<DebugLogEntry>(kv.Value);
                sortedDesc.Sort((a, b) => b.LineNumber.CompareTo(a.LineNumber));

                foreach (var entry in sortedDesc)
                {
                    int idx = entry.LineNumber - 1;
                    if (idx < 0 || idx >= lines.Length) continue;
                    lines[idx] = string.Empty;
                    stripped++;
                }

                SafeWriteLines(kv.Key, lines);
            }

            return stripped;
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private static void ScanFile(
            string filePath,
            string projectRoot,
            List<DebugLogEntry> results,
            DebugLogAssemblyResolver assemblyResolver)
        {
            string[] lines = SafeReadLines(filePath);
            if (lines == null) return;

            string fileName     = Path.GetFileName(filePath);
            string relativePath = MakeRelative(filePath, projectRoot);
            string assemblyName = assemblyResolver.Resolve(filePath);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                DebugLogType? type = DetectType(line);
                if (type == null) continue;

                bool isCommented = line.TrimStart().StartsWith("//", StringComparison.Ordinal);

                results.Add(new DebugLogEntry
                {
                    FilePath       = filePath,
                    RelativePath   = relativePath,
                    FileName       = fileName,
                    AssemblyName   = assemblyName,
                    LineNumber     = i + 1,
                    LineContent    = line,
                    LogType        = type.Value,
                    IsCommentedOut = isCommented
                });
            }
        }

        private static DebugLogType? DetectType(string line)
        {
            // Order matters: check more-specific patterns before generic Log
            if (RxException.IsMatch(line)) return DebugLogType.Exception;
            if (RxAssert.IsMatch(line))    return DebugLogType.Assert;
            if (RxError.IsMatch(line))     return DebugLogType.Error;
            if (RxWarning.IsMatch(line))   return DebugLogType.Warning;
            if (RxLog.IsMatch(line))       return DebugLogType.Log;
            return null;
        }

        /// <summary>Adds // before the non-whitespace content, preserving indentation.</summary>
        private static string Comment(string line)
        {
            string trimmed = line.TrimStart();
            if (trimmed.StartsWith("//", StringComparison.Ordinal))
                return line; // already commented

            string indent = line.Substring(0, line.Length - trimmed.Length);
            return indent + "// " + trimmed;
        }

        /// <summary>Removes the leading // (and optional space) while preserving indentation.</summary>
        private static string Uncomment(string line)
        {
            string trimmed = line.TrimStart();
            if (!trimmed.StartsWith("//", StringComparison.Ordinal))
                return line; // not commented

            string indent = line.Substring(0, line.Length - trimmed.Length);
            string withoutSlashes = trimmed.StartsWith("// ", StringComparison.Ordinal)
                ? trimmed.Substring(3)
                : trimmed.Substring(2);

            return indent + withoutSlashes;
        }

        private static string[] SafeReadLines(string path)
        {
            try
            {
                return File.ReadAllLines(path, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DebugLogManager] Cannot read '{path}': {ex.Message}");
                return null;
            }
        }

        private static bool SafeWriteLines(string path, string[] lines)
        {
            try
            {
                File.WriteAllLines(path, lines, System.Text.Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DebugLogManager] Cannot write '{path}': {ex.Message}");
                return false;
            }
        }

        private static string MakeRelative(string absolutePath, string projectRoot)
        {
            absolutePath = absolutePath.Replace('\\', '/');
            projectRoot  = projectRoot.Replace('\\', '/');
            if (!projectRoot.EndsWith("/")) projectRoot += "/";
            return absolutePath.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase)
                ? absolutePath.Substring(projectRoot.Length)
                : absolutePath;
        }
    }
}
