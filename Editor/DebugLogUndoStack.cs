// ============================================================
//  DebugLogUndoStack.cs
//  Part of the Debug Log Manager package
//  Namespace: DebugLogManager
// ============================================================
//  Custom undo / redo stack for toggle operations.
//
//  Unity's built-in Undo system only tracks serialised
//  UnityObject fields; it cannot revert raw disk writes.
//  This class stores before/after file-line snapshots and
//  survives domain reloads (triggered by every script save)
//  by persisting itself to SessionState as JSON.
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DebugLogManager
{
    // ── Serialisable data types ───────────────────────────────────────────────
    // JsonUtility requires concrete classes with public fields and no
    // Dictionary<,> — so we flatten file snapshots to parallel lists.

    [Serializable]
    internal class UndoFileSnapshot
    {
        public string filePath;
        public string[] lines;     // complete file contents
    }

    [Serializable]
    internal class UndoRecordData
    {
        public string description;
        public List<UndoFileSnapshot> beforeSnapshots = new List<UndoFileSnapshot>();
        public List<UndoFileSnapshot> afterSnapshots = new List<UndoFileSnapshot>();
    }

    [Serializable]
    internal class UndoStackData
    {
        public List<UndoRecordData> undoStack = new List<UndoRecordData>();
        public List<UndoRecordData> redoStack = new List<UndoRecordData>();
    }

    // ── Public record handle (returned to callers) ────────────────────────────

    /// <summary>
    /// Opaque handle returned by <see cref="DebugLogUndoStack.BeginRecord"/>.
    /// Pass it to <see cref="DebugLogUndoStack.CommitRecord"/> once the
    /// file mutation is complete.
    /// </summary>
    public class DebugLogUndoRecord
    {
        internal UndoRecordData Data;

        // Live entry references — only valid within the same domain load.
        // Used to refresh the window's in-memory list without a full re-scan.
        internal List<DebugLogEntry> LiveEntries = new List<DebugLogEntry>();
    }

    // ── Stack ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Singleton undo / redo stack that survives Unity domain reloads.
    /// Persists via <c>SessionState</c> (editor session lifetime, not saved to disk).
    /// </summary>
    [InitializeOnLoad]
    public class DebugLogUndoStack
    {
        // ── Session key ───────────────────────────────────────────────────────

        private const string SessionKey = "DLM_UndoStackJson";

        // ── Singleton ─────────────────────────────────────────────────────────

        private static DebugLogUndoStack _instance;
        public static DebugLogUndoStack Instance => _instance ?? (_instance = new DebugLogUndoStack());

        // Domain-reload re-entry: [InitializeOnLoad] static ctor restores state
        static DebugLogUndoStack()
        {
            // Force the singleton to reload from SessionState on every domain reload
            _instance = new DebugLogUndoStack();
        }

        // ── In-memory stacks ──────────────────────────────────────────────────

        private const int MaxDepth = 50;

        private readonly List<UndoRecordData> _undoStack = new List<UndoRecordData>();
        private readonly List<UndoRecordData> _redoStack = new List<UndoRecordData>();

        // ── Constructor: restore from SessionState ────────────────────────────

        private DebugLogUndoStack()
        {
            string json = SessionState.GetString(SessionKey, string.Empty);
            if (string.IsNullOrEmpty(json)) return;

            try
            {
                var saved = JsonUtility.FromJson<UndoStackData>(json);
                if (saved == null) return;
                _undoStack.AddRange(saved.undoStack);
                _redoStack.AddRange(saved.redoStack);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DebugLogManager] Could not restore undo stack: {ex.Message}");
            }
        }

        // ── Persistence ───────────────────────────────────────────────────────

        private void Save()
        {
            try
            {
                var data = new UndoStackData();
                data.undoStack.AddRange(_undoStack);
                data.redoStack.AddRange(_redoStack);
                SessionState.SetString(SessionKey, JsonUtility.ToJson(data));
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DebugLogManager] Could not save undo stack: {ex.Message}");
            }
        }

        // ── Public state ──────────────────────────────────────────────────────

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;
        public string UndoDescription => CanUndo ? _undoStack[_undoStack.Count - 1].description : string.Empty;
        public string RedoDescription => CanRedo ? _redoStack[_redoStack.Count - 1].description : string.Empty;

        // ── Recording ─────────────────────────────────────────────────────────

        /// <summary>
        /// Call this BEFORE mutating any files.
        /// Snapshots the current on-disk content of every file touched by
        /// <paramref name="entries"/>.  After the mutation is complete,
        /// call <see cref="CommitRecord"/> to capture the after-state and
        /// push the record onto the stack.
        /// </summary>
        public DebugLogUndoRecord BeginRecord(IEnumerable<DebugLogEntry> entries, string description)
        {
            var handle = new DebugLogUndoRecord
            {
                Data = new UndoRecordData { description = description }
            };

            var seenFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var e in entries)
            {
                handle.LiveEntries.Add(e);
                if (!seenFiles.Add(e.FilePath)) continue;

                string[] lines = TryReadLines(e.FilePath);
                if (lines != null)
                    handle.Data.beforeSnapshots.Add(
                        new UndoFileSnapshot { filePath = e.FilePath, lines = lines });
            }

            return handle;
        }

        /// <summary>
        /// Call this AFTER the mutation has been applied to disk.
        /// Captures the after-state, pushes the record, and saves to SessionState.
        /// </summary>
        public void CommitRecord(DebugLogUndoRecord handle)
        {
            if (handle?.Data == null) return;

            // Snapshot after-state for each file already recorded in before
            var seenFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var snap in handle.Data.beforeSnapshots)
            {
                if (!seenFiles.Add(snap.filePath)) continue;
                string[] lines = TryReadLines(snap.filePath);
                if (lines != null)
                    handle.Data.afterSnapshots.Add(
                        new UndoFileSnapshot { filePath = snap.filePath, lines = lines });
            }

            _undoStack.Add(handle.Data);
            if (_undoStack.Count > MaxDepth)
                _undoStack.RemoveAt(0);

            _redoStack.Clear();
            Save();
        }

        // ── Undo ──────────────────────────────────────────────────────────────

        /// <summary>
        /// Writes the before-snapshot back to disk and reconciles the in-memory
        /// <paramref name="liveEntries"/> list so the UI updates without a re-scan.
        /// Returns a status string for the window's status bar.
        /// </summary>
        public string Undo(List<DebugLogEntry> liveEntries)
        {
            if (!CanUndo) return string.Empty;

            var record = _undoStack[_undoStack.Count - 1];
            _undoStack.RemoveAt(_undoStack.Count - 1);

            ApplySnapshot(record.beforeSnapshots, liveEntries);
            _redoStack.Add(record);
            Save();

            return $"Undone: {record.description}";
        }

        // ── Redo ──────────────────────────────────────────────────────────────

        /// <summary>
        /// Re-applies the after-snapshot and refreshes <paramref name="liveEntries"/>.
        /// Returns a status string for the window's status bar.
        /// </summary>
        public string Redo(List<DebugLogEntry> liveEntries)
        {
            if (!CanRedo) return string.Empty;

            var record = _redoStack[_redoStack.Count - 1];
            _redoStack.RemoveAt(_redoStack.Count - 1);

            ApplySnapshot(record.afterSnapshots, liveEntries);
            _undoStack.Add(record);
            Save();

            return $"Redone: {record.description}";
        }

        // ── Clear ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Clears both stacks and removes the SessionState key.
        /// Call this when a fresh scan replaces the entry list.
        /// </summary>
        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
            SessionState.EraseString(SessionKey);
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private static void ApplySnapshot(
            List<UndoFileSnapshot> snapshots,
            List<DebugLogEntry> liveEntries)
        {
            // Write each file and build a lookup for the entry refresh pass
            var fileMap = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            foreach (var snap in snapshots)
            {
                try
                {
                    File.WriteAllLines(snap.filePath, snap.lines, System.Text.Encoding.UTF8);
                    fileMap[snap.filePath] = snap.lines;
                }
                catch (Exception ex)
                {
                    Debug.LogError(
                        $"[DebugLogManager] Undo/Redo: could not write '{snap.filePath}': {ex.Message}");
                }
            }

            // Refresh only the entries whose files were touched
            if (liveEntries != null)
            {
                foreach (var entry in liveEntries)
                {
                    if (!fileMap.TryGetValue(entry.FilePath, out string[] lines)) continue;

                    int idx = entry.LineNumber - 1;
                    if (idx < 0 || idx >= lines.Length) continue;

                    entry.LineContent = lines[idx];
                    entry.IsCommentedOut = lines[idx].TrimStart()
                        .StartsWith("//", StringComparison.Ordinal);
                }
            }
            // Note: no AssetDatabase.Refresh() here — forcing a reimport triggers
            // a domain reload which destroys the undo stack. Unity will pick up
            // the .cs file changes on its normal auto-refresh cycle.
        }

        private static string[] TryReadLines(string path)
        {
            try { return File.ReadAllLines(path, System.Text.Encoding.UTF8); }
            catch { return null; }
        }
    }
}