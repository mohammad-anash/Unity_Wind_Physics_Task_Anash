using UnityEngine;

public class ProjectileWeapon : MonoBehaviour
{
    // --- Shoot Missile Configuration ---------
    [Header("Shoot Missile Configurations")]
    [SerializeField] private Missile _missilePrefab;
    [SerializeField] private Transform _parent;
    [SerializeField] private Transform _firePoint;
    [SerializeField, Range(5, 60)] private int _initialSize = 20;
    [SerializeField, Range(0.1f, 3.0f)] private float _fireRate = 0.2f;

    // --- Audio Configuration -----------------
    [Header("Audio")]
    [SerializeField] private AudioEventChannelSO _sfxChannel;
    [SerializeField] private SoundSO _fireSound;

    // --- Pool & Cooldown Timer ---------------
    private ObjectPool<Missile> _pool;
    private float _nextFireTime;

    // --- Validation Guard --------------------
    private bool HasInvalidSetup => _missilePrefab == null || _firePoint == null;

    // --- Unity Lifecycle ---------------------
    private void Awake()
    {
        if (HasInvalidSetup)
        {
            Debug.LogWarning($"{name}: Missing _missilePrefab or _firePoint.", this);
            enabled = false;
            return;
        }

        _pool = new ObjectPool<Missile>(_missilePrefab, _initialSize, _parent);
    }

    public void AimAt(Vector3 targetPosition)
    {
        if (_firePoint == null) return;
        _firePoint.LookAt(targetPosition);
    }

    public void TryFire()
    {
        if (!enabled || Time.time < _nextFireTime) return;

        _nextFireTime = Time.time + _fireRate;
        Missile missile = _pool.Get(_firePoint.position, _firePoint.rotation);
        missile.Launch(_firePoint.position, _firePoint.rotation, gameObject, _pool.Return);

        // Play firing sound at the barrel position (optional so weapon still works without audio)
        if (_sfxChannel != null && _fireSound != null)
        {
            _sfxChannel.RaiseEvent(_fireSound, _firePoint.position);
        }
    }
}
