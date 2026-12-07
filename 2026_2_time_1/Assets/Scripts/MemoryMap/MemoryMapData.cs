using System;
using System.Collections.Generic;
using UnityEngine;


public static class MemoryMapData
{
    private static readonly Dictionary<MemoryEntry, List<int>> shown = new Dictionary<MemoryEntry, List<int>>();
    
    private static readonly HashSet<MemoryEntry> discovered = new HashSet<MemoryEntry>();
    private static readonly HashSet<MemoryEntry.Line> revealed = new HashSet<MemoryEntry.Line>();

    public static event Action Changed;
    public static event Action<MemoryEntry> Discovered;

    // Index of the current objective in MemoryObjectives
    public static int ObjectiveIndex { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetData()
    {
        shown.Clear();
        discovered.Clear();
        revealed.Clear();
        ObjectiveIndex = 0;
        Changed = null;
        Discovered = null;
    }

    public static void AdvanceObjective()
    {
        ObjectiveIndex++;
        Changed?.Invoke();
    }

    public static void Reveal(MemoryEntry entry, int lineIndex)
    {
        if (entry == null || lineIndex < 0 || lineIndex >= entry.Lines.Count)
        {
            Debug.LogWarning($"[MemoryMapData] '{(entry != null ? entry.name : "null")}' has no line {lineIndex}.", entry);
            return;
        }

        MemoryEntry.Line line = entry.Lines[lineIndex];
        if (!revealed.Add(line))
            return;

        if (!shown.TryGetValue(entry, out List<int> lines))
            shown[entry] = lines = new List<int>();

        int sameKey = string.IsNullOrEmpty(line.key) ? -1 : lines.FindIndex(i => entry.Lines[i].key == line.key);
        if (sameKey < 0)
            lines.Add(lineIndex);
        else if (lines[sameKey] < lineIndex)
            lines[sameKey] = lineIndex;

        bool newlyDiscovered = !line.needsEntryFound && discovered.Add(entry);

        Changed?.Invoke();
        if (newlyDiscovered)
            Discovered?.Invoke(entry);
    }

    public static bool IsRevealed(MemoryEntry entry, int lineIndex)
    {
        return entry != null && lineIndex >= 0 && lineIndex < entry.Lines.Count && revealed.Contains(entry.Lines[lineIndex]);
    }

    public static bool IsDiscovered(MemoryEntry entry)
    {
        return entry != null && discovered.Contains(entry);
    }

    public static string GetDescription(MemoryEntry entry)
    {
        return IsDiscovered(entry) && shown.TryGetValue(entry, out List<int> lines)
            ? string.Join("\n", lines.ConvertAll(i => entry.Lines[i].text))
            : "";
    }

    // ---- Usado pelo sistema de save ----

    // Apaga tudo (novo jogo / carregar). Mantem os eventos, so avisa que mudou
    public static void Clear()
    {
        shown.Clear();
        discovered.Clear();
        revealed.Clear();
        ObjectiveIndex = 0;
        Changed?.Invoke();
    }

    public static void ExportEntry(MemoryEntry entry, out bool isDiscovered, out List<int> shownLines, out List<int> revealedLines)
    {
        isDiscovered = discovered.Contains(entry);
        shownLines = shown.TryGetValue(entry, out List<int> lines) ? new List<int>(lines) : new List<int>();
        revealedLines = new List<int>();
        for (int i = 0; i < entry.Lines.Count; i++)
        {
            if (revealed.Contains(entry.Lines[i]))
                revealedLines.Add(i);
        }
    }

    // Restaura sem disparar Discovered (nao deve aparecer "foi adicionado ao Mapa de Memorias" de novo)
    public static void RestoreEntry(MemoryEntry entry, bool isDiscovered, List<int> shownLines, List<int> revealedLines)
    {
        if (entry == null)
            return;

        int count = entry.Lines.Count;
        foreach (int i in revealedLines)
        {
            if (i >= 0 && i < count)
                revealed.Add(entry.Lines[i]);
        }

        List<int> validShown = shownLines.FindAll(i => i >= 0 && i < count);
        if (validShown.Count > 0)
            shown[entry] = validShown;

        if (isDiscovered)
            discovered.Add(entry);

        Changed?.Invoke();
    }

    public static void RestoreObjective(int index)
    {
        ObjectiveIndex = Mathf.Max(0, index);
        Changed?.Invoke();
    }
}
