using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;
    public float smoothTime = 0.2f;

    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        if (target == null)
            target = GameObject.FindWithTag("Player").transform;

        if (target != null)
            offset = transform.position - target.position;
    }

    void FixedUpdate() // dùng FixedUpdate thay vì LateUpdate
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothTime);
    }
}
