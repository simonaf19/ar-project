
using UnityEngine;
using UnityEngine.Video;
using Vuforia;

public class VideoWithAudio6 : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject manCharacter;
    public AudioSource manAudioSource;
    public AudioClip manAudioClip;
    public GameObject womanCharacter;
    public AudioSource womanAudioSource;
    public AudioClip womanAudioClip;

    public string locationKey;  // Assigned per target in Inspector
    private string SelectedLanguage;
    private bool hasPlayed = false;

    private ImageTargetBehaviour imageTargetBehaviour;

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
            Debug.Log($"Target {behaviour.TargetName} detected. Playing video for: {locationKey}");
            PlayVideoAndAudio();
        }
        else if (targetStatus.Status == Status.NO_POSE)
        {
            Debug.Log($"Target {behaviour.TargetName} lost. Stopping video for: {locationKey}");
            StopVideoAndAudio();
        }
    }

    private void PlayVideoAndAudio()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Play();
        }

        if (SelectedLanguage == "en" && manAudioClip != null && manAudioSource != null)
        {
            manAudioSource.clip = manAudioClip;
            manAudioSource.Play();
        }
        else if (SelectedLanguage == "si" && womanAudioClip != null && womanAudioSource != null)
        {
            womanAudioSource.clip = womanAudioClip;
            womanAudioSource.Play();
        }

        hasPlayed = true; 
    }

    private void StopVideoAndAudio()
    {
        if (manAudioSource != null && manAudioSource.isPlaying)
            manAudioSource.Stop();

        if (womanAudioSource != null && womanAudioSource.isPlaying)
            womanAudioSource.Stop();

        hasPlayed = false; 

        Destroy(gameObject); // Optional: if you want to clean up after play
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        if (!hasPlayed) return; 

        StopVideoAndAudio();

       
        MapManager.Instance.EnableCross(locationKey);
    }
}
