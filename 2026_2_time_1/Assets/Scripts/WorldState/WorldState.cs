using System.Collections;
using System.Collections.Generic;
using System;
public static class WorldState
{
    private static readonly HashSet<string> flags = new HashSet<string>();
    public static event Action<string> Changed;

    public static bool Has(string id) => !string.IsNullOrEmpty(id) && flags.Contains(id);

    public static bool Set(string id)
    {
        if (string.IsNullOrEmpty(id) || !flags.Add(id))
            return false;

        UnityEngine.Debug.Log($"[WorldState] Set '{id}'");
        Changed?.Invoke(id);
        return true;
    }

    public static bool Unset(string id)
    {
        if (string.IsNullOrEmpty(id) || !flags.Remove(id))
            return false;

        UnityEngine.Debug.Log($"[WorldState] Unset '{id}'");
        Changed?.Invoke(id);
        return true;
    }
    public static void Toggle(string id)
    {
        if (Has(id)) Unset(id);
        else Set(id);
    }

    public static void Clear()
    {
        flags.Clear();
        Changed?.Invoke(null);
    }
    public static List<string> Export()
    {
        List<string> list = new List<string>(flags);
        list.Sort(StringComparer.Ordinal);
        return list;
    }
    public static void Restore(IEnumerable<string> saved)
    {
        flags.Clear();
        if (saved != null)
        {
            foreach (string id in saved)
            {
                if (!string.IsNullOrEmpty(id))
                    flags.Add(id);
            }
        }
        Changed?.Invoke(null);
    }
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        flags.Clear();
        Changed = null;
    }
}