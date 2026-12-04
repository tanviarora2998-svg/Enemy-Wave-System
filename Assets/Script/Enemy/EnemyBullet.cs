using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    Rigidbody2D rb;
    float speed = 5;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    public void Initialize(Vector2 direction)
    {
        rb.linearVelocity = direction* speed;
        float angle = Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0,0,angle); 
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(10f);
            Destroy(this.gameObject);
        }
    }
}
