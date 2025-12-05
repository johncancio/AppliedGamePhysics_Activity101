using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    
    private float currentHealth;
    private bool isAlive = true;
    
    void Start()
    {
        currentHealth = maxHealth;
    }
    
    public void TakeDamage(float damage)
    {
        if (!isAlive) return;
        
        currentHealth -= damage;
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        isAlive = false;
        Debug.Log($"{gameObject.name} has died!");
        
        Destroy(gameObject, 0.5f);
    }
    
    public bool IsAlive()
    {
        return isAlive;
    }
    
    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }
}