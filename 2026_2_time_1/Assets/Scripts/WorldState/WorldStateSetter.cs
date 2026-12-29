
using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public class WorldStateSetter : MonoBehaviour
{
    [Header("Audio")]
    [Tooltip("Toca só quando o estado muda")]
    [SerializeField] private EventReference changeSound;

    public void Set(string stateId)
    {
        if (WorldState.Set(stateId))
        {
            PlaySound();

            if (stateId == "Quadro")
                AudioManager.instance.PlayQuadroSFX();
        }
    }

    public void Unset(string stateId)
    {
        if (WorldState.Unset(stateId))
            PlaySound();
    }

    public void Toggle(string stateId)
    {
        if (WorldState.Has(stateId)) Unset(stateId);
        else Set(stateId);
    }

    private void PlaySound()
    {
        if (!changeSound.IsNull)
            RuntimeManager.PlayOneShot(changeSound, transform.position);
    }

    public void PlayDoorHandle()
    {
        if (!FMODEvents.instance.doorHandle.IsNull)
            RuntimeManager.PlayOneShot(FMODEvents.instance.doorHandle);
    }
}
