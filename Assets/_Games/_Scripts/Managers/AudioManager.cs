using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : Singleton<AudioManager>
{
    public List<Sound> sounds = new List<Sound>();

    [Header("Audio Sources")]
    [SerializeField] private AudioSource backgroundMusicSource;
    [SerializeField] private AudioSource SFXSource;

    [Header("Volume & Fade Settings")]
    [SerializeField] private VolumeSetting volumeSetting;
    [SerializeField] private float fadeInBGM = 1f;
    [SerializeField] private float fadeOutBGM = 0.5f;

    [Header("Item Tag SFX Mapping")]
    [SerializeField] private string[] collectItemTags = { "Strawberry", "Coin" };
    [SerializeField] private string collectSFXName = "Collect";

    private const string GameLevelBGMName = "Game Level";

    private StateMachine audioStateMachine;
    private float bgmFadeFactor = 1f;

    public float FadeInBGM => fadeInBGM;
    public float FadeOutBGM => fadeOutBGM;
    public float BGMFadeFactor => bgmFadeFactor;
    public bool HasPlayingBGM => backgroundMusicSource != null && backgroundMusicSource.isPlaying && backgroundMusicSource.clip != null;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        audioStateMachine = new StateMachine();
        RegisterVolumeSetting(FindVolumeSetting());
    }

    private VolumeSetting FindVolumeSetting()
    {
        if (IsValidVolumeSetting(volumeSetting) && volumeSetting.HasSliders)
        {
            return volumeSetting;
        }

        foreach (VolumeSetting candidate in GetComponentsInChildren<VolumeSetting>(true))
        {
            if (IsValidVolumeSetting(candidate) && candidate.HasSliders)
            {
                return candidate;
            }
        }

        if (UIManager.Instance != null)
        {
            UISetting uiSetting = UIManager.Instance.GetUI<UISetting>();
            if (uiSetting != null)
            {
                VolumeSetting onSetting = uiSetting.GetComponentInChildren<VolumeSetting>(true);
                if (IsValidVolumeSetting(onSetting) && onSetting.HasSliders)
                {
                    return onSetting;
                }
            }
        }

        return IsValidVolumeSetting(volumeSetting) ? volumeSetting : null;
    }

    private bool IsValidVolumeSetting(VolumeSetting _volumeSetting)
    {
        if (_volumeSetting == null)
        {
            return false;
        }

        AudioManager ownerAudio = _volumeSetting.GetComponentInParent<AudioManager>(true);
        if (ownerAudio != null && ownerAudio != this)
        {
            return false;
        }

        UIManager ownerUI = _volumeSetting.GetComponentInParent<UIManager>(true);
        if (ownerUI != null && UIManager.Instance != null && ownerUI != UIManager.Instance)
        {
            return false;
        }

        return true;
    }

    public void RegisterVolumeSetting(VolumeSetting _volumeSetting)
    {
        if (Instance != this || !IsValidVolumeSetting(_volumeSetting))
        {
            return;
        }

        volumeSetting = _volumeSetting;
        volumeSetting.Initialize(backgroundMusicSource, SFXSource);
    }

    private void Start()
    {
        if (Instance != this)
        {
            return;
        }

        if (volumeSetting == null || !volumeSetting.HasSliders)
        {
            RegisterVolumeSetting(FindVolumeSetting());
        }

        if (audioStateMachine != null && audioStateMachine.CurrentState == null)
        {
            PlaySceneBGM(SceneManager.GetActiveScene().name);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Update()
    {
        if (Instance != this)
        {
            return;
        }

        if (audioStateMachine != null)
        {
            audioStateMachine.UpdateState();
        }

        if (volumeSetting != null)
        {
            volumeSetting.UpdateBGMVolume(bgmFadeFactor);
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene _scene, LoadSceneMode _mode)
    {
        if (Instance != this)
        {
            return;
        }

        PlaySceneBGM(_scene.name);
    }

    private void PlaySceneBGM(string _sceneName)
    {
        SceneLoad loader = SceneLoad.Instance;
        bool isEndScene = loader != null && loader.IsEndScene(_sceneName);
        bool shouldLoop = !isEndScene;
        bool useFade = !isEndScene;
        AudioClip clip = ResolveSceneBGMClip(_sceneName, loader);

        PlayBGMusic(clip, shouldLoop, useFade);
    }

    private AudioClip ResolveSceneBGMClip(string _sceneName, SceneLoad _loader)
    {
        if (_loader != null && _loader.TryGetGameState(_sceneName, out GameState _state))
        {
            string levelBGM = _loader.IsGameplayState(_state) ? GameLevelBGMName : null;
            return FindAudioClip(SoundType.BGM, _sceneName, _state.ToString(), levelBGM);
        }

        return FindAudioClip(SoundType.BGM, _sceneName);
    }

    public Sound FindSound(string _audioName)
    {
        return FindSoundInternal(_audioName, null);
    }

    public Sound FindSound(string _audioName, SoundType _type)
    {
        return FindSoundInternal(_audioName, _type);
    }

    private Sound FindSoundInternal(string _audioName, SoundType? _type)
    {
        if (string.IsNullOrWhiteSpace(_audioName))
        {
            return null;
        }

        string target = _audioName.Trim();
        foreach (Sound sound in sounds)
        {
            if (sound == null || (_type.HasValue && sound.TypeSound != _type.Value))
            {
                continue;
            }

            if (string.Equals(sound.AudioName?.Trim(), target, StringComparison.OrdinalIgnoreCase))
            {
                return sound;
            }
        }

        return null;
    }

    private AudioClip FindAudioClip(SoundType _type, params string[] _names)
    {
        foreach (string name in _names)
        {
            Sound found = FindSound(name, _type);
            if (found != null && found.AudioClip != null)
            {
                return found.AudioClip;
            }
        }

        return null;
    }

    public void PlaySound(string _audioName)
    {
        Sound sound = FindSound(_audioName);
        if (sound == null || sound.AudioClip == null)
        {
            return;
        }

        if (sound.TypeSound == SoundType.BGM)
        {
            PlayBGMusic(sound.AudioClip);
        }
        else
        {
            PlaySoundEffect(sound.AudioClip);
        }
    }

    public void PlayBGMusic(AudioClip _audioClip, bool _loop = true, bool _useFade = true)
    {
        if (audioStateMachine == null)
        {
            audioStateMachine = new StateMachine();
        }

        audioStateMachine.ChangeState(new AudioState(this, _audioClip, _loop, _useFade));
    }

    public void PlaySFX(string _audioName)
    {
        Sound sound = FindSound(_audioName, SoundType.SFX);
        if (sound != null && sound.AudioClip != null)
        {
            PlaySoundEffect(sound.AudioClip);
        }
    }

    public void PlaySFXByItemTag(string _itemTag)
    {
        if (string.IsNullOrWhiteSpace(_itemTag))
        {
            return;
        }

        string soundName = IsCollectItemTag(_itemTag) ? collectSFXName : _itemTag;
        PlaySFX(soundName);
    }

    private bool IsCollectItemTag(string _itemTag)
    {
        if (collectItemTags == null)
        {
            return false;
        }

        string target = _itemTag.Trim();
        foreach (string tag in collectItemTags)
        {
            if (!string.IsNullOrWhiteSpace(tag) &&
                string.Equals(tag.Trim(), target, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public void PlaySoundEffect(AudioClip _audioClip)
    {
        if (_audioClip == null || SFXSource == null)
        {
            return;
        }

        if (volumeSetting != null && volumeSetting.SfxLevel <= 0f)
        {
            return;
        }

        SFXSource.PlayOneShot(_audioClip);

        if (volumeSetting != null)
        {
            volumeSetting.NotifySFXPlayed(_audioClip.length);
        }
    }

    public bool IsPlayingBGMClip(AudioClip _clip)
    {
        return backgroundMusicSource != null && backgroundMusicSource.clip == _clip && backgroundMusicSource.isPlaying;
    }

    public void PlayBGMImmediate(AudioClip _audioClip, bool _loop)
    {
        if (backgroundMusicSource == null)
        {
            return;
        }

        backgroundMusicSource.Stop();
        backgroundMusicSource.clip = _audioClip;
        backgroundMusicSource.loop = _loop;

        if (_audioClip != null)
        {
            backgroundMusicSource.Play();
        }
    }

    public void StopBGM()
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.Stop();
            backgroundMusicSource.clip = null;
        }
    }

    public void SetBGMFadeFactor(float _factor)
    {
        bgmFadeFactor = Mathf.Clamp01(_factor);
        if (volumeSetting != null)
        {
            volumeSetting.ApplyMusicVolume(bgmFadeFactor);
        }
        else if (backgroundMusicSource != null)
        {
            backgroundMusicSource.volume = bgmFadeFactor;
        }
    }

    public void SetMusicVolume(float _value)
    {
        if (volumeSetting != null)
        {
            volumeSetting.SetVolume(SoundType.BGM, _value);
        }
    }

    public void SetSFXVolume(float _value)
    {
        if (volumeSetting != null)
        {
            volumeSetting.SetVolume(SoundType.SFX, _value);
        }
    }
}
