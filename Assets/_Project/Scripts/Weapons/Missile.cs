using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Missile : MonoBehaviour
{
    // --- Missile Configuration ---------------

    [Header("Missile Configuration")]
    [SerializeField, Range(30f, 100f)] private float _speed = 60f;
    [SerializeField, Range(5f, 100f)] private float _damage = 10f;
    [SerializeField, Range(1f, 4f)] private float _maxLifetime = 4f;


    // --- Private Fields ---------------
    private Rigidbody rb;
    private Action<Missile> returnToPoolCallback;
    private float lifeTimer;
    private bool hasImpacted;
    private GameObject _owner;


    // --- Unity Life Cycles -----------------
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void Launch(Vector3 position, Quaternion rotation, GameObject owner, Action<Missile> onReturnToPool)
    {

        // Reset state BEFORE activating so no stale timer or collision runs'
        lifeTimer = 0f;
        hasImpacted = false;
        returnToPoolCallback = onReturnToPool;

        _owner = owner;

        transform.SetPositionAndRotation(position, rotation);
        rb.position = position;
        rb.rotation = rotation;

        gameObject.SetActive(true);

        rb.linearVelocity = transform.forward * _speed;
        rb.angularVelocity = Vector3.zero;
    }

    private void Update()
    {
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= _maxLifetime)
        {
            ReturnToPool();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasImpacted) return;

        // Ignore self-collision with whoever fired the missile
        if (_owner != null && other.transform.IsChildOf(_owner.transform))
        {
            return;
        }

        hasImpacted = true;

        // Damage anything implementing IDamageable (DummyTarget, Enemy, or Player Drone)
        if (other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(_damage);
        }

        ReturnToPool();
    }


    private void ReturnToPool()
    {
        if (!gameObject.activeSelf) return; // Prevents ever returning twice!

        rb.linearVelocity = Vector3.zero;
        gameObject.SetActive(false);
        returnToPoolCallback?.Invoke(this);
    }
}
