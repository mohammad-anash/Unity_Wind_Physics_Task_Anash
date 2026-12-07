using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target & Offset")]
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _offset = new Vector3(0f, 3.5f, -8f);

    [Header("Smoothing")]
    [SerializeField, Range(1f, 25f)] private float _positionSmoothSpeed = 8f;
    [SerializeField, Range(1f, 25f)] private float _rotationSmoothSpeed = 10f;

    private void Awake()
    {
        if (_target == null)
        {
            Debug.LogWarning("CameraFollow: Target is not assigned.", this);
            enabled = false;
        }
    }

    // Follow in LateUpdate so the drone's physics movement finishes first
    private void LateUpdate()
    {
        if (_target == null) return;

        Vector3 desiredPosition = _target.TransformPoint(_offset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, _positionSmoothSpeed * Time.deltaTime);

        Vector3 lookDirection = _target.position - transform.position;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, _rotationSmoothSpeed * Time.deltaTime);
        }
    }
}
