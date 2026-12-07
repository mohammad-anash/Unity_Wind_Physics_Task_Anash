using UnityEngine;
using UnityEngine.AI;

public class EnemyChaseState : IEnemyState
{
  private readonly Enemy _enemy;
  private readonly NavMeshAgent _agent;
  private readonly Transform _player;
  private readonly float _speed;

  public EnemyChaseState(Enemy enemy, NavMeshAgent agent, Transform player, float speed)
  {
    _enemy = enemy;
    _agent = agent;
    _player = player;
    _speed = speed;
  }

  public void Enter()
  {
    _agent.isStopped = false;
    _agent.speed = _speed;
    _enemy.SetChaseAnimation(true);
  }

  public void Tick()
  {
    if (_player == null || !_player.gameObject.activeInHierarchy)
    {
      _enemy.Machine.ChangeState(_enemy.PatrolState);
      return;
    }

    if (_enemy.IsPlayerInAttackRange())
    {
      _enemy.Machine.ChangeState(_enemy.AttackState);
      return;
    }

    if (!_enemy.IsPlayerInDetectionRange())
    {
      _enemy.Machine.ChangeState(_enemy.PatrolState);
      return;
    }

    Vector3 targetGroundPos = new Vector3(_player.position.x, _enemy.transform.position.y, _player.position.z);
    _agent.SetDestination(targetGroundPos);
  }

  public void Exit()
  {
    _enemy.SetChaseAnimation(false);
  }
}
