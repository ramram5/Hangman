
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
    public Image creditsBackground;
    public Image playButtonImage;
    public Image settingsButtonImage;
    public Image creditsButtonImage;
    public Image themeButtonImage;
    public Image backButtonImage;
    public Image musicSliderFill;
    public Image musicSliderBackground;
    public Image soundToggleBackground;
    public TMP_Text playButtonText;
    public TMP_Text settingsButtonText;
    public TMP_Text creditsButtonText;
    public Image animalsButtonImage;
    public Image colorsButtonImage;
    public Image technologyButtonImage;
    public Image foodButtonImage;
    public Image natureButtonImage;
    public TMP_Text animalsButtonText;
    public TMP_Text colorsButtonText;
    public TMP_Text technologyButtonText;
    public TMP_Text foodButtonText;
    public TMP_Text natureButtonText;
    public TMP_Text categoryProgressText;
    public TMP_Text wordText;
    public TMP_Text clueText;
    public TMP_Text attemptsText;
    public TMP_Text messageText;
    public TMP_Text coinsText;

    [Header("Screen Titles")]
    public TMP_Text homeTitle;
    public TMP_Text categoryTitle;
    public TMP_Text gameTitle;
    public TMP_Text settingsTitle;
    public TMP_Text homeSubtitle;
    public TMP_Text themeLabel;
    public TMP_Text musicLabel;
    public TMP_Text soundLabel;
    public TMP_Text backButtonText;
    public TMP_Text creditsMembersText;
    public TMP_Text creditsTitleText;
    public TMP_Text creditsBackButtonText;
    public TMP_Text teamCreditsText;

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
    Color secondaryPanelColor;
    Color secondaryTextColor;
    Color borderColor;


    if (isDarkMode)
    {
        backgroundColor = new Color32(23, 45, 73, 255);
        textColor = Color.white;
        secondaryPanelColor = new Color32(41, 65, 95, 255);
    secondaryTextColor = new Color32(184, 204, 227, 255);
    borderColor = new Color32(52, 120, 212, 255);

        themeButtonText.text = "LIGHT MODE";
    }
    else
    {
        backgroundColor = new Color32(242, 245, 250, 255);
        textColor = new Color32(23, 45, 73, 255);
        secondaryPanelColor = Color.white;
        secondaryTextColor = new Color32(82, 103, 128, 255);
        borderColor = new Color32(220, 228, 239, 255);

        themeButtonText.text = "DARK MODE";
    }

    homeBackground.color = backgroundColor;
    categoryBackground.color = backgroundColor;
    gameBackground.color = backgroundColor;
    settingsBackground.color = backgroundColor;
    creditsBackground.color = backgroundColor;
    if (creditsTitleText != null)
    {
        creditsTitleText.color = isDarkMode
            ? new Color32(255, 200, 87, 255)
            : new Color32(23, 45, 73, 255);
    }

    if (creditsMembersText != null)
    {
        creditsMembersText.color = isDarkMode
            ? Color.white
            : new Color32(23, 45, 73, 255);

        string roleColor = isDarkMode ? "#FFC857" : "#3478D4";

        creditsMembersText.text = creditsMembersText.text
            .Replace("#FFC857", roleColor)
            .Replace("#3478D4", roleColor);
    }
        if (teamCreditsText != null)
    {
        teamCreditsText.color = isDarkMode
            ? Color.white
            : new Color32(23, 45, 73, 255);
    }

    if (creditsBackButtonText != null)
    {
        creditsBackButtonText.color = Color.white;
    }

    homeTitle.color = textColor;
    categoryTitle.color = textColor;
    gameTitle.color = textColor;
    settingsTitle.color = textColor;
    playButtonImage.color = new Color32(52, 120, 212, 255);

    settingsButtonImage.color = isDarkMode
        ? secondaryPanelColor
        : borderColor;

    creditsButtonImage.color = isDarkMode
        ? secondaryPanelColor
        : borderColor;
    playButtonText.color = Color.white;

    settingsButtonText.color = textColor;
    creditsButtonText.color = textColor;

    animalsButtonImage.color = Color.white;
    colorsButtonImage.color = Color.white;
    technologyButtonImage.color = Color.white;
    foodButtonImage.color = Color.white;
    natureButtonImage.color = Color.white;

    animalsButtonText.color = Color.white;
    colorsButtonText.color = Color.white;
    technologyButtonText.color = Color.white;
    foodButtonText.color = Color.white;
    natureButtonText.color = Color.white;

    homeSubtitle.color = secondaryTextColor;
    categoryProgressText.color = secondaryTextColor;
    wordText.color = textColor;
    clueText.color = secondaryTextColor;
    attemptsText.color = secondaryTextColor;
    messageText.color = textColor;
    themeLabel.color = textColor;
    themeButtonText.color = Color.white;
    musicLabel.color = textColor;
    soundLabel.color = textColor;
    backButtonText.color = textColor;
    themeButtonImage.color = isDarkMode
    ? secondaryPanelColor
    : borderColor;

    backButtonImage.color = isDarkMode
    ? secondaryPanelColor
    : borderColor;
    musicSliderFill.color = new Color32(52, 120, 212, 255);

    musicSliderBackground.color = isDarkMode
    ? secondaryPanelColor
    : borderColor;

    soundToggleBackground.color = isDarkMode
    ? secondaryPanelColor
    : borderColor;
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
