using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public int numberOfLevels, levelsWon;
    public bool isTimer, isMusicMute, isSoundMute, isOnMobile, doNotShowConfirm, firstTimePlaying;
    public float musicVolume, soundVolume;
    public float[] timeArr;

    private void Awake()
    {
        //PlayerPrefs.DeleteAll();//THIS IS ONLY FOR TESTING!
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (PlayerPrefs.HasKey("levelSelectPos")) // If user has played before
        {
            isTimer = (PlayerPrefs.GetInt("isTimer") == 1);
            isMusicMute = (PlayerPrefs.GetInt("isMusicMute") == 1);
            isSoundMute = (PlayerPrefs.GetInt("isSoundMute") == 1);
            isOnMobile = (PlayerPrefs.GetInt("isOnMobile") == 1); // Do not put in "else" bc isOnMobile is set in MainMenuUI
            doNotShowConfirm = (PlayerPrefs.GetInt("doNotShowConfirm") == 1);
            musicVolume = PlayerPrefs.GetFloat("musicVolume");
            soundVolume = PlayerPrefs.GetFloat("soundVolume");
        }
        else
        {
            firstTimePlaying = true;
            PlayerPrefs.SetInt("isTimer", 0);
            PlayerPrefs.SetInt("isMusicMute", 0);
            PlayerPrefs.SetInt("isSoundMute", 0);
            PlayerPrefs.SetInt("doNotShowConfirm", 0);
            PlayerPrefs.SetFloat("musicVolume", 0.5f);
            PlayerPrefs.SetFloat("soundVolume", 0.5f);
            PlayerPrefs.SetFloat("levelSelectPos", 0f);
        }
        for (int i = 0; i < numberOfLevels; i++)
        {
            string levelIndex = i.ToString();
            if (PlayerPrefs.HasKey("time" + levelIndex))
            {
                float thisTime = PlayerPrefs.GetFloat("time" + levelIndex);
                timeArr[i] = thisTime;

                if (thisTime != 3599)
                {
                    levelsWon++;
                }
            }
            else
            {
                PlayerPrefs.SetFloat("time" + levelIndex, 3599);
            }
        }
        PlayerPrefs.Save();
    }

    public void SaveLevel(int levelIndex, float currentTime)
    {
        string levelIndexName = levelIndex.ToString();
        float previousTime = timeArr[levelIndex];
        if (previousTime == 3599 && currentTime != 3599)
        {
            levelsWon++;
        }
        if (currentTime < previousTime)
        {
            timeArr[levelIndex] = currentTime;
            PlayerPrefs.SetFloat("time" + levelIndexName, currentTime);
        }
        PlayerPrefs.Save();
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetInt("isTimer", Convert.ToInt32(isTimer));
        PlayerPrefs.SetInt("isMusicMute", Convert.ToInt32(isMusicMute));
        PlayerPrefs.SetInt("isSoundMute", Convert.ToInt32(isSoundMute));
        PlayerPrefs.SetInt("isOnMobile", Convert.ToInt32(isOnMobile));
        PlayerPrefs.SetInt("doNotShowConfirm", Convert.ToInt32(doNotShowConfirm));
        PlayerPrefs.SetFloat("musicVolume", musicVolume);
        PlayerPrefs.SetFloat("soundVolume", soundVolume);
        PlayerPrefs.Save();
    }

    public void SaveLevelSelectPos(float levelSelectPos)
    {
        PlayerPrefs.SetFloat("levelSelectPos", levelSelectPos);
        PlayerPrefs.Save();
    }

    public void SaveMobileState()
    {
        PlayerPrefs.SetInt("isOnMobile", Convert.ToInt32(isOnMobile));
        PlayerPrefs.Save();
    }

    public void SaveRestartConfirm()
    {
        PlayerPrefs.SetInt("doNotShowConfirm", Convert.ToInt32(doNotShowConfirm));
        PlayerPrefs.Save();
    }

    public float GetLevelSelectPos()
    {
        return PlayerPrefs.GetFloat("levelSelectPos");
    }
}
