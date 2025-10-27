using UnityEngine;

public class HealthTest : MonoBehaviour
{
    public Health enemyHealth;
    void Start()
    {
        enemyHealth.ApplyMaxHpDelta(20, Health.MaxHpSource.Temporary);
        enemyHealth.Heal(10);
        enemyHealth.TakeDamage(12);
    }
    void Update()
    {
        Debug.Log(enemyHealth.CurrentHp);
    }
}
