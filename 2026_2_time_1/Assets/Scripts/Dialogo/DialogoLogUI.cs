using UnityEngine;
using UnityEngine.InputSystem;


public class DialogoLogUI : MonoBehaviour
{
    public static DialogoLogUI Current { get; private set; }
    public static bool IsOpen => Current != null && Current._painel.activeSelf;
    
    [Header("Painel")]
    [SerializeField] private GameObject _painel;
    [SerializeField] private RectTransform _log;
    [Tooltip("Fração da largura da tela ocupada pelo log")]
    [SerializeField, Range(0.1f, 1.0f)] private float _largura = 0.2f;

    [Header("Input")]
    [SerializeField] private InputActionAsset _inputActions;

    private InputAction _alternarAction;
    private InputAction _cancelarAction;
    private float _timeScaleAnterior = 1f;

    [Header("Lista")]
    [SerializeField] private Transform _conteudo;
    [SerializeField] private DialogoLogEntrada _entradaPrefab;
    [SerializeField] private GameObject _mensagemVazia;
    
    private void Reconstruir()
    {
        AplicarLargura();
        if(_entradaPrefab == null)
        {
            Debug.LogError($"[DialogoLog] Entrada Prefab está vazio em '{name}'", this);
            return;
        }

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

    private void Awake()
    {
        _painel.SetActive(false);
        
        if(_inputActions == null)
        {
            Debug.LogError("O campo Input Actions está vazio");
            enabled = false;
            return;
        }

        _alternarAction = _inputActions.FindAction("Player/ToggleDialogueLog", throwIfNotFound: true);
        _cancelarAction = _inputActions.FindAction("Player/Cancel", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        Current = this;
        _alternarAction.Enable();
        _cancelarAction.Enable();
    }

    private void OnDisable()
    {
        if (Current == this) Current = null;
        Fechar();
    }

    public void Abrir()
    {
        if(IsOpen || !PodeAbrir())
        {
            return;
        }

        Reconstruir();

        _painel.SetActive(true);

        _timeScaleAnterior = Time.timeScale;

        Time.timeScale = 0;
    }

    public void Fechar()
    {
        if (!_painel.activeSelf)
        {
            return;
        }

        _painel.SetActive(false);

        Time.timeScale = _timeScaleAnterior;
    }

    public void Alternar()
    {
        if (_painel.activeSelf)
        {
            Fechar();
        }
        else
        {
            Abrir();
        }
    }

    private void Update()
    {
        
        if (_alternarAction.WasPressedThisFrame())
        {
            Alternar();
        }

        else if (IsOpen && _cancelarAction.WasPressedThisFrame())
        {
            Fechar();
        }

        else if(MemoryMapUI.IsOpen || Inventory.Current != null && Inventory.Current.IsOpen)
        {
            Fechar();
        }
    }

    private bool PodeAbrir()
    {
        //Resumindo essa linha enorme -> Não pode abrir o log quando:
        //um diálogo está acontecendo,
        //o mapa de memorias está aberto,
        //uma inspeção está acontecendo,
        //o inventário está aberto,
        //está em uma transição de cena.
        return !DialogoPlayer.IsOpen && !MemoryMapUI.IsOpen && !InspectionManager.IsOpen && !(Inventory.Current != null && Inventory.Current.IsOpen) && !(GameManager.Instance != null && GameManager.Instance.IsTransitioning); 
    }
}
