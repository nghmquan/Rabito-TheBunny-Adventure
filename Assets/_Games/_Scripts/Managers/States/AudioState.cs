using UnityEngine;

public class AudioState : IState
{
    private readonly AudioManager audioManager;
    private readonly AudioClip targetClip;
    private readonly bool loop;
    private readonly bool useFade;

    private TransitionPhase phase;

    public AudioState(AudioManager _audioManager, AudioClip _targetClip, bool _loop = true, bool _useFade = true)
    {
        audioManager = _audioManager;
        targetClip = _targetClip;
        loop = _loop;
        useFade = _useFade;
    }

    public void OnEnterState()
    {
        if (audioManager == null)
        {
            return;
        }

        if (!useFade)
        {
            PlayImmediateWithoutFade();
            return;
        }

        if (targetClip != null && audioManager.IsPlayingBGMClip(targetClip))
        {
            phase = TransitionPhase.FadingIn;
            return;
        }

        if (audioManager.HasPlayingBGM && audioManager.FadeOutBGM > 0f && audioManager.BGMFadeFactor > 0f)
        {
            phase = TransitionPhase.FadingOut;
            return;
        }

        StartTargetClipWithFadeIn();
    }

    public void OnUpdateState()
    {
        if (audioManager == null)
        {
            return;
        }

        switch (phase)
        {
            case TransitionPhase.FadingOut:
                float fadeOutDuration = audioManager.FadeOutBGM;
                float nextOut = fadeOutDuration > 0f
                    ? Mathf.MoveTowards(audioManager.BGMFadeFactor, 0f, Time.unscaledDeltaTime / fadeOutDuration)
                    : 0f;
                audioManager.SetBGMFadeFactor(nextOut);

                if (nextOut <= 0f)
                {
                    StartTargetClipWithFadeIn();
                }
                break;

            case TransitionPhase.FadingIn:
                float fadeInDuration = audioManager.FadeInBGM;
                float nextIn = fadeInDuration > 0f
                    ? Mathf.MoveTowards(audioManager.BGMFadeFactor, 1f, Time.unscaledDeltaTime / fadeInDuration)
                    : 1f;
                audioManager.SetBGMFadeFactor(nextIn);

                if (nextIn >= 1f)
                {
                    phase = TransitionPhase.Playing;
                }
                break;
        }
    }

    public void OnExitState()
    {
        if (audioManager == null)
        {
            return;
        }

        if (audioManager.FadeOutBGM <= 0f)
        {
            audioManager.SetBGMFadeFactor(0f);
            audioManager.StopBGM();
        }

        phase = TransitionPhase.Stopped;
    }

    private void PlayImmediateWithoutFade()
    {
        if (targetClip == null)
        {
            audioManager.SetBGMFadeFactor(0f);
            audioManager.StopBGM();
            phase = TransitionPhase.Stopped;
            return;
        }

        audioManager.SetBGMFadeFactor(1f);
        audioManager.PlayBGMImmediate(targetClip, loop);
        phase = TransitionPhase.Playing;
    }

    private void StartTargetClipWithFadeIn()
    {
        if (targetClip == null)
        {
            audioManager.SetBGMFadeFactor(0f);
            audioManager.StopBGM();
            phase = TransitionPhase.Stopped;
            return;
        }

        float startFade = audioManager.FadeInBGM > 0f ? 0f : 1f;
        audioManager.SetBGMFadeFactor(startFade);
        audioManager.PlayBGMImmediate(targetClip, loop);
        phase = startFade >= 1f ? TransitionPhase.Playing : TransitionPhase.FadingIn;
    }
}
