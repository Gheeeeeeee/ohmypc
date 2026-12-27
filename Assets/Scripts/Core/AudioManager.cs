using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float bgmVolume = 0.5f;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float footstepVolumeScale = 0.6f;

    [Header("BGM Clips")]
    [SerializeField] private AudioClip menuBgmClip;      // Dipakai di MainMenu & Result
    [SerializeField] private AudioClip gameplayBgmClip;  // Opsional untuk Gameplay

    [Header("UI SFX")]
    [SerializeField] private AudioClip buttonClickClip;

    [Header("Gameplay SFX")]
    [SerializeField] private AudioClip footstepClip;
    [SerializeField] private AudioClip moveLaneClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip slideClip;
    [SerializeField] private AudioClip stumbleClip;
    [SerializeField] private AudioClip guardAppearClip;
    [SerializeField] private AudioClip crashClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        PlayBgmForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBgmForScene(scene.name);
    }

    private void PlayBgmForScene(string sceneName)
    {
        if (sceneName == "MainMenu" || sceneName == "Result")
        {
            PlayBgm(menuBgmClip);
        }
        else if (sceneName == "Gameplay")
        {
            PlayBgm(gameplayBgmClip);
        }
    }

    public void PlayBgm(AudioClip clip)
    {
        if (bgmSource == null) return;

        if (clip == null)
        {
            bgmSource.Stop();
            bgmSource.clip = null;
            return;
        }

        // Jika BGM yang sama sudah berputar, jangan diulang dari awal
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.volume = bgmVolume;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlaySfx(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
        }
    }

    public void PlayButtonClick() => PlaySfx(buttonClickClip);
    public void PlayFootstep() => PlaySfx(footstepClip, footstepVolumeScale);
    public void PlayMoveLane() => PlaySfx(moveLaneClip);
    public void PlayJump() => PlaySfx(jumpClip);
    public void PlaySlide() => PlaySfx(slideClip);
    public void PlayStumble() => PlaySfx(stumbleClip);
    public void PlayGuardAppear() => PlaySfx(guardAppearClip);
    public void PlayCrash() => PlaySfx(crashClip);
}