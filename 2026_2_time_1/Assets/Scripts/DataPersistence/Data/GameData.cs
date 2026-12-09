using System;
using System.Collections.Generic;

[Serializable]
public class GameData
{
    public int version = 1;
    public string savedAtUtc;

    public string sceneName;

    public List<string> worldFlags = new List<string>();

    public InventorySave inventory = new InventorySave();
    public MemoryMapSave memoryMap = new MemoryMapSave();
    public List<ConnectionPuzzleSave> connectionPuzzles = new List<ConnectionPuzzleSave>();

    public List<string> dialogueLog = new List<string>();
}

[Serializable]
public class InventorySave
{
    public List<string> slots = new List<string>();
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
