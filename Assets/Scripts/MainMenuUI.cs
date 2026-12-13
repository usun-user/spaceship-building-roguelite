using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Runtime.InteropServices;//

public class MainMenuUI : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern int IsMobileDevice();
#endif

    // "#" (hash symbol) starts a preprocessor directive, meaning it tells the C# compiler to make a decision before compiling the code
    // In this case it means "Only include this code (b/w the #) if we're building for WebGL and we are not running in the Unity Editor (or else the JavaScript mobile detection causes issues)"

    [SerializeField] GameObject currentPanel, settingsPanel, levelPanel, soundButton, musicButton, timerButton, mobileButton, quitButton;
    [SerializeField] TextMeshProUGUI timerToggleText, mobileToggleText;
    [SerializeField] TextMeshProUGUI[] timerTextArr;
    [SerializeField] Sprite soundOnSprite, soundOffSprite, musicOnSprite, musicOffSprite, timerOnSprite, timerOffSprite, mobileOnSprite, mobileOffSprite;
    [SerializeField] AudioClip buttonSound;
    [SerializeField] Slider soundSlider, musicSlider;
    [SerializeField] ScrollRect levelSelectScrollRect;
    [SerializeField] Toggle restartConfirmSettingsToggle;

    AudioSource persistentSoundSource, nonpersistentSoundSource, mainMenuMusicSource, levelMusicSource;
    GameObject previousPanel;
    bool hasChangedSettings;

    private bool DetectMobileDevice()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
    return IsMobileDevice() == 1;
#else
        return Application.isMobilePlatform;
#endif
    }

    void Start()
    {
        persistentSoundSource = GameManager.Instance.persistentSoundSource;
        nonpersistentSoundSource = GameManager.Instance.nonpersistentSoundSource;
        mainMenuMusicSource = GameManager.Instance.mainMenuMusicSource;
        levelMusicSource = GameManager.Instance.levelMusicSource;

        bool isCurrentlyMusicMute = DataManager.Instance.isMusicMute;
        mainMenuMusicSource.mute = isCurrentlyMusicMute;
        levelMusicSource.mute = isCurrentlyMusicMute;
        if (isCurrentlyMusicMute)
        {
            musicButton.GetComponent<Image>().sprite = musicOffSprite;
        }
        else
        {
            musicButton.GetComponent<Image>().sprite = musicOnSprite;
        }

        bool isCurrentlySoundMute = DataManager.Instance.isSoundMute;
        persistentSoundSource.mute = isCurrentlySoundMute;
        nonpersistentSoundSource.mute = isCurrentlySoundMute;
        if (isCurrentlySoundMute)
        {
            soundButton.GetComponent<Image>().sprite = soundOffSprite;
        }
        else
        {
            soundButton.GetComponent<Image>().sprite = soundOnSprite;
        }

        float savedMusicVolume = DataManager.Instance.musicVolume;
        float savedSoundVolume = DataManager.Instance.soundVolume;
        if (!GameManager.Instance.isFadingMusic)
        {
            mainMenuMusicSource.volume = savedMusicVolume;
            levelMusicSource.volume = savedMusicVolume;

            persistentSoundSource.volume = savedSoundVolume;
            nonpersistentSoundSource.volume = savedSoundVolume;

        }
        musicSlider.value = savedMusicVolume;
        soundSlider.value = savedSoundVolume;

        restartConfirmSettingsToggle.SetIsOnWithoutNotify(!DataManager.Instance.doNotShowConfirm);

        if (DataManager.Instance.isTimer)
        {
            timerToggleText.text = "Timer on";
            foreach (TextMeshProUGUI timerText in timerTextArr)
            {
                timerText.gameObject.SetActive(true);
            }
            timerButton.GetComponent<Image>().sprite = timerOnSprite;
        }

        for (int i = 0; i < DataManager.Instance.numberOfLevels; i++)
        {
            TimeSpan time = TimeSpan.FromSeconds(DataManager.Instance.timeArr[i]);
            if (time.TotalMinutes >= 1)
            {
                timerTextArr[i].text = time.ToString(@"m\:ss\.ff");
            }
            else
            {
                timerTextArr[i].text = time.ToString(@"s\.ff");
            }
        }

        if (DataManager.Instance.firstTimePlaying)
        {
            DataManager.Instance.isOnMobile = DetectMobileDevice();
            DataManager.Instance.SaveMobileState();
            DataManager.Instance.firstTimePlaying = false;
        }

        if (DataManager.Instance.isOnMobile)
        {
            mobileToggleText.text = "Mobile: on";
            mobileButton.GetComponent<Image>().sprite = mobileOnSprite;
        }
        else
        {
            mobileToggleText.text = "Mobile: off";
            mobileButton.GetComponent<Image>().sprite = mobileOffSprite;
        }


        levelSelectScrollRect.horizontalNormalizedPosition = DataManager.Instance.GetLevelSelectPos();

        if (GameManager.Instance.isLevelSelect)
        {
            ChangePanel(levelPanel);
        }

        hasChangedSettings = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel.activeSelf)
            {
                ReturnToPreviousPanel();
            }
            else
            {
                ChangePanel(settingsPanel);
            }
        }
    }

    public void ChangePanel(GameObject newPanel)
    {
        currentPanel.SetActive(false);
        if (newPanel == levelPanel)
        {
            if (!GameManager.Instance.isLevelSelect)
            {
                persistentSoundSource.PlayOneShot(buttonSound);
            }
        }
        else
        {
            persistentSoundSource.PlayOneShot(buttonSound);
        }
        previousPanel = currentPanel;
        currentPanel = newPanel;
        newPanel.SetActive(true);
    }

    public void ReturnToPreviousPanel()
    {
        currentPanel.SetActive(false);
        persistentSoundSource.PlayOneShot(buttonSound);
        if ((currentPanel == settingsPanel) && hasChangedSettings)
        {
            hasChangedSettings = false;
            DataManager.Instance.SaveSettings();
        }
        currentPanel = previousPanel;
        previousPanel.SetActive(true);
    }

    public void PlayLevel(string levelName)
    {
        DataManager.Instance.SaveLevelSelectPos(levelSelectScrollRect.horizontalNormalizedPosition);
        GameManager.Instance.PlayLevelMusic();
        GameManager.Instance.SwitchScene(levelName);
        GameManager.Instance.EnableCoreScene();
    }

    public void ToggleTimer()
    {
        persistentSoundSource.PlayOneShot(buttonSound);
        if (DataManager.Instance.isTimer)
        {
            foreach (TextMeshProUGUI timerText in timerTextArr)
            {
                timerText.gameObject.SetActive(false);
            }
            timerToggleText.gameObject.SetActive(true);
            timerToggleText.text = "Timer off";
            timerButton.GetComponent<Image>().sprite = timerOffSprite;
            DataManager.Instance.isTimer = false;
        }
        else
        {
            foreach (TextMeshProUGUI timerText in timerTextArr)
            {
                timerText.gameObject.SetActive(true);
            }
            timerToggleText.text = "Timer on";
            timerButton.GetComponent<Image>().sprite = timerOnSprite;
            DataManager.Instance.isTimer = true;
        }
        hasChangedSettings = true;
    }

    public void ToggleSoundEffects()
    {
        if (persistentSoundSource.mute)
        {
            soundButton.GetComponent<Image>().sprite = soundOnSprite;
            persistentSoundSource.mute = false;
            nonpersistentSoundSource.mute = false;
            DataManager.Instance.isSoundMute = false;
        }
        else
        {
            soundButton.GetComponent<Image>().sprite = soundOffSprite;
            persistentSoundSource.mute = true;
            nonpersistentSoundSource.mute = true;
            DataManager.Instance.isSoundMute = true;
        }
        hasChangedSettings = true;
    }

    public void ToggleMusic()
    {
        if (mainMenuMusicSource.mute)
        {
            musicButton.GetComponent<Image>().sprite = musicOnSprite;
            mainMenuMusicSource.mute = false;
            levelMusicSource.mute = false;
            DataManager.Instance.isMusicMute = false;
        }
        else
        {
            musicButton.GetComponent<Image>().sprite = musicOffSprite;
            mainMenuMusicSource.mute = true;
            levelMusicSource.mute = true;
            DataManager.Instance.isMusicMute = true;
        }
        hasChangedSettings = true;
    }

    public void OnSoundSliderChanged()
    {
        persistentSoundSource.volume = soundSlider.value;
        nonpersistentSoundSource.volume = soundSlider.value;
        DataManager.Instance.soundVolume = soundSlider.value;
        hasChangedSettings = true;
    }

    public void OnMusicSliderChanged()
    {
        mainMenuMusicSource.volume = musicSlider.value;
        levelMusicSource.volume = musicSlider.value;
        DataManager.Instance.musicVolume = musicSlider.value;
        hasChangedSettings = true;
    }

    public void ToggleMobileMode()
    {
        persistentSoundSource.PlayOneShot(buttonSound);
        DataManager.Instance.isOnMobile = !DataManager.Instance.isOnMobile;
        if (DataManager.Instance.isOnMobile)
        {
            mobileToggleText.text = "Mobile: on";
            mobileButton.GetComponent<Image>().sprite = mobileOnSprite;
            //Screen.fullScreen = true;
        }
        else
        {
            mobileToggleText.text = "Mobile: off";
            mobileButton.GetComponent<Image>().sprite = mobileOffSprite;
        }
        DataManager.Instance.SaveMobileState();
    }

    public void ToggleRestartConfirmSettings()
    {
        DataManager.Instance.doNotShowConfirm = !DataManager.Instance.doNotShowConfirm;
        hasChangedSettings = true;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}