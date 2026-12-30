using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateParticles : MonoBehaviour
{
    public ParticleSystem[] Particles;

    public void TriggerParticle0(int i)
    {
        Particles[i].Play();
    }
}
