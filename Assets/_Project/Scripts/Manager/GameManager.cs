using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health _playerHealth;
    [SerializeField] private List<Health> _objectives = new List<Health>();
    [SerializeField] private EndScreenUI _endScreen;

    private int _remainingObjectives;
    private bool _isGameOver;

    private void Awake()
    {
        if (_playerHealth == null || _endScreen == null)
        {
            Debug.LogWarning("GameManager: Please assign _playerHealth and _endScreen.", this);
            enabled = false;
            return;
        }

        // Remove any null entries in case an inspector slot was left empty
        _objectives.RemoveAll(item => item == null);
        _remainingObjectives = _objectives.Count;
    }

    private void OnEnable()
    {
        if (_playerHealth != null)
            _playerHealth.OnDied += HandlePlayerDied;

        foreach (Health objective in _objectives)
        {
            if (objective != null)
                objective.OnDied += HandleObjectiveDestroyed;
        }
    }

    private void OnDisable()
    {
        if (_playerHealth != null)
            _playerHealth.OnDied -= HandlePlayerDied;

        foreach (Health objective in _objectives)
        {
            if (objective != null)
                objective.OnDied -= HandleObjectiveDestroyed;
        }
    }

    private void HandlePlayerDied(Health player)
    {
        if (_isGameOver) return;
        _isGameOver = true;

        _endScreen.ShowLoss();
    }

    private void HandleObjectiveDestroyed(Health objective)
    {
        if (_isGameOver) return;

        objective.OnDied -= HandleObjectiveDestroyed;
        _remainingObjectives--;

        if (_remainingObjectives <= 0)
        {
            _isGameOver = true;
            _endScreen.ShowWin();
        }
    }
}
