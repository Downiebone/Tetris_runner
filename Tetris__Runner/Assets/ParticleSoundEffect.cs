using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleSoundEffect : MonoBehaviour
{
    private ParticleSystem _parentParticleSystem;

    private int _currentNumberOfParticles = 0;

    public AudioClip ParticleSound;

    [SerializeField] private float volume = 1;
    [SerializeField] private bool usePitchVarying = false;

    private void Start()
    {
        _parentParticleSystem = this.GetComponent<ParticleSystem>();

        if (MusicManager.Instance == null)
        {
            Destroy(this);
        }
    }

    private void Update()
    {
        if (_parentParticleSystem.particleCount > _currentNumberOfParticles)
        {
            MusicManager.Instance.play_soundeffect(ParticleSound, volume, usePitchVarying);
        }

        _currentNumberOfParticles = _parentParticleSystem.particleCount;
    }
}
