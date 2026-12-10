using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class configScript : MonoBehaviour
{
    public Slider sliderVolume;
    public Slider sliderBrightness;
    public Toggle toggleMusic;
    public Button saveButton;

    public AudioSource audioSource;
    public AudioMixer audioMixer;

    public GUIScript guiScript;

    // New keys: the old "Volume"/"Brightness"/"Music" entries were overwritten with the
    // current state on every start (Brightness with Screen.brightness), so they hold no settings.
    private const string VolumeKey = "Settings.Volume";
    private const string BrightnessKey = "Settings.Brightness";
    private const string MusicKey = "Settings.Music";

    private static Image brightnessOverlay;

    private bool initialized;

    public void Start()
    {
        // The Save button's onClick is wired to Start() in the prefab: run the setup only once.
        if (initialized) return;
        initialized = true;

        sliderVolume.value = PlayerPrefs.GetFloat(VolumeKey, CurrentMixerVolume());
        sliderBrightness.value = PlayerPrefs.GetFloat(BrightnessKey, 100f);
        toggleMusic.isOn = PlayerPrefs.GetInt(MusicKey, 1) == 1;

        sliderVolume.onValueChanged.AddListener(ChangeVolume);
        sliderBrightness.onValueChanged.AddListener(ChangeBrightness);
        toggleMusic.onValueChanged.AddListener(ChangeMusic);
        saveButton.onClick.AddListener(SaveConfig);

        ChangeVolume(sliderVolume.value);
        ChangeBrightness(sliderBrightness.value);
        ChangeMusic(toggleMusic.isOn);
    }

    // Applies what was saved last time. GUIScript calls this when a level starts,
    // because this component only wakes up once the settings screen is opened.
    public void ApplySavedSettings()
    {
        if (PlayerPrefs.HasKey(VolumeKey)) ChangeVolume(PlayerPrefs.GetFloat(VolumeKey));
        ChangeBrightness(PlayerPrefs.GetFloat(BrightnessKey, 100f));
        ChangeMusic(PlayerPrefs.GetInt(MusicKey, 1) == 1);
    }

    // The mixer volume as a slider value (0-100).
    private float CurrentMixerVolume()
    {
        float decibels = audioMixer != null && audioMixer.GetFloat("Volume", out float value) ? value : 0f;
        return Mathf.Clamp(Mathf.Pow(10f, decibels / 20f) * 100f, 0f, 100f);
    }

    public void ChangeVolume(float newVolume)
    {
        newVolume = Mathf.Clamp(newVolume, 0f, 100f);
        // Log10(0) is -Infinity, which the mixer cannot take: stop at -80 dB, its silence.
        float normalizedVolume = Mathf.Max(newVolume / 100f, 0.0001f);
        float logarithmicVolume = Mathf.Log10(normalizedVolume) * 20;
        if (audioMixer != null) audioMixer.SetFloat("Volume", logarithmicVolume);
    }

    public void ChangeBrightness(float newBrightness)
    {
        newBrightness = Mathf.Clamp(newBrightness, 0f, 100f);
        float normalizedBrightness = newBrightness / 100f;

        // Screen.brightness only exists on phones. Everywhere else, dim with a black layer
        // over the whole screen; it never gets fully black, so the slider stays visible.
        if (brightnessOverlay == null)
        {
            if (normalizedBrightness >= 1f) return;

            GameObject overlay = new GameObject("BrightnessOverlay", typeof(Canvas), typeof(Image));
            Canvas canvas = overlay.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;
            brightnessOverlay = overlay.GetComponent<Image>();
            brightnessOverlay.raycastTarget = false;
        }

        float dim = (1f - normalizedBrightness) * 0.85f;
        brightnessOverlay.color = new Color(0f, 0f, 0f, dim);
        brightnessOverlay.enabled = dim > 0f;
    }

    public void ChangeMusic(bool estado)
    {
        List<AudioSource> levelMusic = LevelMusic();
        if (levelMusic.Count > 0)
        {
            // In a level the music is the level's own looping track, not this screen's preview
            // source, which used to start a second song on top whenever the settings opened.
            if (audioSource != null)
            {
                audioSource.playOnAwake = false;
                audioSource.Stop();
            }

            foreach (AudioSource music in levelMusic) music.mute = !estado;
            return;
        }

        if (audioSource == null) return;
        if (estado)
        {
            if (!audioSource.isPlaying) audioSource.Play();
        }
        else
        {
            audioSource.Stop();
        }
    }

    private List<AudioSource> LevelMusic()
    {
        List<AudioSource> music = new List<AudioSource>();
        foreach (AudioSource source in FindObjectsOfType<AudioSource>())
        {
            if (source != audioSource && source.loop) music.Add(source);
        }

        return music;
    }

    // Called when we click the "save" button.
    public void SaveConfig()
    {
        PlayerPrefs.SetFloat(VolumeKey, sliderVolume.value);
        PlayerPrefs.SetFloat(BrightnessKey, sliderBrightness.value);
        PlayerPrefs.SetInt(MusicKey, toggleMusic.isOn ? 1 : 0);
        PlayerPrefs.Save();
        if (guiScript != null) guiScript.returnToMenu();
    }
}
