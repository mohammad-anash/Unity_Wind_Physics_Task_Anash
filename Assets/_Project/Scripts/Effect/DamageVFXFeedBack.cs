using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageVFXFeedback : MonoBehaviour
{
  [Header("VFX Configuration")]
  [SerializeField] private PooledParticle _hitVfxPrefab;
  [SerializeField, Range(1, 15)] private int _poolSize = 5;
  [SerializeField] private Transform _vfxParent;

  private Health _health;
  private ObjectPool<PooledParticle> _vfxPool;

  private void Awake()
  {
    _health = GetComponent<Health>();

    if (_hitVfxPrefab == null)
    {
      Debug.LogWarning($"{name}: Missing _hitVfxPrefab on DamageVFXFeedback.", this);
      enabled = false;
      return;
    }

    _vfxPool = new ObjectPool<PooledParticle>(_hitVfxPrefab, _poolSize, _vfxParent);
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
    if (_vfxPool == null) return;

    PooledParticle vfx = _vfxPool.Get(transform.position, Quaternion.identity);
    vfx.Initialize(_vfxPool.Return);
  }
}
