using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(AudioSource))]
public class SoundEffectController : MonoBehaviour, IListenable
{
    #region IListenable_Properties
    public AudioClip AudioClip => _audioClip;
    [SerializeField] private AudioClip _audioClip;

    public AudioSource AudioSource => _audioSource;
    private AudioSource _audioSource;
    #endregion

    #region IListenable_Methods
    public void InitAudioSource()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.clip = AudioClip;

        _audioSource.playOnAwake = false;
    }

    // Reproducir de esta manera evita tener que asignar un clip al source
    public void PlayOnShot() => AudioSource.PlayOneShot(AudioClip);

    // Esta reproducci�n necesita tener que asignar un clip al source
    public void Play() => AudioSource.Play();

    // Detiene un clip si esta asignado y en reproducci�n
    public void Stop() => AudioSource.Stop();
    #endregion

    #region Unity_Events
    // Awake y no Start: corre antes de que la AudioSource pueda auto-reproducirse
    void Awake()
    {
        InitAudioSource();
    }

    // Update is called once per frame
    void Update()
    {

    }
    #endregion
}
