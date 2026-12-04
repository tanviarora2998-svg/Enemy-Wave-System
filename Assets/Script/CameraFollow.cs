using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0,0,-10);
  
    void Update()
    {
        if(target!=null)
        {
            Vector3 targetPosition = target.position + offset;
            transform.position = Vector3.Lerp(transform.position,targetPosition, smoothSpeed * Time.deltaTime);
        }
    }
}
