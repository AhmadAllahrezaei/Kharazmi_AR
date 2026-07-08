using UnityEngine;

public class SuspectAudioController : MonoBehaviour
{
    [SerializeField] private AudioClip audioClip;
    private AudioSource audioSource;

    private bool hasStarted = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClip;
    }

    public void OnTrackingFound()
    {
        if (!hasStarted)
        {
            audioSource.Play();
            hasStarted = true;
        }
        else
        {
            if (!audioSource.isPlaying)
                audioSource.UnPause();
        }
    }

    public void OnTrackingLost()
    {
        if (audioSource.isPlaying)
            audioSource.Pause();
    }
}