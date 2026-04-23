using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Shoot Settings")]
    public GameObject bulletPrefab;
    public Transform shootPoint;
    public Transform target;         // target bạn muốn bắn tới
    public float launchSpeed = 15f;  // tốc độ ném
    
    void Update()
    {
        if (target == null)
        {
            GameObject enemy = GameObject.FindWithTag("ShootTarget");
            if (enemy != null)
            {
                target = enemy.transform;
            }
        }
    }
    public void ShootAtTarget()
    {
        CamManager camManager = FindObjectOfType<CamManager>();
        camManager.Shooting();

        if (target == null) return;
        
        Debug.Log("Shooting at: " + target.position);

        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.useGravity = true;

        // Tính vận tốc cần thiết
        Vector3 velocity = CalculateVelocity(target.position, shootPoint.position, launchSpeed);

        rb.velocity = velocity;
    }

    /// <summary>
    /// Tính vận tốc ban đầu để đạn bay từ point A -> point B với tốc độ cho trước
    /// </summary>
    Vector3 CalculateVelocity(Vector3 target, Vector3 origin, float speed)
    {
        Vector3 dir = target - origin;          // vector từ A -> B
        Vector3 dirXZ = new Vector3(dir.x, 0, dir.z);

        float distXZ = dirXZ.magnitude;         // khoảng cách ngang
        float heightDiff = dir.y;               // chênh lệch độ cao
        float gravity = Mathf.Abs(Physics.gravity.y);

        // Thời gian bay = quãng đường ngang / tốc độ ngang
        float time = distXZ / speed;

        // Vận tốc XZ
        Vector3 velocityXZ = dirXZ.normalized * speed;

        // Vận tốc Y = (deltaY / t) + (0.5 * g * t)
        float velocityY = (heightDiff / time) + (0.5f * gravity * time);

        Vector3 result = velocityXZ + Vector3.up * velocityY;
        return result;
    }
}
