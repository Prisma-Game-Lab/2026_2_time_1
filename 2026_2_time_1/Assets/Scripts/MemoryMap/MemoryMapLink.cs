using UnityEngine;
using UnityEngine.EventSystems;

// A marker on a card that links to a card on another spread. Clicking it flips to that spread.
[RequireComponent(typeof(CanvasGroup))]
public class MemoryMapLink : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private MemoryMapCard target;
    [SerializeField] private MemoryEntry requiredEntry;
    [SerializeField] private int requiredLine;

    private MemoryMapCard card;
    private CanvasGroup group;

    private void Awake()
    {
        card = GetComponentInParent<MemoryMapCard>(true);
        group = GetComponent<CanvasGroup>();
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
        bool visible = card != null && target != null
            && MemoryMapData.IsDiscovered(card.Entry) && MemoryMapData.IsDiscovered(target.Entry)
            && (requiredEntry == null || MemoryMapData.IsRevealed(requiredEntry, requiredLine));

        group.alpha = visible ? 1f : 0f;
        group.blocksRaycasts = visible;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || target == null)
            return;

        MemoryMapNotebook notebook = target.GetComponentInParent<MemoryMapNotebook>(true);
        if (notebook != null)
            notebook.ShowSpreadOf(target);
    }
}
