using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class Enemy : MonoBehaviour
{
  // --- Enemy Configuration -----------------
  [Header("Enemy Configuration")]
  [SerializeField] private Transform _player;
  [SerializeField] private Transform[] _wayPoints;
  [SerializeField] private ProjectileWeapon _weapon;

  [Header("Animation")]
  [SerializeField] private Animator _animator;

  [Header("Detection & Combat")]
  [SerializeField, Range(15f, 100f)] private float _detectionRange = 30f;
  [SerializeField, Range(5f, 20f)] private float _attackRange = 15f;
  [SerializeField, Range(2f, 10f)] private float _aggroDuration = 5f;

  // --- State Speeds ------------------------
  [Header("Enemy State Speeds")]
  [SerializeField, Range(15f, 30f)] private float _chaseSpeed = 15f;
  [SerializeField, Range(5f, 10f)] private float _patrolSpeed = 5f;

  // --- Line of Sight -----------------------
  [Header("Line of Sight")]
  [SerializeField] private LayerMask _obstacleMask;
  [SerializeField, Min(0f)] private float _eyeHeight = 1.5f;

  // --- Animation Parameter Hashes ----------
  private static readonly int IsChasingHash = Animator.StringToHash("IsChasing");
  private static readonly int IsAttackingHash = Animator.StringToHash("IsAttacking");

  private NavMeshAgent _agent;
  private Health _health;
  private float _aggroEndTime;

  // Public read-only access so states can transition themselves cleanly
  public StateMachine Machine { get; private set; }
  public EnemyPatrolState PatrolState { get; private set; }
  public EnemyChaseState ChaseState { get; private set; }
  public EnemyAttackState AttackState { get; private set; }

  private bool HasInvalidSetup =>
      _player == null || _wayPoints == null || _wayPoints.Length == 0 || _weapon == null;

  private void Awake()
  {
    // Always grab components first before any validation check
    _agent = GetComponent<NavMeshAgent>();
    _health = GetComponent<Health>();

    if (HasInvalidSetup)
    {
      Debug.LogWarning($"{name}: Please assign all required Enemy references.", this);
      enabled = false;
      return;
    }
  }

  private void Start()
  {
    Machine = new StateMachine();

    PatrolState = new EnemyPatrolState(this, _agent, _wayPoints, _patrolSpeed);
    ChaseState = new EnemyChaseState(this, _agent, _player, _chaseSpeed);
    AttackState = new EnemyAttackState(this, _agent, _player, _weapon);

    Machine.ChangeState(PatrolState);
  }

  private void OnEnable()
  {
    if (_health != null)
      _health.OnHealthChanged += HandleDamage;
  }

  private void OnDisable()
  {
    if (_health != null)
      _health.OnHealthChanged -= HandleDamage;
  }

  private void Update()
  {
    Machine.Tick();
  }

  // --- Aggro Alert When Sniped From Afar ---
  private void HandleDamage(float currentHealth, float maxHealth)
  {
    if (_player == null || Machine == null || currentHealth <= 0f) return;

    _aggroEndTime = Time.time + _aggroDuration;

    if (Machine.CurrentState == PatrolState)
    {
      Machine.ChangeState(ChaseState);
    }
  }

  // --- Line of Sight & Range Checks --------
  public bool HasLineOfSight()
  {
    if (_player == null) return false;

    Vector3 eyePosition = transform.position + Vector3.up * _eyeHeight;
    return !Physics.Linecast(eyePosition, _player.position, _obstacleMask);
  }

  public bool IsPlayerInDetectionRange()
  {
    if (_player == null) return false;

    // If alerted by taking damage, ignore obstacle line-of-sight so he runs toward the attacker
    if (Time.time < _aggroEndTime) return true;

    bool withinRange = Vector3.Distance(transform.position, _player.position) <= _detectionRange;
    return withinRange && HasLineOfSight();
  }

  public bool IsPlayerInAttackRange()
  {
    if (_player == null) return false;

    return Vector3.Distance(transform.position, _player.position) <= _attackRange && HasLineOfSight();
  }

  // --- Animation Helpers -------------------
  public void SetChaseAnimation(bool isChasing)
  {
    if (_animator != null)
      _animator.SetBool(IsChasingHash, isChasing);
  }

  public void SetAttackAnimation(bool isAttacking)
  {
    if (_animator != null)
      _animator.SetBool(IsAttackingHash, isAttacking);
  }
}
