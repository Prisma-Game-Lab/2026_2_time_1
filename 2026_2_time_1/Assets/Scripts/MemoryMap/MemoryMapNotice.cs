using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Shows "{0} foi adicionado ao Mapa de Memórias" when an entry is discovered. {0} is replaced by the entry's title.
[RequireComponent(typeof(TMP_Text))]
public class MemoryMapNotice : MonoBehaviour
{
    [SerializeField, TextArea(1, 2)] private string message = "{0} foi adicionado ao Mapa de Memórias";
    [SerializeField] private float holdTime = 2f;
    [SerializeField] private float fadeTime = 1.5f;

    private readonly Queue<string> queue = new Queue<string>();
    private TMP_Text text;
    private Coroutine showing;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        text.alpha = 0f;
    }

    private void OnEnable()
    {
        MemoryMapData.Discovered += Notify;
    }

    private void OnDisable()
    {
        MemoryMapData.Discovered -= Notify;
        queue.Clear();
        showing = null;
        text.alpha = 0f;
    }

    private void Notify(MemoryEntry entry)
    {
        queue.Enqueue(message.Replace("{0}", entry.Title));
        if (showing == null)
            showing = StartCoroutine(ShowQueue());
    }

    private IEnumerator ShowQueue()
    {
        while (queue.Count > 0)
        {
            text.text = queue.Dequeue();
            text.alpha = 1f;

            for (float t = 0f; t < holdTime; t += Time.unscaledDeltaTime)
                yield return null;

            for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                text.alpha = 1f - t / fadeTime;
                yield return null;
            }
            text.alpha = 0f;
        }
        showing = null;
    }
}
