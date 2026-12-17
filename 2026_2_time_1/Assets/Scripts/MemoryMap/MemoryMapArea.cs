using System;
using UnityEngine;

// One spread of the notebook. Its cards are its children. Skipped until one of them is discovered.
public class MemoryMapArea : MonoBehaviour
{
    [SerializeField] private string[] scenes = new string[0];

    private MemoryMapCard[] cards;

    public bool IsVisible
    {
        get
        {
            if (cards == null)
                cards = GetComponentsInChildren<MemoryMapCard>(true);

            foreach (MemoryMapCard card in cards)
            {
                if (MemoryMapData.IsDiscovered(card.Entry))
                    return true;
            }
            return false;
        }
    }

    public bool HasScene(string sceneName) => Array.IndexOf(scenes, sceneName) >= 0;
}
