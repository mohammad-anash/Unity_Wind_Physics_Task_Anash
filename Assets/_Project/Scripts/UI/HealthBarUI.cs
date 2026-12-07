using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
  [Header("Health Bar UI")]
  [SerializeField] private Slider _slider;
  [SerializeField] private Health _health; // <-- Point to your Health script
  [SerializeField, Range(1f, 20f)] private float _transitionSpeed = 10f;

  private float _targetValue = 1f;

  private bool HasInvalidSetup => _slider == null || _health == null;

  private void Awake()
  {
    if (HasInvalidSetup)
    {
      Debug.LogWarning("HealthBarUI: Please Assign Required References", this);
      enabled = false;
      return;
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

  private void Update()
  {
    _slider.value = Mathf.Lerp(_slider.value, _targetValue, Time.deltaTime * _transitionSpeed);

    // Inside Update(), right after updating _slider.value:
    if (_slider.fillRect != null)
    {
      _slider.fillRect.gameObject.SetActive(_slider.value > 0.001f);
    }

  }

  private void HandleHealthChanged(float currentHealth, float maxHealth)
  {
    if (maxHealth <= 0f) return;
    _targetValue = Mathf.Clamp01(currentHealth / maxHealth);

    if (currentHealth <= 0f)
    {
      _slider.value = 0f;
    }
  }
}
