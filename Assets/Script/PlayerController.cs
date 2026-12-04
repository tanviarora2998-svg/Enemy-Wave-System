using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    Vector2 targetPos;
    float moveSpeed=5f;
    [SerializeField]private float fireRate = 0.2f;
    float timer;
    //float minX,maxX,minY,maxY;
    [SerializeField]private Transform firePoint;
    float xValue, yValue;
    [SerializeField]private FixedJoystick joystick;
    [SerializeField]private FixedJoystick Rotationaljoystick;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Camera cam = Camera.main;Vector3 bottomLeft = cam.ScreenToWorldPoint(new Vector3(0,0,0));Vector3 topRight = cam.ScreenToWorldPoint(new Vector3(Screen.width,Screen.height,0));minX = bottomLeft.x;maxX = topRight.x;minY = bottomLeft.y;maxY = topRight.y;
    }

    void Update()
    {
        // if(Input.GetMouseButton(0)){Vector3 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);touchPos.z=0;touchPos.x=Mathf.Clamp(touchPos.x, minX,maxY);touchPos.x=Mathf.Clamp(touchPos.x, minX,maxY);targetPos = touchPos;}
        timer +=Time.deltaTime;
        if(timer>=fireRate)
        {
            Shoot();
            timer=0;
        }
        // xValue = Input.GetAxis("Horizontal");// yValue = Input.GetAxis("Vertical");
        xValue = joystick.Horizontal;
        yValue = joystick.Vertical;
        targetPos = new Vector2(xValue,yValue);

        Vector3 mousePos = new Vector3(joystick.Horizontal, joystick.Vertical, 0f);
        if(mousePos.magnitude > 0.1f)
        {
            float targetAngle= Mathf.Atan2(mousePos.y,mousePos.x) *Mathf.Rad2Deg;
            transform.rotation= Quaternion.Euler(0,0, targetAngle);
        }
    }
    void Shoot()
    {
        GameObject bullet = PlayerBulletPool.Instance.GetBullets();
        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = firePoint.rotation;

        bullet.SetActive(true);
        AudioManager.instance.PlayBulletSound();
    }
    private void FixedUpdate()
    {
        Vector2 newPostion = rb.position + targetPos*moveSpeed*Time.fixedDeltaTime;
        rb.MovePosition(newPostion);
    }
}
// #if UNITY_ANDROID
//         {
//             if (joystick.Horizontal != 0 || joystick.Vertical != 0)
//             {
//                 float targetAngle = Mathf.Atan2(joystick.Vertical, joystick.Horizontal) * Mathf.Rad2Deg;
//                 transform.rotation = Quaternion.Euler(0, 0, targetAngle);
//             }
//             if (Input.GetMouseButton(0)&& !joystick.mouseIsOnJoystick)
//             {
//                 Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
//                 mousePos.z = 0;
//                 Vector2 direction = mousePos-transform.position;
//                 float targetAngle= Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg;
//                 transform.rotation= Quaternion.Euler(0,0, targetAngle);
//             }
//         }
// #endif
// }