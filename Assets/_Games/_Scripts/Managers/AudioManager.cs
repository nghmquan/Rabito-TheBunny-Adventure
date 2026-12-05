using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : Singleton<AudioManager>
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource backgroundMusicSource;
    [SerializeField] private AudioSource SFXSource;

    [Header("Audio Background Music Clips")]
    public AudioClip startGame;
    public AudioClip levelList;
    public AudioClip playGame;
    public AudioClip endGame;

    [Header("Audio SFX Clips")]
    public AudioClip playerJump;
    public AudioClip playerDeath;
    public AudioClip finishPoint;
    public AudioClip collectItem;
    public AudioClip checkPoint;

    [Header("Giảm BGM khi phát SFX")]
    [SerializeField, Range(0f, 1f)] private float duckRatio = 0.3f;
    [SerializeField] private float fadeSpeed = 3f;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private float normalVolume;
    private float sfxEndTime;
    private float normalSfxVolume;
    private float musicLevel = 1f;
    private float duckLevel = 1f;

    protected override void Awake()
    {
        base.Awake();
        if(Instance != this)
        {
            return;
        }

        normalVolume = backgroundMusicSource.volume;
        backgroundMusicSource.loop = true;

        normalSfxVolume = SFXSource.volume;
        SetupSlider(musicSlider, SetMusicVolume);
        SetupSlider(sfxSlider, SetSFXVolume);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Update()
    {
        if(Instance != this)
        {
            return;
        }

        float target = Time.unscaledTime < sfxEndTime ? duckRatio : 1f;
        duckLevel = Mathf.MoveTowards(duckLevel, target, fadeSpeed * Time.unscaledDeltaTime);
        ApplyMusicVolume();

    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene _scene, LoadSceneMode _mode)
    {
        if(Instance != this)
        {
            return;
        }

        SceneLoad loader = SceneLoad.Instance;

        if (loader.IsMainMenu(_scene.name))
        {
            PlayBGMusic(startGame);
        }else if (loader.IsLevelList(_scene.name))
        {
            PlayBGMusic(levelList);
        }
        else if (loader.IsEndScene(_scene.name))
        {
            backgroundMusicSource.loop = false;
            PlayBGMusic(endGame);
        }
        else
        {
            PlayBGMusic(playGame);
        }
    }

    public void PlayBGMusic(AudioClip _audioClip)
    {
        if(backgroundMusicSource.clip == _audioClip && backgroundMusicSource.isPlaying)
        {
            return;
        }

        backgroundMusicSource.Stop();
        backgroundMusicSource.clip = _audioClip;

        if(_audioClip != null)
        {
            backgroundMusicSource.Play();
        }
    }

    public void PlaySoundEffect(AudioClip _audioClip)
    {
        if(_audioClip == null)
        {
            return;
        }

        SFXSource.PlayOneShot(_audioClip);

        sfxEndTime = Mathf.Max(sfxEndTime, Time.unscaledTime + _audioClip.length);
    }

    private void SetupSlider(Slider _slider, UnityEngine.Events.UnityAction<float> _action)
    {
        if(_slider == null)
        {
            return;
        }

        _slider.minValue = 0f;
        _slider.maxValue = 1f;
        _slider.SetValueWithoutNotify(1f);
        _slider.onValueChanged.AddListener(_action);
    }

    public void SetMusicVolume(float _value)
    {
        musicLevel = _value;
        ApplyMusicVolume();
    }

    public void SetSFXVolume(float _value)
    {
        SFXSource.volume = normalSfxVolume * _value;
    }
    private void ApplyMusicVolume()
    {
        backgroundMusicSource.volume = normalVolume * musicLevel * duckLevel;
    }
}
