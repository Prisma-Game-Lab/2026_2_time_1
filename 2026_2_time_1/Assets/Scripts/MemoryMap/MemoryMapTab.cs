using UnityEngine;
using UnityEngine.UI;

// A bookmark that jumps to a spread. Hidden until that spread has something discovered.
[RequireComponent(typeof(Button), typeof(CanvasGroup))]
public class MemoryMapTab : MonoBehaviour
{
    [SerializeField] private MemoryMapArea spread;

    private CanvasGroup group;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        GetComponent<Button>().onClick.AddListener(Open);
    }

    private void OnEnable()
    {
        MemoryMapData.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        MemoryMapData.Changed -= Refresh;
    }

    private void Refresh()
    {
        bool visible = spread != null && spread.IsVisible;
        group.alpha = visible ? 1f : 0f;
        group.blocksRaycasts = visible;
    }

    private void Open()
    {
        MemoryMapNotebook notebook = spread != null ? spread.GetComponentInParent<MemoryMapNotebook>(true) : null;
        if (notebook != null)
            notebook.Show(spread);
    }
}
