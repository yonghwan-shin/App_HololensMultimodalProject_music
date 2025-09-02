using TMPro;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public TextMesh titleText;
    public AudioSource audioSource; // AudioSource component
    public AudioClip[] musicTracks; // Array to hold 5 MP3 files
    private int currentTrackIndex = 0; // Track position
    private bool hasStarted = false; // Flag to check if first play

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>(); // Assign AudioSource if not set
        UpdateTitle(); // Update song title

    }

    public void TogglePlayPause()
    {
        Debug.Log("Toggle Play");
        if (!hasStarted) // If first time playing
        {
            currentTrackIndex = 0; // Start from the first track
            PlayTrack(currentTrackIndex);
            hasStarted = true;
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Pause();
            else
                audioSource.Play();
        }
    }

    void PlayTrack(int index)
    {
        if (index >= 0 && index < musicTracks.Length)
        {
            audioSource.clip = musicTracks[index];
            audioSource.Play();
            UpdateTitle(); // Update song title

        }
    }

    public void NextTrack()
    {
        currentTrackIndex = (currentTrackIndex + 1) % musicTracks.Length;
        PlayTrack(currentTrackIndex);
    }

    public void PreviousTrack()
    {
        currentTrackIndex = (currentTrackIndex - 1 + musicTracks.Length) % musicTracks.Length;
        PlayTrack(currentTrackIndex);
    }
    void UpdateTitle()
    {
        if (titleText != null && audioSource.clip != null)
        {
            string rawTitle = audioSource.clip.name;
            string formattedTitle = FormatTitle(rawTitle);
            titleText.text = formattedTitle;
        }
    }
    string FormatTitle(string title)
    {
        // Replace dashes with spaces
        string cleanedTitle = title.Replace("-", " ");

        // Capitalize first letter of each word
        string[] words = cleanedTitle.Split(' ');
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
                words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
        }

        return string.Join(" ", words);
    }
}
