using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField, Range(5f, 60f)] private float _moveAcceleration = 25f;
    [SerializeField, Range(5f, 50f)] private float _verticalAcceleration = 20f;
    [SerializeField, Range(30f, 200f)] private float _turnSpeed = 100f;
    [SerializeField, Range(5f, 40f)] private float _maxHorizontalSpeed = 15f;
    [SerializeField, Range(0.5f, 5f)] private float _minAltitude = 0.8f;

    [Header("Visual Tilt & Rotors")]
    [SerializeField] private Transform _visualModel;
    [SerializeField, Range(5f, 35f)] private float _maxTiltAngle = 15f;
    [SerializeField, Range(1f, 20f)] private float _tiltSmoothSpeed = 8f;
    [SerializeField] private Transform[] _rotors;
    [SerializeField, Range(300f, 2500f)] private float _rotorSpinSpeed = 1200f;

    [Header("Audio, Particles & Weapon")]
    [SerializeField] private AudioSource _thrusterAudio;
    [SerializeField] private ParticleSystem _thrusterParticles;
    [SerializeField] private ProjectileWeapon _weapon;

    private Rigidbody _rb;
    private Vector2 _moveInput;
    private float _verticalInput;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        float forward = 0f;
        if (Keyboard.current.wKey.isPressed) forward += 1f;
        if (Keyboard.current.sKey.isPressed) forward -= 1f;

        float turn = 0f;
        if (Keyboard.current.dKey.isPressed) turn += 1f;
        if (Keyboard.current.aKey.isPressed) turn -= 1f;

        _moveInput = new Vector2(turn, forward);

        // E ascends, Q descends
        _verticalInput = 0f;
        if (Keyboard.current.eKey.isPressed) _verticalInput += 1f;
        if (Keyboard.current.qKey.isPressed) _verticalInput -= 1f;

        // Play thruster audio only while holding Q or E; stop immediately on release
        bool isAdjustingAltitude = Mathf.Abs(_verticalInput) > 0.01f;
        if (_thrusterAudio != null)
        {
            if (isAdjustingAltitude && !_thrusterAudio.isPlaying)
                _thrusterAudio.Play();
            else if (!isAdjustingAltitude && _thrusterAudio.isPlaying)
                _thrusterAudio.Stop();
        }

        if (_weapon != null && Keyboard.current.spaceKey.isPressed)
        {
            _weapon.TryFire();
        }

        AnimateRotorsAndTilt();
        UpdateThrusterParticles();
    }

    private void FixedUpdate()
    {
        // Rotate horizontally with A/D
        float turnAmount = _moveInput.x * _turnSpeed * Time.fixedDeltaTime;
        _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, turnAmount, 0f));

        // Forward/backward thrust with W/S
        Vector3 forwardForce = transform.forward * (_moveInput.y * _moveAcceleration);
        _rb.AddForce(forwardForce, ForceMode.Acceleration);

        // Vertical thrust with E/Q
        Vector3 upForce = Vector3.up * (_verticalInput * _verticalAcceleration);
        _rb.AddForce(upForce, ForceMode.Acceleration);

        // Clamp horizontal velocity so flight stays controllable
        Vector3 horizontalVel = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
        if (horizontalVel.magnitude > _maxHorizontalSpeed)
        {
            Vector3 clamped = horizontalVel.normalized * _maxHorizontalSpeed;
            _rb.linearVelocity = new Vector3(clamped.x, _rb.linearVelocity.y, clamped.z);
        }

        // Keep drone cleanly above the ground plane
        if (_rb.position.y <= _minAltitude)
        {
            Vector3 pos = _rb.position;
            pos.y = _minAltitude;
            _rb.position = pos;

            if (_rb.linearVelocity.y < 0f)
            {
                _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
            }
        }
    }

    private void AnimateRotorsAndTilt()
    {
        if (_rotors != null)
        {
            foreach (Transform rotor in _rotors)
            {
                if (rotor != null)
                    rotor.Rotate(Vector3.up, _rotorSpinSpeed * Time.deltaTime);
            }
        }

        if (_visualModel != null)
        {
            float targetPitch = _moveInput.y * _maxTiltAngle;
            float targetRoll = -_moveInput.x * _maxTiltAngle;
            Quaternion targetRot = Quaternion.Euler(targetPitch, 0f, targetRoll);
            _visualModel.localRotation = Quaternion.Slerp(_visualModel.localRotation, targetRot, _tiltSmoothSpeed * Time.deltaTime);
        }
    }

    private void UpdateThrusterParticles()
    {
        if (_thrusterParticles == null) return;

        bool isThrusting = _moveInput.sqrMagnitude > 0.01f || Mathf.Abs(_verticalInput) > 0.01f;

        if (isThrusting && !_thrusterParticles.isPlaying) _thrusterParticles.Play();
        else if (!isThrusting && _thrusterParticles.isPlaying) _thrusterParticles.Stop();
    }
}
