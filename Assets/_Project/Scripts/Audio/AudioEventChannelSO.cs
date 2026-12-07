using System;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioEventChannel", menuName = "Audio/Audio Event Channel")]
public class AudioEventChannelSO : ScriptableObject
{
    public event Action<SoundSO, Vector3> OnAudioRequested;

    public void RaiseEvent(SoundSO sound, Vector3 position = default)
    {
        if (sound == null || sound.Clip == null) return;
        OnAudioRequested?.Invoke(sound, position);
    }
}
