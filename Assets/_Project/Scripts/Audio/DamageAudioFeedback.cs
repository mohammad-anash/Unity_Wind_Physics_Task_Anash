using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageAudioFeedback : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioEventChannelSO _sfxChannel;
    [SerializeField] private SoundSO _hurtSound;
    [SerializeField] private SoundSO _deathSound;

    private Health _health;


    private void Awake()
    {
        _health = GetComponent<Health>();

        if (_sfxChannel == null || _hurtSound == null)
        {
            Debug.LogWarning($"{name}: Missing _sfxChannel or _hurtSound on DamageAudioFeedback.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.OnHealthChanged += HandleHealthChanged;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(float currentHealth, float maxHealth)
    {
        // Play death sound on final hit if assigned; otherwise fall back to hurt sound
        if (currentHealth <= 0f && _deathSound != null)
        {
            _sfxChannel.RaiseEvent(_deathSound, transform.position);
        }
        else
        {
            _sfxChannel.RaiseEvent(_hurtSound, transform.position);
        }
    }
}
