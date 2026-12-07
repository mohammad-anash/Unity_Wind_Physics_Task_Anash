using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{

    // --- Audio Manager Pool & it's Configurations -----------------------

    [Header("Event Channel")]
    [SerializeField] private AudioEventChannelSO _audioChannel;

    [Header("Pool Settings")]
    [SerializeField] private AudioSource _audioSourcePrefab;
    [SerializeField, Range(5, 30)] private int _initialPoolSize = 15;

    private ObjectPool<AudioSource> _audioPool;


    // --- unity life Cycle --------------------

    private void Awake()
    {
        if (_audioChannel == null || _audioSourcePrefab == null)
        {
            Debug.LogWarning("AudioManager: Missing _audioChannel or _audioSourcePrefab.", this);
            enabled = false;
            return;
        }

        _audioPool = new ObjectPool<AudioSource>(_audioSourcePrefab, _initialPoolSize, transform);
    }


    // --- Subscribe The Event Here --------------------
    private void OnEnable()
    {
        if (_audioChannel != null)
            _audioChannel.OnAudioRequested += PlaySound;
    }


    // --- UnSubscribe The Event Here --------------------
    private void OnDisable()
    {
        if (_audioChannel != null)
            _audioChannel.OnAudioRequested -= PlaySound;
    }


    // -- Get The Audio Source Setting it's Clip, Pitch and More Setting And Then Play It ----------------
    private void PlaySound(SoundSO sound, Vector3 position)
    {
        AudioSource source = _audioPool.Get(position, Quaternion.identity);

        source.clip = sound.Clip;
        source.volume = sound.Volume;
        source.pitch = sound.Pitch + Random.Range(-sound.PitchVariation, sound.PitchVariation);
        source.spatialBlend = sound.SpatialBlend;
        source.minDistance = sound.MinDistance;
        source.maxDistance = sound.MaxDistance;
        source.rolloffMode = AudioRolloffMode.Linear;

        source.Play();

        // Calculate real-world duration accounting for pitch speed
        float duration = sound.Clip.length / Mathf.Max(0.1f, Mathf.Abs(source.pitch));
        StartCoroutine(ReturnAfterPlay(source, duration));
    }


    // --- Return Back To Pool After The Delay -------------------------
    private IEnumerator ReturnAfterPlay(AudioSource source, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        source.Stop();
        source.clip = null;
        _audioPool.Return(source);
    }

}
