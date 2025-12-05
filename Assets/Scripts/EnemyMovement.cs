using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float roamDistance = 8f;
    
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingRight = true;
    
    void Start()
    {
        startPosition = transform.position;
        SetNewTargetPosition();
    }
    
    void Update()
    {
        MoveEnemy();
    }
    
    void MoveEnemy()
    {
        transform.position = Vector3.MoveTowards(
            transform.position, 
            targetPosition, 
            moveSpeed * Time.deltaTime
        );
        
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            movingRight = !movingRight;
            SetNewTargetPosition();
        }
        
        if (movingRight)
            transform.rotation = Quaternion.Euler(0, 90, 0);
        else
            transform.rotation = Quaternion.Euler(0, -90, 0);
    }
    
    void SetNewTargetPosition()
    {
        if (movingRight)
        {
            targetPosition = startPosition + Vector3.right * roamDistance;
        }
        else
        {
            targetPosition = startPosition + Vector3.left * roamDistance;
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Vector3 start = Application.isPlaying ? startPosition : transform.position;
        
        Gizmos.color = Color.green;
        Gizmos.DrawLine(start + Vector3.left * roamDistance, start + Vector3.right * roamDistance);
        Gizmos.DrawWireSphere(start + Vector3.left * roamDistance, 0.3f);
        Gizmos.DrawWireSphere(start + Vector3.right * roamDistance, 0.3f);
    }
}