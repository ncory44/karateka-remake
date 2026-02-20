using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;  
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(2f, 0, 0);


    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = new Vector3(target.position.x + offset.x, transform.position.y + offset.y, -10f);
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
    }
}
