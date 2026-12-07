using UnityEngine;

public class DummyTarget : MonoBehaviour, IDamageable
{
  [SerializeField] private float maxHealth = 50f;
  private float currentHealth;

  private void OnEnable()
  {
    currentHealth = maxHealth;
  }

  public void TakeDamage(float damage)
  {
    currentHealth -= damage;
    if (currentHealth <= 0f)
    {
      Destroy(gameObject);
    }
  }
}
