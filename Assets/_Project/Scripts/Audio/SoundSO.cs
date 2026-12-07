using UnityEngine;

[CreateAssetMenu(fileName = "NewSound", menuName = "Audio/Sound Effect")]
public class SoundSO : ScriptableObject
{
    [Header("Audio Clip")]
    [SerializeField] private AudioClip _clip;

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float _volume = 0.8f;
    [SerializeField, Range(0.5f, 1.5f)] private float _pitch = 1f;
    [SerializeField, Range(0f, 0.2f)] private float _pitchVariation = 0.05f;

    [Header("Spatial Mode (0 = 2D UI, 1 = 3D World)")]
    [SerializeField, Range(0f, 1f)] private float _spatialBlend = 1f;
    [SerializeField] private float _minDistance = 5f;
    [SerializeField] private float _maxDistance = 60f;

    // --- Public Read-Only Properties ----------------
    public AudioClip Clip => _clip;
    public float Volume => _volume;
    public float Pitch => _pitch;
    public float PitchVariation => _pitchVariation;
    public float SpatialBlend => _spatialBlend;
    public float MinDistance => _minDistance;
    public float MaxDistance => _maxDistance;
}
