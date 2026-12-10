using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class WorldStateView : MonoBehaviour
{
    [Serializable]
    public class Variant
    {
        public string label;

        [Tooltip("Vazio = variante padrão.")]
        public string[] requiredStates;

        public Sprite background;

        [Tooltip("Objetos que aparecem nesta variante")]
        public GameObject[] objectsToShow;

        public bool Matches()
        {
            if (requiredStates == null)
                return true;

            foreach (string id in requiredStates)
            {
                if (!string.IsNullOrEmpty(id) && !WorldState.Has(id))
                    return false;
            }
            return true;
        }

        public int Specificity => requiredStates?.Length ?? 0;
    }

    [SerializeField] private SpriteRenderer background;
    [SerializeField] private Variant[] variants;

    [Header("Debug")]
    [SerializeField] private bool logState = true;

    private void OnEnable()
    {
        WorldState.Changed += HandleChanged;
        Refresh();
    }

    private void OnDisable()
    {
        WorldState.Changed -= HandleChanged;
    }

    private void HandleChanged(string _) => Refresh();

    public void Refresh()
    {
        Variant active = FindBestMatch();
        foreach (Variant v in variants)
        {
            if (v != active)
                SetActive(v.objectsToShow, false);
        }
        if (active == null)
        {
            if (logState)
                Debug.LogWarning($"[WorldStateView] '{name}': nenhuma variante bate com o estado atual", this);
            return;
        }
        if (background != null && active.background != null)
            background.sprite = active.background;

        SetActive(active.objectsToShow, true);

        if (logState)
            Debug.Log($"[WorldStateView] '{name}' -> '{active.label}'", this);
    }
    private Variant FindBestMatch()
    {
        Variant best = null;
        foreach (Variant v in variants)
        {
            if (v.Matches() && (best == null || v.Specificity > best.Specificity))
                best = v;
        }
        return best;
    }
    private static void SetActive(GameObject[] objects, bool active)
    {
        if (objects == null)
            return;

        foreach (GameObject obj in objects)
        {
            if (obj != null)
                obj.SetActive(active);
        }
    }
}