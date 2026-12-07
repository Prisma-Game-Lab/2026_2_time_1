using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Lista de todos os ScriptableObjects que o save precisa reconhecer (itens coletaveis, entradas do
// Mapa de Memorias, tiles/layouts do puzzle de circuito e sequencias de dialogo).
// O arquivo de save guarda o GUID de cada asset; aqui o GUID volta a virar o asset.
//
// Voce nao precisa preencher nada na mao: no Editor o registro e criado em Assets/Resources e
// atualizado sozinho ao dar Play ou fazer Build. Se criar um asset novo e quiser atualizar na hora:
// Tools > Save > Refresh Registry.
public class SaveRegistry : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public string id;
        public UnityEngine.Object asset;
    }

    private const string ResourceName = "SaveRegistry";

    [SerializeField] private List<Entry> entries = new List<Entry>();

    private Dictionary<string, UnityEngine.Object> byId;
    private Dictionary<UnityEngine.Object, string> byAsset;

    private static SaveRegistry instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
    }

    public static SaveRegistry Instance
    {
        get
        {
            if (instance != null)
                return instance;

            instance = Resources.Load<SaveRegistry>(ResourceName);
#if UNITY_EDITOR
            if (instance == null)
                instance = CreateAsset();
            if (instance != null)
                instance.Refresh();
#endif
            if (instance == null)
            {
                Debug.LogError("[SaveRegistry] Nao achei Resources/SaveRegistry.asset. Use Tools > Save > Refresh Registry no Editor.");
                instance = CreateInstance<SaveRegistry>();
            }
            return instance;
        }
    }

    // asset -> id (vazio se o asset for nulo ou nao estiver no registro)
    public string IdOf(UnityEngine.Object asset)
    {
        if (asset == null)
            return "";

        BuildMaps();
        if (byAsset.TryGetValue(asset, out string id))
            return id;

        Debug.LogWarning($"[SaveRegistry] '{asset.name}' ({asset.GetType().Name}) nao esta no registro, entao nao sera salvo. Use Tools > Save > Refresh Registry.", asset);
        return "";
    }

    // id -> asset (nulo se nao existir mais, por exemplo se o asset foi apagado)
    public T Find<T>(string id) where T : UnityEngine.Object
    {
        if (string.IsNullOrEmpty(id))
            return null;

        BuildMaps();
        if (byId.TryGetValue(id, out UnityEngine.Object asset) && asset is T typed)
            return typed;

        Debug.LogWarning($"[SaveRegistry] O id '{id}' ({typeof(T).Name}) nao existe mais. Ele sera ignorado ao carregar.");
        return null;
    }

    public IEnumerable<T> All<T>() where T : UnityEngine.Object
    {
        foreach (Entry entry in entries)
        {
            if (entry.asset is T typed)
                yield return typed;
        }
    }

    private void BuildMaps()
    {
        if (byId != null && byAsset != null)
            return;

        byId = new Dictionary<string, UnityEngine.Object>();
        byAsset = new Dictionary<UnityEngine.Object, string>();
        foreach (Entry entry in entries)
        {
            if (entry.asset == null || string.IsNullOrEmpty(entry.id))
                continue;
            byId[entry.id] = entry.asset;
            byAsset[entry.asset] = entry.id;
        }
    }

#if UNITY_EDITOR
    public void Refresh()
    {
        List<Entry> found = new List<Entry>();
        Collect<CollectibleItem>(found);
        Collect<MemoryEntry>(found);
        Collect<ConnectionTile>(found);
        Collect<ConnectionPuzzleLayout>(found);
        Collect<DialogoSequencia>(found);
        found.Sort((a, b) => string.CompareOrdinal(a.id, b.id));

        bool changed = found.Count != entries.Count;
        for (int i = 0; !changed && i < found.Count; i++)
            changed = found[i].id != entries[i].id || found[i].asset != entries[i].asset;

        if (!changed)
            return;

        entries = found;
        byId = null;
        byAsset = null;
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
        Debug.Log($"[SaveRegistry] Registro atualizado: {entries.Count} assets.");
    }

    private static void Collect<T>(List<Entry> into) where T : UnityEngine.Object
    {
        foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(T).Name))
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null)
                into.Add(new Entry { id = guid, asset = asset });
        }
    }

    private static SaveRegistry CreateAsset()
    {
        const string folder = "Assets/Resources";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "Resources");

        SaveRegistry created = CreateInstance<SaveRegistry>();
        AssetDatabase.CreateAsset(created, folder + "/" + ResourceName + ".asset");
        AssetDatabase.SaveAssets();
        return created;
    }
#endif
}
