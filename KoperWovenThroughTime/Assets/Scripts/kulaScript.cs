// using System.Collections;
// using UnityEngine;
// using UnityEngine.Video;
// using Vuforia;

// public class VideoWithAudio3 : MonoBehaviour
// {
//     public VideoPlayer videoPlayer;
//     public GameObject manCharacter;
//     public AudioSource manAudioSource;
//     public AudioClip manAudioClip;
//     public GameObject womanCharacter;
//     public AudioSource womanAudioSource;
//     public AudioClip womanAudioClip;

//    // public GameObject crossForThisLocation;

//     private string SelectedLanguage;
//     private bool hasPlayed = false;
//     private ImageTargetBehaviour imageTargetBehaviour;

//     void Start()
//     {
//         imageTargetBehaviour = GetComponent<ImageTargetBehaviour>();

//         if (imageTargetBehaviour != null)
//         {
//             imageTargetBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
//         }

//         if (videoPlayer != null)
//         {
//             videoPlayer.loopPointReached += OnVideoFinished;
//         }

//         SelectedLanguage = PlayerPrefs.GetString("SelectedLanguage", "en");

//         if (SelectedLanguage == "en")
//         {
//             manCharacter.SetActive(true);
//             womanCharacter.SetActive(false);
//         }
//         else if (SelectedLanguage == "si")
//         {
//             manCharacter.SetActive(false);
//             womanCharacter.SetActive(true);
//         }
//     }

//     private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
//     {
//         if ((targetStatus.Status == Status.TRACKED || targetStatus.Status == Status.EXTENDED_TRACKED) && !hasPlayed)
//         {
//             PlayVideoAndAudio();
//             hasPlayed = true;
//         }
//         else if (targetStatus.Status == Status.NO_POSE)
//         {
//             StopVideoAndAudio();
//             hasPlayed = false;
//         }
//     }

//     private void PlayVideoAndAudio()
//     {
//         videoPlayer?.Play();

//         if (SelectedLanguage == "en")
//         {
//             manAudioSource.clip = manAudioClip;
//             manAudioSource.Play();
//         }
//         else if (SelectedLanguage == "si")
//         {
//             womanAudioSource.clip = womanAudioClip;
//             womanAudioSource.Play();
//         }
//     }

//     private void StopVideoAndAudio()
//     {
//         manAudioSource?.Stop();
//         womanAudioSource?.Stop();

//         Destroy(gameObject);
//     }

//     private void OnVideoFinished(VideoPlayer vp)
//     {
//         StopVideoAndAudio();

//         /*if (crossForThisLocation != null)
//         {
//             crossForThisLocation.SetActive(true);
//         }*/
//     }
// }


using UnityEngine;
using UnityEngine.Video;
using Vuforia;

public class VideoWithAudio3 : MonoBehaviour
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

        hasPlayed = true; // ✅ Only set if this target actually started playing
    }

    private void StopVideoAndAudio()
    {
        if (manAudioSource != null && manAudioSource.isPlaying)
            manAudioSource.Stop();

        if (womanAudioSource != null && womanAudioSource.isPlaying)
            womanAudioSource.Stop();

        hasPlayed = false; // ✅ Reset for potential future reuse

        Destroy(gameObject); // Optional: if you want to clean up after play
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
      //  if (!hasPlayed) return; // ✅ Prevent multiple crosses from triggering

        StopVideoAndAudio();

        // ✅ This ensures only the correct location gets crossed
       // MapManager.Instance.EnableCross(locationKey);
    }
}

