using UnityEngine;
using UnityEngine.SceneManagement;

// The notebook: each MemoryMapArea child is one spread (two pages). Only one spread is shown at a time,
// and spreads with nothing discovered yet are skipped.
public class MemoryMapNotebook : MonoBehaviour
{
    private MemoryMapArea[] spreads;
    private int current = -1;

    public MemoryMapArea Current => current >= 0 ? spreads[current] : null;

    private void Awake()
    {
        spreads = GetComponentsInChildren<MemoryMapArea>(true);
    }

    public void ShowCurrentArea()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        foreach (MemoryMapArea spread in spreads)
        {
            if (spread.HasScene(sceneName) && spread.IsVisible)
            {
                Show(spread);
                return;
            }
        }

        if (Current != null && Current.IsVisible)
            Show(Current);
        else
            Show(FindVisible(0, 1));
    }

    public void Show(MemoryMapArea spread)
    {
        int index = System.Array.IndexOf(spreads, spread);
        if (spread != null && (index < 0 || !spread.IsVisible))
            return;

        current = index;
        for (int i = 0; i < spreads.Length; i++)
            spreads[i].gameObject.SetActive(i == current);
    }

    public void ShowSpreadOf(MemoryMapCard card)
    {
        if (card != null)
            Show(card.GetComponentInParent<MemoryMapArea>(true));
    }

    public void Next()
    {
        MemoryMapArea next = FindVisible(current + 1, 1);
        if (next != null)
            Show(next);
    }

    public void Previous()
    {
        MemoryMapArea previous = FindVisible(current - 1, -1);
        if (previous != null)
            Show(previous);
    }

    private MemoryMapArea FindVisible(int start, int step)
    {
        for (int i = start; i >= 0 && i < spreads.Length; i += step)
        {
            if (spreads[i].IsVisible)
                return spreads[i];
        }
        return null;
    }
}
