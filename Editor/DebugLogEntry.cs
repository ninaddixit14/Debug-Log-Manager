// ============================================================
//  DebugLogEntry.cs
//  Part of the Debug Log Manager package
//  Namespace: DebugLogManager
// ============================================================
//  Data model representing a single Debug call found in a script.
// ============================================================

namespace DebugLogManager
{
    /// <summary>
    /// The type of debug call detected.
    /// </summary>
    public enum DebugLogType
    {
        Log,
        Warning,
        Error,
        Assert,
        Exception
    }

    /// <summary>
    /// Represents one Debug.Log / LogWarning / LogError (etc.) line
    /// found inside a C# script file.
    /// </summary>
    public class DebugLogEntry
    {
        // ── Identity ──────────────────────────────────────────────────────────

        /// <summary>Absolute path on disk to the .cs file.</summary>
        public string FilePath;

        /// <summary>Project-relative path, e.g. "Assets/Scripts/Player.cs".</summary>
        public string RelativePath;

        /// <summary>Just the file name, e.g. "PlayerController.cs".</summary>
        public string FileName;

        /// <summary>
        /// Assembly this file belongs to, resolved from the nearest .asmdef.
        /// Defaults to "Assembly-CSharp" when no .asmdef is found.
        /// </summary>
        public string AssemblyName;

        /// <summary>1-based line number inside the file.</summary>
        public int LineNumber;

        // ── Content ───────────────────────────────────────────────────────────

        /// <summary>The raw text of the line as read from disk.</summary>
        public string LineContent;

        /// <summary>Which Debug method was detected on this line.</summary>
        public DebugLogType LogType;

        // ── State ─────────────────────────────────────────────────────────────

        /// <summary>
        /// True if the line currently starts with // (i.e. it is disabled).
        /// Updated in-place by <see cref="DebugLogScanner.ToggleEntry"/>.
        /// </summary>
        public bool IsCommentedOut;

        // ── Helpers ───────────────────────────────────────────────────────────

        /// <summary>
        /// A truncated preview of <see cref="LineContent"/> suitable for display.
        /// </summary>
        public string Preview
        {
            get
            {
                string t = LineContent?.Trim() ?? string.Empty;
                return t.Length > 90 ? t.Substring(0, 90) + "…" : t;
            }
        }

        /// <summary>
        /// Human-friendly label for the log type.
        /// </summary>
        public string TypeLabel
        {
            get
            {
                switch (LogType)
                {
                    case DebugLogType.Log:       return "LOG";
                    case DebugLogType.Warning:   return "WARN";
                    case DebugLogType.Error:     return "ERROR";
                    case DebugLogType.Assert:    return "ASSERT";
                    case DebugLogType.Exception: return "EXCEPTION";
                    default:                     return "LOG";
                }
            }
        }
    }
}
