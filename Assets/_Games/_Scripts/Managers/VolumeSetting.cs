using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class SoundSlider
{
    public SoundType soundType;
    public Slider slider;
}

public class VolumeSetting : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private List<SoundSlider> sliders = new List<SoundSlider>();

    [Header("Giảm BGM khi phát SFX")]
    [SerializeField, Range(0f, 1f)] private float duckRatio = 0.3f;
    [SerializeField] private float fadeSpeed = 3f;

    private AudioSource backgroundMusicSource;
    private AudioSource sfxSource;

    private float normalVolume = 1f;
    private float normalSfxVolume = 1f;
    private float musicLevel = 1f;
    private float sfxLevel = 1f;
    private float duckLevel = 1f;
    private float lastFadeMultiplier = 1f;
    private float sfxEndTime;
    private bool isInitialized;

    public bool HasSliders => sliders != null && sliders.Count > 0;
    public float SfxLevel => sfxLevel;

    private void Awake()
    {
        if (isInitialized || !HasSliders || AudioManager.Instance == null)
        {
            return;
        }

        AudioManager ownerAudio = GetComponentInParent<AudioManager>(true);
        if (ownerAudio != null && ownerAudio != AudioManager.Instance)
        {
            return;
        }

        UIManager ownerUI = GetComponentInParent<UIManager>(true);
        if (ownerUI != null && UIManager.Instance != null && ownerUI != UIManager.Instance)
        {
            return;
        }

        AudioManager.Instance.RegisterVolumeSetting(this);
    }

    public void Initialize(AudioSource _backgroundMusicSource, AudioSource _sfxSource)
    {
        backgroundMusicSource = _backgroundMusicSource;
        sfxSource = _sfxSource;

        if (!isInitialized)
        {
            if (backgroundMusicSource != null)
            {
                normalVolume = backgroundMusicSource.volume;
            }

            if (sfxSource != null)
            {
                normalSfxVolume = sfxSource.volume;
            }

            isInitialized = true;
        }

        foreach (SoundSlider entry in sliders)
        {
            if (entry == null || entry.slider == null)
            {
                continue;
            }

            SoundType type = entry.soundType;
            float currentLevel = type == SoundType.BGM ? musicLevel : sfxLevel;
            entry.slider.minValue = 0f;
            entry.slider.maxValue = 1f;
            entry.slider.SetValueWithoutNotify(currentLevel);
            entry.slider.onValueChanged.RemoveAllListeners();
            entry.slider.onValueChanged.AddListener(_value => SetVolume(type, _value));
        }

        SetVolume(SoundType.BGM, musicLevel);
        SetVolume(SoundType.SFX, sfxLevel);
    }

    public void SetVolume(SoundType _type, float _value)
    {
        float clamped = Mathf.Clamp01(_value);

        if (_type == SoundType.BGM)
        {
            musicLevel = clamped;
            ApplyMusicVolume(lastFadeMultiplier);
        }
        else if (_type == SoundType.SFX)
        {
            sfxLevel = clamped;
            if (sfxSource != null)
            {
                sfxSource.volume = normalSfxVolume * sfxLevel;
            }
        }
    }

    public void UpdateBGMVolume(float _fadeMultiplier)
    {
        if (backgroundMusicSource == null)
        {
            return;
        }

        lastFadeMultiplier = Mathf.Clamp01(_fadeMultiplier);
        float target = Time.unscaledTime < sfxEndTime ? duckRatio : 1f;
        duckLevel = Mathf.MoveTowards(duckLevel, target, fadeSpeed * Time.unscaledDeltaTime);
        ApplyMusicVolume(lastFadeMultiplier);
    }

    public void NotifySFXPlayed(float _clipLength)
    {
        sfxEndTime = Mathf.Max(sfxEndTime, Time.unscaledTime + _clipLength);
    }

    public void ApplyMusicVolume(float _fadeMultiplier)
    {
        lastFadeMultiplier = Mathf.Clamp01(_fadeMultiplier);
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.volume = normalVolume * musicLevel * duckLevel * lastFadeMultiplier;
        }
    }
}
