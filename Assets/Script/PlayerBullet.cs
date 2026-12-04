using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    Rigidbody2D rb;
    float moveSpeed=10f;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void OnEnable()
    {
        Invoke(nameof(DisableBullet),1f);
    }
    void FixedUpdate()
    {
        rb.linearVelocity=transform.right*moveSpeed;
    }
    void DisableBullet()
    {
        PlayerBulletPool.Instance.enqueueBullet(this.gameObject);
        transform.position= Vector2.zero;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.CompareTag("Enemy"))
        {
            this.gameObject.SetActive(false);
            Enemy enemy = collision.GetComponentInParent<Enemy>();
            if (enemy==null || enemy.isDied)  
                return;
            
            enemy.OnHit();
            //Destroy(collision.gameObject,0.8f);
            //EnemyWaveSystem.Instance.KillEnemy();
            
        }
    }
}
