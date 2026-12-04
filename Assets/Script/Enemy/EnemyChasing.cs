using UnityEngine;

public class EnemyChasing : MonoBehaviour
{
    public float moveSpeed = 5;
    Rigidbody2D rb2D;   
    Enemy enemy;
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        enemy = GetComponent<Enemy>();
    }

    public void MoveToTarget(Vector2 target)
    {
        Vector2 direction = (target - rb2D.position).normalized;
        rb2D.linearVelocity = direction * moveSpeed;
        //float distance = Vector2.Distance(target,rb2D.position);
    }
    public void StopMovement()
    {
        rb2D.linearVelocity = Vector2.zero;
    }
}
