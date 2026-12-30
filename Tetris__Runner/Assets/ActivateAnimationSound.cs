using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateAnimationSound : MonoBehaviour
{
    public AudioClip[] SoundEffects;

    public void TriggerParticle0(int i)
    {
        MusicManager.Instance.play_soundeffect(SoundEffects[i]);
    }
}
