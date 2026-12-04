using Unity.Mathematics;
using UnityEngine;
using System.Collections.Generic;

public class PlayerBulletPool : MonoBehaviour
{
    public static PlayerBulletPool Instance;
    [SerializeField]private GameObject bulletPrefab;
    private int poolSize = 20;
    // GameObject[] bullets;
    private Queue<GameObject> bulletsQueue= new Queue<GameObject>();
    [SerializeField]private Transform bulletParent;
    void Start()
    {
        Instance= this;
        // bullets = new GameObject[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            GameObject bulletObj = Instantiate(bulletPrefab, transform.position, Quaternion.identity, bulletParent.transform);
            bulletObj.name = "Bullet" + i;
            bulletsQueue.Enqueue(bulletObj);
            bulletObj.SetActive(false);
        }
    } 
    public GameObject GetBullets()
    {
     for (int i = 0; i < poolSize; i++)
     {
        if (!bulletsQueue.Peek().activeInHierarchy)
        {
            return bulletsQueue.Dequeue();
        }
        
     }
     return null;   
    }
    public void enqueueBullet(GameObject bullet)
    {
        bulletsQueue.Enqueue(bullet);
        bullet.SetActive(false);

    }
}