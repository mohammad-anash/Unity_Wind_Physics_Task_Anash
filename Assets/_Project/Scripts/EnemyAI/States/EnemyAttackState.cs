using UnityEngine;
using UnityEngine.AI;

public class EnemyAttackState : IEnemyState
{
  private const float RotationSpeed = 10f;
  private const float MaxFireAngle = 15f;

  private readonly Enemy _enemy;
  private readonly NavMeshAgent _agent;
  private readonly Transform _player;
  private readonly ProjectileWeapon _weapon;

  public EnemyAttackState(Enemy enemy, NavMeshAgent agent, Transform player, ProjectileWeapon weapon)
  {
    _enemy = enemy;
    _agent = agent;
    _player = player;
    _weapon = weapon;
  }

  public void Enter()
  {
    _agent.isStopped = true;
    _agent.ResetPath();
    _agent.velocity = Vector3.zero;
    _enemy.SetAttackAnimation(true);
  }

  public void Tick()
  {
    if (_player == null || !_player.gameObject.activeInHierarchy)
    {
      _enemy.Machine.ChangeState(_enemy.PatrolState);
      return;
    }

    if (!_enemy.IsPlayerInAttackRange())
    {
      _enemy.Machine.ChangeState(_enemy.ChaseState);
      return;
    }

    // Rotate horizontally toward the drone without tilting the soldier's body
    Vector3 flatDirection = _player.position - _enemy.transform.position;
    flatDirection.y = 0f;

    if (flatDirection.sqrMagnitude > 0.001f)
    {
      Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
      _enemy.transform.rotation = Quaternion.Slerp(_enemy.transform.rotation, targetRotation, RotationSpeed * Time.deltaTime);

      // Aim the rifle barrel in 3D and fire once facing the drone
      if (Vector3.Angle(_enemy.transform.forward, flatDirection) < MaxFireAngle)
      {
        _weapon.AimAt(_player.position);
        _weapon.TryFire();
      }
    }
    else
    {
      // Drone is directly overhead; aim straight up and fire
      _weapon.AimAt(_player.position);
      _weapon.TryFire();
    }
  }

  public void Exit()
  {
    _agent.isStopped = false;
    _enemy.SetAttackAnimation(false);
  }
}
