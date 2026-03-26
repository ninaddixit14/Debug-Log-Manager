// ============================================================
//  DebugLogAssemblyResolver.cs
//  Part of the Debug Log Manager package
//  Namespace: DebugLogManager
// ============================================================
//  Resolves which assembly a given .cs file belongs to by
//  walking up the directory tree looking for a .asmdef file.
//  Files with no .asmdef ancestor fall into "Assembly-CSharp"
//  (Unity's default assembly).
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DebugLogManager
{
    /// <summary>
    /// Lightweight .asmdef reader — we only need the "name" field.
    /// </summary>
    [Serializable]
    internal class AsmdefNameOnly
    {
        public string name;
    }

    /// <summary>
    /// Resolves assembly names from .asmdef files on disk.
    /// Results are cached for the lifetime of the resolver instance.
    /// </summary>
    public class DebugLogAssemblyResolver
    {
        // folder path → assembly name
        private readonly Dictionary<string, string> _folderCache
            = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // asmdef file path → assembly name (avoid re-parsing the same file)
        private readonly Dictionary<string, string> _asmdefCache
            = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private const string DefaultAssembly = "Assembly-CSharp";

        /// <summary>
        /// Returns the assembly name that owns <paramref name="csFilePath"/>.
        /// Walks up the directory tree looking for the nearest .asmdef.
        /// </summary>
        public string Resolve(string csFilePath)
        {
            string dir = Path.GetDirectoryName(csFilePath);
            if (string.IsNullOrEmpty(dir)) return DefaultAssembly;

            dir = dir.Replace('\\', '/');
            return WalkUp(dir);
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private string WalkUp(string dir)
        {
            if (_folderCache.TryGetValue(dir, out string cached))
                return cached;

            // Check for a .asmdef file directly in this folder
            string[] asmdefs = Directory.GetFiles(dir, "*.asmdef", SearchOption.TopDirectoryOnly);
            if (asmdefs.Length > 0)
            {
                string name = ReadAssemblyName(asmdefs[0]);
                _folderCache[dir] = name;
                return name;
            }

            // Walk up one level (stop at drive root or Assets parent)
            string parent = Path.GetDirectoryName(dir)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(parent) || parent == dir)
            {
                _folderCache[dir] = DefaultAssembly;
                return DefaultAssembly;
            }

            // Don't walk above the project root (one level above Assets or Packages)
            // Heuristic: stop once we would leave the known Unity folder hierarchy.
            string dirName = Path.GetFileName(dir);
            if (string.Equals(dirName, "Assets", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(dirName, "Packages", StringComparison.OrdinalIgnoreCase))
            {
                _folderCache[dir] = DefaultAssembly;
                return DefaultAssembly;
            }

            string result = WalkUp(parent);
            _folderCache[dir] = result;   // propagate result to child folder
            return result;
        }

        private string ReadAssemblyName(string asmdefPath)
        {
            if (_asmdefCache.TryGetValue(asmdefPath, out string name))
                return name;

            try
            {
                string json = File.ReadAllText(asmdefPath, System.Text.Encoding.UTF8);
                var parsed = JsonUtility.FromJson<AsmdefNameOnly>(json);
                name = !string.IsNullOrEmpty(parsed?.name) ? parsed.name : DefaultAssembly;
            }
            catch
            {
                name = DefaultAssembly;
            }

            _asmdefCache[asmdefPath] = name;
            return name;
        }
    }
}
