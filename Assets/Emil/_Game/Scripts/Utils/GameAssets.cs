using UnityEngine;

public class GameAssets : MonoSingleton<GameAssets>
{
    public ObjectPool bloodPool;


    public SoundAudioClip[] soundAudioClipArray;

    [System.Serializable]
    public class SoundAudioClip
    {
        public SoundManager.Sound sound;
    
        public AudioClip audioClip;
    }

}
