using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // global singleton that any script can access by saying "GameManager.Instance.MyMethod()"
    public static GameManager Instance;

    [SerializeField] GameObject levelCanvas, sceneTransitionCanvas;
    [SerializeField] AudioClip buttonSound, mainMenuMusic, levelMusic;
    [SerializeField] Image sceneFade;
    [SerializeField] float visualFadeDuration;

    public AudioSource persistentSoundSource, nonpersistentSoundSource, mainMenuMusicSource, levelMusicSource;
    public AudioClip rotateSound, wallDisappearSound;
    public GameObject player;
    public Vector3 spawnPos;
    public bool isLevelSelect, isSwitchingScene, isFadingMusic;
    public string currentScene;

    [SerializeField] PlayerManager playerScript;
    public LevelUI levelUIScript;

    private void Awake()
    {
        // ensure only one GameManager instance exists
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
        currentScene = "MainMenu";
    }

    public void DisableCoreScene()
    {
        levelCanvas.SetActive(false);
    }

    public void EnableCoreScene()
    {
        levelCanvas.SetActive(true);
        //ResetLevel(); // SpawnPoint script already does this
    }

    public void SwitchScene(string newScene)
    {
        if (isSwitchingScene)
            return;

        StartCoroutine(SwitchSceneCoroutine(newScene));
    }

    IEnumerator SwitchSceneCoroutine(string newScene)
    {
        isSwitchingScene = true;

        sceneTransitionCanvas.SetActive(true);

        persistentSoundSource.PlayOneShot(buttonSound);
        nonpersistentSoundSource.Stop();

        // Fade in black
        yield return StartCoroutine(VisualFade(0f, 1f, sceneFade));

        // Start both operations without waiting for either one
        AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(currentScene);
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(newScene, LoadSceneMode.Additive);

        // Now wait until both are finished
        while (!unloadOperation.isDone || !loadOperation.isDone)
        {
            yield return null;
        }

        // Fade out black
        yield return StartCoroutine(VisualFade(1f, 0f, sceneFade));

        currentScene = newScene;
        levelUIScript.sceneName = currentScene;

        sceneTransitionCanvas.SetActive(false);

        isSwitchingScene = false;
    }

    IEnumerator VisualFade(float startAlpha, float endAlpha, Image target)
    {
        float elapsed = 0f;
        while (elapsed < visualFadeDuration)
        {
            elapsed += Time.deltaTime;
            //Mathf.Lerp() is linear interpolation which lets you quickly and smoothly move a value from one number to another
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / visualFadeDuration);
            Color color = target.color;
            color.a = alpha;
            target.color = color;
            yield return null;
        }
        Color finalColor = target.color;
        finalColor.a = endAlpha;
        target.color = finalColor;
    }

    public void PlayMainMenuMusic()
    {
        StartCoroutine(MusicCrossfade(levelMusicSource, mainMenuMusicSource));
    }

    public void PlayLevelMusic()
    {
        StartCoroutine(MusicCrossfade(mainMenuMusicSource, levelMusicSource));
    }

    IEnumerator MusicCrossfade(AudioSource oldSource, AudioSource newSource)
    {
        isFadingMusic = true;
        newSource.Play();

        float time = 0f;
        float maxMusicVolume = DataManager.Instance.musicVolume;

        while (time < 1f) // 1f is fade duration. Can change it to any value
        {
            time += Time.deltaTime;

            float t = time / 1f;

            oldSource.volume = (1f - t) * maxMusicVolume;
            newSource.volume = t * maxMusicVolume;

            yield return null; // needed for gradual crossFade (instead of all in one frame)
        }

        oldSource.Stop();
        oldSource.volume = 0f;
        newSource.volume = maxMusicVolume;
        isFadingMusic = false;
    }

    public void ResetLevel() // only called by SpawnPoint script so that spawn point exists before this happens
    {
        player.transform.position = spawnPos;
        playerScript.Setup();
        levelUIScript.Setup();
        levelMusicSource.UnPause();

        player.SetActive(true);
        playerScript.gameObject.SetActive(true);
        playerScript.enabled = true;
    }
}
