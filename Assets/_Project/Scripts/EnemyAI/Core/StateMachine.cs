public class StateMachine
{
  public IEnemyState CurrentState { get; private set; }

  public void ChangeState(IEnemyState newState)
  {
    if (newState == null || CurrentState == newState) return;

    CurrentState?.Exit();
    CurrentState = newState;
    CurrentState?.Enter();
  }

  public void Tick()
  {
    CurrentState?.Tick();
  }
}
