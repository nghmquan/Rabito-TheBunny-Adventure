using UnityEngine;

[System.Serializable]
public class Sound
{
    [SerializeField] private string audioName;
    [SerializeField] private SoundType typeSound;
    [SerializeField] private AudioClip audioClip;

    public string AudioName
    {
        get { return audioName; }
        set { audioName = value; }
    }

    public SoundType TypeSound
    {
        get { return typeSound; }
        set {  typeSound = value; }
    }

    public AudioClip AudioClip
    {
        get { return audioClip; }
        set { audioClip = value; }
    }
}
