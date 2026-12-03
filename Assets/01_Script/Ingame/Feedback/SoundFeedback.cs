using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundFeedback : MonoBehaviour, IFeedback
{
    [Header("피치 범위")]
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void Play(ClickInfo clickInfo)
    {
        _audioSource.pitch = Random.Range(0.9f, 1.1f);
        _audioSource.PlayOneShot(_audioSource.clip);
    }
}
