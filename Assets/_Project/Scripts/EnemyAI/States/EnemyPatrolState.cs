using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolState : IEnemyState
{
  private readonly Enemy _enemy;
  private readonly NavMeshAgent _agent;
  private readonly Transform[] _waypoints;
  private readonly float _speed;

  private int _currentWaypointIndex;

  public EnemyPatrolState(Enemy enemy, NavMeshAgent agent, Transform[] waypoints, float speed)
  {
    _enemy = enemy;
    _agent = agent;
    _waypoints = waypoints;
    _speed = speed;
  }

  public void Enter()
  {
    _agent.isStopped = false;
    _agent.speed = _speed;
    MoveToCurrentWaypoint();
  }

  public void Tick()
  {
    if (_enemy.IsPlayerInDetectionRange())
    {
      _enemy.Machine.ChangeState(_enemy.ChaseState);
      return;
    }

    if (!_agent.pathPending && _agent.remainingDistance <= 0.5f)
    {
      _currentWaypointIndex = (_currentWaypointIndex + 1) % _waypoints.Length;
      MoveToCurrentWaypoint();
    }
  }

  public void Exit() { }

  private void MoveToCurrentWaypoint()
  {
    if (_waypoints == null || _waypoints.Length == 0) return;

    Transform targetPoint = _waypoints[_currentWaypointIndex];
    if (targetPoint != null)
    {
      _agent.SetDestination(targetPoint.position);
    }
  }
}
