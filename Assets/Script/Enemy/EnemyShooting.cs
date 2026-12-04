using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate=2f;
    public float bulletSpeed = 8;
    float timer;
    EnemyDetectTarget enemyDetectTarget;
    void Start()
    {
        enemyDetectTarget=GetComponent<EnemyDetectTarget>();
    }

    public void Shoot()
    {
       if (enemyDetectTarget.target == null) return;

       timer +=Time.deltaTime;
       if(timer < fireRate) return;

       Vector2 direction = (enemyDetectTarget.target.transform.position-transform.position).normalized;
       GameObject  bullet = Instantiate(bulletPrefab,transform.position,Quaternion.identity);
       bullet.GetComponent<EnemyBullet>().Initialize(direction);
       AudioManager.instance.PlayEnemyBulletSound();
       timer =0;
    }
}