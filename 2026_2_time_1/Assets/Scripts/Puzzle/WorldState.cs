using System.Collections;
using System.Collections.Generic;
public static class WorldState
{
    private static readonly HashSet<string> flags = new HashSet<string>();
    public static bool Has(string id) => !string.IsNullOrEmpty(id) && flags.Contains(id);
    public static void Set(string id)
    {
        if (!string.IsNullOrEmpty(id) && flags.Add(id))
            UnityEngine.Debug.Log($"[WorldState] Set '{id}'");
    }
    public static void Clear() => flags.Clear();

    // Usado pelo sistema de save
    public static List<string> Export() => new List<string>(flags);

    public static void Restore(IEnumerable<string> saved)
    {
        flags.Clear();
        if (saved == null)
            return;

        foreach (string id in saved)
        {
            if (!string.IsNullOrEmpty(id))
                flags.Add(id);
        }
    }
}