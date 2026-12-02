using UnityEngine;

public class DialogoLogUI : MonoBehaviour
{
    [Header("Painel")]
    [SerializeField] private RectTransform _log;
    [Tooltip("Fração da largura da tela ocupada pelo log")]
    [SerializeField, Range(0.1f, 1.0f)] private float _largura = 0.2f;

    [Header("Lista")]
    [SerializeField] private Transform _conteudo;
    [SerializeField] private DialogoLogEntrada _entradaPrefab;
    [SerializeField] private GameObject _mensagemVazia;

    [ContextMenu("Reconstruir")]
    private void Reconstruir()
    {
        AplicarLargura();
        
        foreach(Transform child in _conteudo)
        {
            Destroy(child.gameObject);
        }

        foreach(DialogoSequencia sequencia in DialogoLog.Sequencias)
        {
            DialogoLogEntrada entrada = Instantiate(_entradaPrefab, _conteudo);
            entrada.Configurar(sequencia);
        }

        if (DialogoLog.Sequencias.Count == 0)
        {
            _mensagemVazia.SetActive(true);
        }

        else
        {
            _mensagemVazia.SetActive(false);
        }

    }
    private void AplicarLargura()
    {
        Vector2 anchorMaxCopy = new Vector2(_largura, 1f);
        _log.anchorMax = anchorMaxCopy;
        _log.offsetMax = Vector2.zero;
        _log.offsetMin = Vector2.zero;
    }
}
