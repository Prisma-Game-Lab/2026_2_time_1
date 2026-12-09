using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SaveSystem
{
    public const int CurrentVersion = 1;

    private const string FileName = "savegame.json";

    // se renomear o menu muda aq
    private static readonly HashSet<string> nonGameplayScenes = new HashSet<string> { "Menu", "Options" };

    private static bool sessionActive;

    public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);
    private static string BackupPath => FilePath + ".bak";
    private static string TempPath => FilePath + ".tmp";

    public static bool HasSave => File.Exists(FilePath) || File.Exists(BackupPath);

    public static void NewGame()
    {
        ClearRuntimeState();
        sessionActive = true;
        Time.timeScale = 1f;
    }
    public static bool ContinueGame()
    {
        if (!TryRead(out GameData data))
        {
            Debug.LogWarning("[SaveSystem] Nao ha save valido para continuar.");
            return false;
        }

        if (!Application.CanStreamedLevelBeLoaded(data.sceneName))
        {
            Debug.LogError($"[SaveSystem] A cena salva '{data.sceneName}' nao pode ser carregada. Ela esta no Build Settings?");
            return false;
        }

        Apply(data);
        sessionActive = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(data.sceneName);
        return true;
    }

    public static void StartSession()
    {
        sessionActive = true;
    }

    public static bool Save()
    {
        if (!sessionActive || !CanSaveHere())
            return false;

        try
        {
            GameData data = Capture();
            WriteAtomic(JsonUtility.ToJson(data, true));
            Debug.Log($"[SaveSystem] Jogo salvo (cena '{data.sceneName}').");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Falha ao salvar: {e}");
            return false;
        }
    }

    public static void DeleteSave()
    {
        foreach (string file in new[] { FilePath, BackupPath, TempPath })
        {
            if (File.Exists(file))
                File.Delete(file);
        }
    }


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        sessionActive = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
            return;

        GameManager gm = GameManager.Instance;
        if (gm != null && gm.IsInMemory)
            gm.ResetMemoryState();
    }

    private static bool CanSaveHere()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && (gm.IsInMemory || gm.IsTransitioning))
            return false;

        Scene scene = SceneManager.GetActiveScene();
        return scene.IsValid() && !nonGameplayScenes.Contains(scene.name);
    }


    private static GameData Capture()
    {
        SaveRegistry registry = SaveRegistry.Instance;

        GameData data = new GameData
        {
            version = CurrentVersion,
            savedAtUtc = DateTime.UtcNow.ToString("o"),
            sceneName = SceneManager.GetActiveScene().name,
            worldFlags = WorldState.Export(),
        };

        InventoryData.Container main = InventoryData.Get(InventoryData.MainKey);
        foreach (CollectibleItem item in main.Slots)
            data.inventory.slots.Add(registry.IdOf(item));
        foreach (CollectibleItem item in main.Collected)
        {
            string id = registry.IdOf(item);
            if (!string.IsNullOrEmpty(id))
                data.inventory.collected.Add(id);
        }

        data.memoryMap.objectiveIndex = MemoryMapData.ObjectiveIndex;
        foreach (MemoryEntry entry in registry.All<MemoryEntry>())
        {
            MemoryMapData.ExportEntry(entry, out bool discovered, out List<int> shown, out List<int> revealed);
            if (!discovered && shown.Count == 0 && revealed.Count == 0)
                continue;

            data.memoryMap.entries.Add(new MemoryEntrySave
            {
                id = registry.IdOf(entry),
                discovered = discovered,
                shownLines = shown,
                revealedLines = revealed,
            });
        }

        foreach (ConnectionPuzzleState.Snapshot snapshot in ConnectionPuzzleState.ExportAll())
        {
            ConnectionPuzzleSave puzzle = new ConnectionPuzzleSave
            {
                key = snapshot.key,
                layoutId = registry.IdOf(snapshot.layout),
                isSolved = snapshot.isSolved,
            };
            foreach (ConnectionPuzzleState.Slot slot in snapshot.slots)
            {
                puzzle.slots.Add(new ConnectionSlotSave
                {
                    tileId = registry.IdOf(slot.tile),
                    rotation = slot.rotation,
                    fixedRotation = slot.fixedRotation,
                });
            }
            data.connectionPuzzles.Add(puzzle);
        }

        foreach (DialogoSequencia sequence in DialogoLog.Sequencias)
        {
            string id = registry.IdOf(sequence);
            if (!string.IsNullOrEmpty(id))
                data.dialogueLog.Add(id);
        }

        return data;
    }

    private static void Apply(GameData data)
    {
        if (data.version > CurrentVersion)
            Debug.LogWarning($"[SaveSystem] Esse save e da versao {data.version}, mais nova que esta ({CurrentVersion}). Alguns dados podem ser ignorados.");

        SaveRegistry registry = SaveRegistry.Instance;
        ClearRuntimeState();

        WorldState.Restore(data.worldFlags);

        InventoryData.Container main = InventoryData.Get(InventoryData.MainKey);
        for (int i = 0; i < main.Slots.Length && i < data.inventory.slots.Count; i++)
            main.Slots[i] = registry.Find<CollectibleItem>(data.inventory.slots[i]);
        foreach (string id in data.inventory.collected)
        {
            CollectibleItem item = registry.Find<CollectibleItem>(id);
            if (item != null)
                main.Collected.Add(item);
        }
        foreach (CollectibleItem item in main.Slots)
        {
            if (item != null)
                main.Collected.Add(item);
        }

        foreach (MemoryEntrySave saved in data.memoryMap.entries)
        {
            MemoryEntry entry = registry.Find<MemoryEntry>(saved.id);
            if (entry != null)
                MemoryMapData.RestoreEntry(entry, saved.discovered, saved.shownLines, saved.revealedLines);
        }
        MemoryMapData.RestoreObjective(data.memoryMap.objectiveIndex);
        MemoryMapObjectiveText.SyncToData();

        List<ConnectionPuzzleState.Snapshot> puzzles = new List<ConnectionPuzzleState.Snapshot>();
        foreach (ConnectionPuzzleSave saved in data.connectionPuzzles)
        {
            ConnectionPuzzleLayout layout = registry.Find<ConnectionPuzzleLayout>(saved.layoutId);
            if (layout == null)
                continue;

            ConnectionPuzzleState.Slot[] slots = new ConnectionPuzzleState.Slot[saved.slots.Count];
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = new ConnectionPuzzleState.Slot
                {
                    tile = registry.Find<ConnectionTile>(saved.slots[i].tileId),
                    rotation = saved.slots[i].rotation,
                    fixedRotation = saved.slots[i].fixedRotation,
                };
            }
            puzzles.Add(new ConnectionPuzzleState.Snapshot
            {
                key = saved.key,
                layout = layout,
                isSolved = saved.isSolved,
                slots = slots,
            });
        }
        ConnectionPuzzleState.ImportAll(puzzles);

        List<DialogoSequencia> log = new List<DialogoSequencia>();
        foreach (string id in data.dialogueLog)
        {
            DialogoSequencia sequence = registry.Find<DialogoSequencia>(id);
            if (sequence != null)
                log.Add(sequence);
        }
        DialogoLog.Restore(log);
    }

    private static void ClearRuntimeState()
    {
        WorldState.Clear();
        InventoryData.ClearAll();
        MemoryMapData.Clear();
        MemoryMapObjectiveText.SyncToData();
        ConnectionPuzzleState.ClearAll();
        DialogoLog.Clear();

        GameManager gm = GameManager.Instance;
        if (gm != null)
            gm.ResetMemoryState();
    }

    private static void WriteAtomic(string json)
    {
        string path = FilePath;

        File.WriteAllText(TempPath, json);
        if (File.Exists(path))
        {
            File.Copy(path, BackupPath, true);
            File.Delete(path);
        }
        File.Move(TempPath, path);
    }

    private static bool TryRead(out GameData data)
    {
        foreach (string path in new[] { FilePath, BackupPath })
        {
            if (!File.Exists(path))
                continue;

            try
            {
                data = JsonUtility.FromJson<GameData>(File.ReadAllText(path));
                if (data != null && !string.IsNullOrEmpty(data.sceneName))
                    return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveSystem] Nao consegui ler '{path}': {e.Message}");
            }
        }

        data = null;
        return false;
    }
}
