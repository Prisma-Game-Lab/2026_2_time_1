using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using FMODUnity;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RelogioPesosView : InspectView
{
    [Serializable]
    private class Corrente
    {
        public int pesoInicial;
        public RectTransform corrente;   
        public RectTransform areaDeSoltar;  
        public RectTransform pendurados;    
    }
    [Serializable]
    private class Objeto
    {
        public CollectibleItem item;
        public int peso;
    }
    [SerializeField] private string idPuzzle = "Relogio1";
    [SerializeField] private Corrente[] correntes;
    [SerializeField] private Objeto[] objetos;

    [Header("Visual")]
    [SerializeField] private float comprimentoBase = 100f;
    [SerializeField] private float pixelsPorPeso = 40f;
    [SerializeField] private float comprimentoMaximo = 620f;
    [SerializeField] private float duracao = 0.6f;
    [SerializeField] private Vector2 tamanhoIcone = new Vector2(60f, 60f);

    [Header("Som")]
    [SerializeField] private EventReference somCorrente;
    [SerializeField] private EventReference somResolvido;

    private int[] onde;
    private bool travado;

    private string FlagResolvido => $"{idPuzzle}_Resolvido";
    private string Flag(int o, int c) => $"{idPuzzle}_{objetos[o].item.name}_{c}";

    private void Reset()
    {
        completeOn = CompleteMode.WhenSolved;
    }
    protected override void OnOpened()
    {
        travado = WorldState.Has(FlagResolvido);

        onde = new int[objetos.Length];
        for (int o = 0; o < objetos.Length; o++)
        {
            onde[o] = -1;
            for (int c = 0; c < correntes.Length; c++)
            {
                if (WorldState.Has(Flag(o, c)))
                    onde[o] = c;
            }
        }
        for (int c = 0; c < correntes.Length; c++)
            DefinirComprimento(c, ComprimentoAlvo(c));
        DesenharPendurados();
    }
    public override bool OnItemDropped(CollectibleItem item)
    {
        if (travado || item == null)
            return false;

        int o = Array.FindIndex(objetos, x => x.item == item);
        int c = CorrenteSob(Pointer.current.position.ReadValue());
        if (o < 0 || c < 0)
            return false;

        Mover(o, c);
        return true;
    }
    private void Devolver(int o)
    {
        if (travado || Inventory.Current == null || !Inventory.Current.AddItem(objetos[o].item))
            return;

        Mover(o, -1);
    }
    private void Mover(int o, int c)
    {
        if (onde[o] >= 0)
            WorldState.Unset(Flag(o, onde[o]));
        onde[o] = c;
        if (c >= 0)
            WorldState.Set(Flag(o, c));

        DesenharPendurados();
        Tocar(somCorrente);

        if (Alinhado())
        {
            travado = true;
            WorldState.Set(FlagResolvido);
        }

        StopAllCoroutines();
        StartCoroutine(Animar());
    }
    private bool Alinhado()
    {
        if (Array.IndexOf(onde, -1) >= 0)
            return false;

        for (int c = 1; c < correntes.Length; c++)
        {
            if (PesoTotal(c) != PesoTotal(0))
                return false;
        }
        return true;
    }
    private int PesoTotal(int c)
    {
        int total = correntes[c].pesoInicial;
        for (int o = 0; o < objetos.Length; o++)
        {
            if (onde[o] == c)
                total += objetos[o].peso;
        }
        return total;
    }
    private int CorrenteSob(Vector2 tela)
    {
        return Array.FindIndex(correntes,
            c => RectTransformUtility.RectangleContainsScreenPoint(c.areaDeSoltar, tela, null));
    }
    private float ComprimentoAlvo(int c)
    {
        return Mathf.Min(comprimentoBase + PesoTotal(c) * pixelsPorPeso, comprimentoMaximo);
    }
    private void DefinirComprimento(int c, float valor)
    {
        correntes[c].corrente.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, valor);
    }
    private IEnumerator Animar()
    {
        float[] inicio = Array.ConvertAll(correntes, c => c.corrente.rect.height);

        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / Mathf.Max(0.01f, duracao));
            for (int c = 0; c < correntes.Length; c++)
                DefinirComprimento(c, Mathf.SmoothStep(inicio[c], ComprimentoAlvo(c), t));
            yield return null;
        }
        if (!travado)
            yield break;

        Tocar(somResolvido);
        yield return new WaitForSeconds(1f);
        Complete();
    }
    private void DesenharPendurados()
    {
        foreach (Corrente c in correntes)
        {
            foreach (Transform filho in c.pendurados)
            {
                filho.gameObject.SetActive(false);
                Destroy(filho.gameObject);
            }
        }
        for (int o = 0; o < objetos.Length; o++)
        {
            if (onde[o] < 0)
                continue;

            int indice = o;
            var go = new GameObject(objetos[o].item.ItemName, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(correntes[onde[o]].pendurados, false);
            ((RectTransform)go.transform).sizeDelta = tamanhoIcone;

            Image imagem = go.GetComponent<Image>();
            imagem.sprite = objetos[o].item.Sprite;
            imagem.preserveAspect = true;
            go.GetComponent<Button>().onClick.AddListener(() => Devolver(indice));
        }
    }
    private static void Tocar(EventReference som)
    {
        if (!som.IsNull)
            RuntimeManager.PlayOneShot(som);
    }
}