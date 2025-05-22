using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using Vuforia;

public class VideoWithAudio : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject manCharacter;
    public AudioSource manAudioSource;
    public AudioClip manAudioClip;
    public GameObject womanCharacter;
    public AudioSource womanAudioSource;
    public AudioClip womanAudioClip;
    public GameObject locationCross;

    private string SelectedLanguage;
    private bool hasPlayed = false;

    private ImageTargetBehaviour imageTargetBehaviour;

    private bool hasStopped = false;


    void Start()
    {
        imageTargetBehaviour = GetComponent<ImageTargetBehaviour>();

        if (imageTargetBehaviour != null)
        {
            imageTargetBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoFinished;
        }

        SelectedLanguage = PlayerPrefs.GetString("SelectedLanguage", "en");

        if (SelectedLanguage == "en")
        {
            manCharacter.SetActive(true);
            womanCharacter.SetActive(false);
        }
        else if (SelectedLanguage == "si")
        {
            manCharacter.SetActive(false);
            womanCharacter.SetActive(true);
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        if ((targetStatus.Status == Status.TRACKED || targetStatus.Status == Status.EXTENDED_TRACKED) && !hasPlayed)
        {
            PlayVideoAndAudio();
            hasPlayed = true;
        }
        else if (targetStatus.Status == Status.NO_POSE)
        {
            StopVideoAndAudio();
            hasPlayed = false;
        }
    }

    private void PlayVideoAndAudio()
    {
        if (videoPlayer != null)
        {
            Debug.Log("Playing video.");
            videoPlayer.Play();
        }

        if (SelectedLanguage == "en" && manAudioClip != null && manAudioSource != null)
        {
            manAudioSource.clip = manAudioClip;
            manAudioSource.Play();
            Debug.Log("Playing man audio.");
        }
        else if (SelectedLanguage == "si" && womanAudioClip != null && womanAudioSource != null)
        {
            womanAudioSource.clip = womanAudioClip;
            womanAudioSource.Play();
            Debug.Log("Playing woman audio.");
        }
    }

    private void StopVideoAndAudio()
    {
        if (hasStopped)
            return;  // Exit if already stopped

        hasStopped = true;
        Debug.Log("StopVideoAndAudio() called.");

        // Stop audio
        if (manAudioSource != null && manAudioSource.isPlaying)
            manAudioSource.Stop();

        if (womanAudioSource != null && womanAudioSource.isPlaying)
            womanAudioSource.Stop();

        // Destroy this GameObject (video + script + related content)
        Destroy(gameObject);
    }



    private void OnVideoFinished(VideoPlayer vp)
    {
        StopVideoAndAudio();

        if (locationCross != null)
        {
            locationCross.SetActive(true);
            Debug.Log("Cross enabled for this location." + locationCross.name);

        }
        else
        {
            Debug.LogWarning("crossForThisLocation is not assigned.");
        }
    }


}
