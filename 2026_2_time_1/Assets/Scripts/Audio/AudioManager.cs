using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    [Header("Volume")]
    [Range(0, 1)]
    public float masterVolume = 1;
    [Range(0, 1)]
    public float musicVolume = 1;
    [Range(0, 1)]
    public float ambienceVolume = 1;
    [Range(0, 1)]
    public float SFXVolume = 1;

    private Bus masterBus;
    private Bus musicBus;
    private Bus ambienceBus;
    private Bus sfxBus;
    

    private List<EventInstance> eventInstances;
    private List<StudioEventEmitter> eventEmitters;

    private EventInstance ambienceEventInstance;
    private EventInstance musicEventInstance;
    private EventInstance lightEventInstance;

    

    public static AudioManager instance { get; private set; }

    private void Awake()
    {
        // Se já existe um AudioManager (o persistente), destrói esta cópia
        if (instance != null && instance != this)
        {
            Debug.Log("AudioManager duplicado destruído (esperado ao voltar para a cena inicial).");
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        eventInstances = new List<EventInstance>();
        eventEmitters = new List<StudioEventEmitter>();

        masterBus = RuntimeManager.GetBus("bus:/");
        musicBus = RuntimeManager.GetBus("bus:/MX");
        ambienceBus = RuntimeManager.GetBus("bus:/Ambience");
        sfxBus = RuntimeManager.GetBus("bus:/SFX");
    }

    private void Start()
    {
        // Cópias destruídas no Awake não devem iniciar música
        if (instance != this) return;

        InitializeAmbience(FMODEvents.instance.ambience);
        InitializeMusic(FMODEvents.instance.music);

        //reconhecer quarto do piano
        Scene currentScene = SceneManager.GetActiveScene();

        bool pianoRoom =
            currentScene.name == "Cuzinha" ||
            currentScene.name == "pianozoom";

        SetPianoRoom(pianoRoom);

        //reconhecer luz ligada
        UpdateLightAmbience(WorldState.Has("Luz") || WorldState.Has("Luz2"));
    }

    private void Update()
    {
        // Cópia destruída no Awake não tem buses inicializados
        if (instance != this) return;

        masterBus.setVolume(masterVolume);
        musicBus.setVolume(musicVolume);
        ambienceBus.setVolume(ambienceVolume);
        sfxBus.setVolume(SFXVolume);

        if (lightEventInstance.isValid())
        {
            lightEventInstance.getPlaybackState(out PLAYBACK_STATE playbackState);

            if (playbackState == PLAYBACK_STATE.STOPPED)
            {
                eventInstances.Remove(lightEventInstance);
                lightEventInstance.release();
                lightEventInstance.clearHandle();
            }
        }
    }

    private void OnDestroy()
    {
        // Só o AudioManager original faz a limpeza
        if (instance == this)
            CleanUp();
    }

    private void InitializeAmbience(EventReference ambienceEventReference)
    {
        ambienceEventInstance = CreateInstance(ambienceEventReference);
        ambienceEventInstance.start();
    }

    private void InitializeMusic(EventReference musicEventReference)
    {
        musicEventInstance = CreateInstance(musicEventReference);
        musicEventInstance.start();
    }

    // public void SetAmbienceParameter(string parameterName, float parameterValue)
    // {
    //     ambienceEventInstance.setParameterByName(parameterName, parameterValue);
    // }

    // public void SetMusicArea(MusicArea area)
    // {
    //     musicEventInstance.setParameterByName("area", (float) area);
    // }

    public void PlayOneShot(EventReference sound, Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(sound, worldPos);
    }

    public EventInstance CreateInstance(EventReference eventReference)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstances.Add(eventInstance);
        return eventInstance;
    }

    public StudioEventEmitter InitializeEventEmitter(EventReference eventReference, GameObject emitterGameObject)
    {
        StudioEventEmitter emitter = emitterGameObject.GetComponent<StudioEventEmitter>();
        emitter.EventReference = eventReference;
        eventEmitters.Add(emitter);
        return emitter;
    }

    private void CleanUp()
    {
        // stop and release any created instances
        foreach (EventInstance eventInstance in eventInstances)
        {
            eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            eventInstance.release();
        }
        eventInstances.Clear();

        // stop all of the event emitters, because if we don't they may hang around in other scenes
        foreach (StudioEventEmitter emitter in eventEmitters)
        {
            if (emitter != null)
                emitter.Stop();
        }
        eventEmitters.Clear();
    }

    // parametro de nota para piano
    public void PlayPianoNote(
        EventReference pianoEvent,
        Vector3 position,
        int note)
    {
        if (pianoEvent.IsNull)
        {
            Debug.LogError("Piano EventReference is empty.");
            return;
        }

        var pianoInstance = RuntimeManager.CreateInstance(pianoEvent);

        if (!pianoInstance.isValid())
        {
            Debug.LogError(
                $"FMOD failed to create piano event: {pianoEvent}"
            );
            return;
        }

        FMOD.RESULT parameterResult =
            pianoInstance.setParameterByName("Note", note);

        if (parameterResult != FMOD.RESULT.OK)
        {
            Debug.LogError($"Failed to set Note parameter: {parameterResult}");
            pianoInstance.release();
            return;
        }

        pianoInstance.set3DAttributes(RuntimeUtils.To3DAttributes(position));

        FMOD.RESULT startResult = pianoInstance.start();

        if (startResult != FMOD.RESULT.OK)
        {
            Debug.LogError($"Failed to start piano event: {startResult}");
        }

        pianoInstance.release();
    }


    
    public void PlayDoorHandle()
    {
        RuntimeManager.PlayOneShot(FMODEvents.instance.doorHandle);
    }

    public void PlayQuadroSFX()
    {
        Debug.Log("PlayQuadroSFX called");

        if (FMODEvents.instance == null)
        {
            Debug.LogError("FMODEvents instance is NULL");
            return;
        }

        if (FMODEvents.instance.quadroSFX.IsNull)
        {
            Debug.LogError("Quadro SFX EventReference is empty");
            return;
        }

        Debug.Log("Playing Quadro SFX");
        RuntimeManager.PlayOneShot(FMODEvents.instance.quadroSFX);
    }

//ENTREI NO QUARTO PIANO COMECAR LOOP

    public void SetPianoRoom(bool inside)
    {
        if (!musicEventInstance.isValid())
            return;

        musicEventInstance.setParameterByName(
            "PianoRoomRequest",
            inside ? 1f : 0f
        );
    }


//adicionar elementos musicais dependendo da cena
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        WorldState.Changed += HandleWorldStateChanged;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        WorldState.Changed -= HandleWorldStateChanged;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool pianoRoom =
            scene.name == "Cuzinha" ||
            scene.name == "pianozoom";

        SetPianoRoom(pianoRoom);
    }


    //LUZ AMBIENCIA
    private void UpdateLightAmbience(bool isOn)
    {
        if (isOn)
        {
            if (lightEventInstance.isValid())
            {
                lightEventInstance.setParameterByName("LightOn", 1f);
                return;
            }

            if (FMODEvents.instance == null ||
                FMODEvents.instance.lightOnOff.IsNull)
            {
                Debug.LogError("Light On/Off event is not assigned.");
                return;
            }

            lightEventInstance = CreateInstance(FMODEvents.instance.lightOnOff);

            lightEventInstance.setParameterByName("LightOn", 1f);
            lightEventInstance.start();
        }
        else
        {
            if (lightEventInstance.isValid())
                lightEventInstance.setParameterByName("LightOn", 0f);
        }
    }


    //Detectar se a luz ligou
    private void HandleWorldStateChanged(string stateId)
    {
        if (stateId != "Luz" && stateId != "Luz2")
            return;

        bool algumaLuzLigada =
            WorldState.Has("Luz") || WorldState.Has("Luz2");

        UpdateLightAmbience(algumaLuzLigada);
    }
}





