
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject homePanel;
    public GameObject settingsPanel;
    public GameObject categoryPanel;
    public GameObject gamePanel;

    [Header("Theme Backgrounds")]
    public Image homeBackground;
    public Image categoryBackground;
    public Image gameBackground;
    public Image settingsBackground;

    [Header("Screen Titles")]
    public TMP_Text homeTitle;
    public TMP_Text categoryTitle;
    public TMP_Text gameTitle;
    public TMP_Text settingsTitle;

    private bool isDarkMode = true;

    [Header("Settings UI")]
    public TMP_Text themeButtonText;
    public Slider musicSlider;
    public Toggle soundToggle;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioSource soundEffectsSource;
    [Header("Sound Effects Clips")]
    public AudioClip buttonClickClip;
    public AudioClip correctAnswerClip;
    public AudioClip wrongAnswerClip;
    public AudioClip victoryClip;
    public AudioClip defeatClip;
    private const string MusicVolumeKey = "MusicVolume";

    public void OpenSettings()
{
    homePanel.SetActive(false);
    settingsPanel.SetActive(true);
}

public void CloseSettings()
{
    settingsPanel.SetActive(false);
    homePanel.SetActive(true);
}

public void ToggleTheme()
{
    isDarkMode = !isDarkMode;

    PlayerPrefs.SetInt("DarkMode", isDarkMode ? 1 : 0);
    PlayerPrefs.Save();

    ApplyTheme();
}

void ApplyTheme()
{
    Color backgroundColor;
    Color textColor;

    if (isDarkMode)
    {
        backgroundColor = new Color32(23, 45, 73, 255);
        textColor = Color.white;

        themeButtonText.text = "LIGHT MODE";
    }
    else
    {
        backgroundColor = new Color32(242, 245, 250, 255);
        textColor = new Color32(23, 45, 73, 255);

        themeButtonText.text = "DARK MODE";
    }

    homeBackground.color = backgroundColor;
    categoryBackground.color = backgroundColor;
    gameBackground.color = backgroundColor;
    settingsBackground.color = backgroundColor;
    homeTitle.color = textColor;
    categoryTitle.color = textColor;
    gameTitle.color = textColor;
    settingsTitle.color = textColor;
}
void Start()
{
    isDarkMode = PlayerPrefs.GetInt("DarkMode", 1) == 1;

    ApplyTheme();

    float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);

    musicSlider.value = savedVolume;
    musicSource.volume = savedVolume;

    musicSource.Play();

    bool soundEnabled = PlayerPrefs.GetInt("SoundEffects", 1) == 1;

    soundToggle.isOn = soundEnabled;
    soundEffectsSource.mute = !soundEnabled;
}
public void ChangeMusicVolume()
{
    musicSource.volume = musicSlider.value;

    PlayerPrefs.SetFloat(MusicVolumeKey, musicSlider.value);
    PlayerPrefs.Save();
}

public void ToggleSoundEffects(bool isEnabled)
{
    soundEffectsSource.mute = !isEnabled;

    PlayerPrefs.SetInt("SoundEffects", isEnabled ? 1 : 0);
    PlayerPrefs.Save();
}
public void PlaySound(AudioClip clip)
{
    if (clip != null && soundEffectsSource != null)
    {
        soundEffectsSource.PlayOneShot(clip);
    }
}
public void PlayButtonClick()
{
    PlaySound(buttonClickClip);
}
}
