using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ReelsVideoPlayer : MonoBehaviour
{
    //public RawImage videoDisplay;
    public VideoPlayer videoPlayer;
    public VideoClip[] videoClips; // Assign 8 video clips in Inspector
    private int currentVideoIndex = 0;
    public GameObject playButton; public GameObject prevButton; public GameObject nextButton;
    public GameObject HeartButton, ThumbUpButton, ThubDownButton, ShareButton;
    private Transform head;
    bool isPlaying = false;
    void Start()
    {
        head = Microsoft.MixedReality.Toolkit.Utilities.CameraCache.Main.transform;
        //if (videoClips.Length > 0)
        //{
        //    PlayVideo(currentVideoIndex);
        //}
        ShowOnlyPlayButton();
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void Update()
    {
        if (head != null)
        {
            transform.LookAt(head.transform);
        }

    }
    public void PlayFirstVideo()
    {
        isPlaying = true;
        PlayVideo(0);
        playButton.SetActive(false);
        //nextButton.SetActive(true);
        //prevButton.SetActive(false);
    }
    public void ShowOnlyPlayButton()
    {
        playButton.SetActive(true);
        nextButton.SetActive(false);
        prevButton.SetActive(false);
        HeartButton.SetActive(false);
        ThumbUpButton.SetActive(false);
        ThubDownButton.SetActive(false);
        ShareButton.SetActive(false);
    }
    public void ShowOtherButtons()
    {
        playButton.SetActive(false);
        nextButton.SetActive(true);
        prevButton.SetActive(true);
        HeartButton.SetActive(true);
        ThumbUpButton.SetActive(true);
        ThubDownButton.SetActive(true);
        ShareButton.SetActive(true);
    }
    public void ShowReactionButtons()
    {
        HeartButton.SetActive(true);
        ThumbUpButton.SetActive(true);
        ThubDownButton.SetActive(true);
        ShareButton.SetActive(true);
    }
    public void HideAllButtons()
    {
        playButton.SetActive(false);
        nextButton.SetActive(true);
        prevButton.SetActive(true);
        HeartButton.SetActive(true);
        ThumbUpButton.SetActive(true);
        ThubDownButton.SetActive(true);
        ShareButton.SetActive(true);
    }
    public void PlayNextVideo()
    {
        GameManager.instance.saveData();
        if (currentVideoIndex < videoClips.Length - 1)
        {
            PlayVideo(++currentVideoIndex);
        }
    }

    public void PlayPreviousVideo()
    {
        GameManager.instance.saveData();
        if (currentVideoIndex > 0)
        {
            PlayVideo(--currentVideoIndex);
        }
    }

    private void PlayVideo(int index)
    {
        currentVideoIndex = index;
        videoPlayer.clip = videoClips[currentVideoIndex];
        videoPlayer.Play();
        UpdateButtons();
        GameManager.instance.isRecording = false;
    }
    private void UpdateButtons()
    {
        bool isLastVideo = currentVideoIndex == videoClips.Length - 1;

        //nextButton.SetActive(!isLastVideo);
        //prevButton.SetActive(currentVideoIndex > 0);
        //ShowReactionButtons();
        nextButton.SetActive(false);
        prevButton.SetActive(false);
        HeartButton.SetActive(false);
        ThumbUpButton.SetActive(false);
        ThubDownButton.SetActive(false);
        ShareButton.SetActive(false);
    }
    private void OnVideoEnd(VideoPlayer vp)
    {
        if (currentVideoIndex == videoClips.Length - 1) // If last video ends
        {
            playButton.SetActive(false);
            nextButton.SetActive(false);
            prevButton.SetActive(false);
        }
        else
        {
            ShowOtherButtons();
        }
        GameManager.instance.isRecording = true;
        
        // text?

    }
}
