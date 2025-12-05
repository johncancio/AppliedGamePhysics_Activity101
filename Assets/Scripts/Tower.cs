using UnityEngine;
using System.Collections;

public class Tower : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 10f;
    [SerializeField] private float checkInterval = 2.5f;
    [SerializeField] private LayerMask enemyLayer;
    
    [Header("Visual Settings")]
    [SerializeField] private Transform gunBarrel;
    [SerializeField] private float rotationSpeed = 5f;
    
    [Header("Shooting Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 1f;
    
    private Transform currentTarget;
    private Collider[] detectedEnemies = new Collider[20];
    private float nextFireTime = 0f;
    
    void Start()
    {
        StartCoroutine(DetectionRoutine());
    }
    
    void Update()
    {
        if (currentTarget != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, currentTarget.position);
            
            if (distanceToTarget > detectionRadius)
            {
                currentTarget = null;
                FindNearestTarget();
            }
            else
            {
                RotateTowardsTarget();
                
                if (Time.time >= nextFireTime)
                {
                    Shoot();
                    nextFireTime = Time.time + 1f / fireRate;
                }
            }
        }
    }
    
    IEnumerator DetectionRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(checkInterval);
            
            if (currentTarget == null)
            {
                FindNearestTarget();
            }
            else
            {
                // Check if current target is still alive
                EnemyHealth enemyHealth = currentTarget.GetComponent<EnemyHealth>();
                if (enemyHealth == null || !enemyHealth.IsAlive())
                {
                    currentTarget = null;
                    FindNearestTarget();
                }
            }
        }
    }
    
    void FindNearestTarget()
    {
        int numFound = Physics.OverlapSphereNonAlloc(
            transform.position, 
            detectionRadius, 
            detectedEnemies, 
            enemyLayer
        );
        
        if (numFound == 0)
        {
            currentTarget = null;
            return;
        }
        
        Transform nearest = null;
        float shortestDistance = Mathf.Infinity;
        
        for (int i = 0; i < numFound; i++)
        {
            EnemyHealth enemyHealth = detectedEnemies[i].GetComponent<EnemyHealth>();
            
            if (enemyHealth != null && !enemyHealth.IsAlive())
                continue;
            
            float distance = Vector3.Distance(transform.position, detectedEnemies[i].transform.position);
            
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearest = detectedEnemies[i].transform;
            }
        }
        
        currentTarget = nearest;
        
        if (currentTarget != null)
        {
            Debug.Log($"Tower locked onto: {currentTarget.name}");
        }
    }
    
    void RotateTowardsTarget()
    {
        if (currentTarget == null) return;
        
        Vector3 direction = currentTarget.position - transform.position;
        direction.y = 0; 
        
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, 
                targetRotation, 
                rotationSpeed * Time.deltaTime
            );
        }
    }
    
    void Shoot()
    {
        if (projectilePrefab == null || currentTarget == null)
            return;
        
        
        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position + Vector3.up;
        
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        
        if (projectileScript != null)
        {
            projectileScript.SetTarget(currentTarget);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        if (currentTarget != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, currentTarget.position);
        }
    }
}