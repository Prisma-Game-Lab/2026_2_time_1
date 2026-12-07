using System;
using System.Collections.Generic;

// Tudo o que vai para o arquivo de save. So dados simples (compativel com JsonUtility).
// ScriptableObjects (itens, memorias, tiles...) nunca sao guardados por referencia: sao guardados
// por id, e o SaveRegistry converte id <-> asset.
[Serializable]
public class GameData
{
    public int version = 1;
    public string savedAtUtc;

    // Cena (sala) em que o jogador estava
    public string sceneName;

    // WorldState: todas as flags ligadas
    public List<string> worldFlags = new List<string>();

    public InventorySave inventory = new InventorySave();
    public MemoryMapSave memoryMap = new MemoryMapSave();
    public List<ConnectionPuzzleSave> connectionPuzzles = new List<ConnectionPuzzleSave>();

    // Log de dialogos, do mais novo para o mais antigo
    public List<string> dialogueLog = new List<string>();
}

[Serializable]
public class InventorySave
{
    // Um id por slot, na ordem. Vazio = slot vazio
    public List<string> slots = new List<string>();
    // Todo item que ja foi coletado (para nao reaparecer no mundo)
    public List<string> collected = new List<string>();
}

[Serializable]
public class MemoryMapSave
{
    public int objectiveIndex;
    public List<MemoryEntrySave> entries = new List<MemoryEntrySave>();
}

[Serializable]
public class MemoryEntrySave
{
    public string id;
    public bool discovered;
    public List<int> shownLines = new List<int>();
    public List<int> revealedLines = new List<int>();
}

[Serializable]
public class ConnectionPuzzleSave
{
    public string key;
    public string layoutId;
    public bool isSolved;
    public List<ConnectionSlotSave> slots = new List<ConnectionSlotSave>();
}

[Serializable]
public class ConnectionSlotSave
{
    public string tileId;
    public int rotation;
    public bool fixedRotation;
}
