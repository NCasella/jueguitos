using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Agregamos un componente obligatorio -> Esto fueza a que unity agregue 
// el componente si no existe en el objeto.
[RequireComponent(typeof(AudioSource))]
public class SoundEffectController : MonoBehaviour, IListenable
{
    #region IListenable_Properties
    // El audio quedar� asignado por inspector
    public AudioClip AudioClip => _audioClip;
    /// SerializeField nos permite exponer una propiedad privada en el inspector
    [SerializeField] private AudioClip _audioClip;

    public AudioSource AudioSource => _audioSource;
    private AudioSource _audioSource;
    #endregion

    #region IListenable_Methods
    public void InitAudioSource()
    {
        // Asignar el componente AudioSource
        _audioSource = GetComponent<AudioSource>();
        // Asignamos el audio clip al AudioSource
        _audioSource.clip = AudioClip;
        // Un SFX nunca debe sonar solo al activarse el objeto: al reequipar
        // un arma el GameObject se reactiva y dispararia el clip.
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
