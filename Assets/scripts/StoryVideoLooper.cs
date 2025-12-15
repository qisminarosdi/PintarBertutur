using UnityEngine;
using UnityEngine.Video;

public class StoryVideoLooper : MonoBehaviour
{
    public AudioSource narrationAudio;
    public VideoPlayer videoPlayer;

    void Start()
    {
        videoPlayer.isLooping = true;
        videoPlayer.Play();
    }

    void Update()
    {
        if (!narrationAudio.isPlaying)
        {
            videoPlayer.isLooping = false;
            if (videoPlayer.isPlaying)
                videoPlayer.Stop();
        }
    }
}
