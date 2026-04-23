using System.Collections;
using UnityEngine;

public class TrashCar : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 5f;        // current speed (thay đổi trong runtime)
    public float tempSpeed = 5f;    // max/original speed (set ở Start)
    private float targetSpeed;      // mục tiêu để MoveTowards
    public float speedChangeRate = 2f; // units per second khi tăng/giảm tốc

    private int currentIndex = 0;

    [Header("Trash Bin")]
    public GameObject trashBinPrefab;
    public Transform spawnSpot;
    public int countBinSpawn = 0;

    private bool isSpawning = false;        // khóa spawn bin
    private bool isProcessingTrash = false; // khóa xử lý khi tìm thấy trash bin

    public CamManager camManager;
    public HealthManager healthManager;
    public Animator animator;

    [Header("Tuning")]
    public float waypointReachThreshold = 0.3f;
    public float rotationSpeed = 5f; // tốc độ quay xe khi đổi hướng

    void Start()
    {
        // giữ giá trị gốc
        tempSpeed = speed;
        targetSpeed = tempSpeed;
    }

    void Update()
    {
        // update tốc độ mượt
        speed = Mathf.MoveTowards(speed, targetSpeed, speedChangeRate * Time.deltaTime);

        // bảo vệ null
        if (camManager != null)
        {
            if (!camManager.isPlay)
            {
                // reset vị trí về waypoint đầu (nếu có) và dừng mọi hoạt động
                if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
                {
                    transform.position = waypoints[0].position;
                    transform.rotation = waypoints[0].rotation;
                }
                return;
            }
        }

        if (waypoints == null || waypoints.Length == 0) return;

        // di chuyển đến waypoint hiện tại
        Transform target = waypoints[currentIndex];
        if (target == null) return;

        Vector3 nextPos = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // 🔥 lấy hướng theo target (fix lỗi xe không xoay)
        Vector3 direction = (target.position - transform.position).normalized;

        // apply position
        transform.position = nextPos;

        // quay xe theo hướng di chuyển (mượt)
        if (direction.sqrMagnitude > 0.0001f)
        {
            Quaternion desired = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, Time.deltaTime * rotationSpeed);
        }

        // nếu đến waypoint thì chuyển sang waypoint tiếp
        if (Vector3.Distance(transform.position, target.position) < waypointReachThreshold)
        {
            currentIndex++;
            if (currentIndex >= waypoints.Length) currentIndex = 0;
        }

        // spawn bin nếu có nhu cầu và chưa đang spawn
        if (countBinSpawn > 0 && !isSpawning)
        {
            StartCoroutine(SpawnBin());
        }
    }

    // Coroutine spawn bin
    IEnumerator SpawnBin()
    {
        if (isSpawning) yield break;
        isSpawning = true;

        int randomTime = Random.Range(5, 10);
        yield return new WaitForSeconds(randomTime);

        // giảm tốc dần
        targetSpeed = 0f;
        yield return new WaitUntil(() => speed <= 0.01f);

        // spawn tại spawnSpot nếu có, còn không thì tại xe
        Vector3 spawnPos = (spawnSpot != null) ? spawnSpot.position : transform.position;
        Quaternion spawnRotation = transform.rotation * Quaternion.Euler(0, 270f, 0);

        if (trashBinPrefab != null)
        {
            Instantiate(trashBinPrefab, spawnPos, spawnRotation);
        }

        countBinSpawn = Mathf.Max(0, countBinSpawn - 1);

        yield return new WaitForSeconds(1f);

        // tăng tốc lại
        targetSpeed = tempSpeed;
        isSpawning = false;
    }

    // Xử lý khi phát hiện trash bin
    IEnumerator FindedTrashBin(GameObject trashbin)
    {
        if (isProcessingTrash) yield break;
        isProcessingTrash = true;

        targetSpeed = 0f;
        yield return new WaitUntil(() => speed <= 0.01f);
        animator.SetBool("isOpen", true);

        yield return new WaitForSeconds(2f);

        TrashBins trashbinScript = trashbin != null ? trashbin.GetComponentInChildren<TrashBins>() : null;
        DogControl dogControl = FindObjectOfType<DogControl>();

        if (trashbinScript != null && trashbinScript.playerHide != null &&
            trashbinScript.playerHide.IsHiding() && trashbinScript.isHideSpot)
        {
            trashbinScript.playerHide.Unhide();
            yield return new WaitForEndOfFrame();

            if (healthManager != null)
            {
                int randomDamage = Random.Range(1, 5);
                healthManager.UpdateHealthUI(randomDamage);
            }

            if (dogControl != null)
            {
                dogControl.HuntPlayer();
            }

            yield return new WaitForSeconds(0.1f);
        }

        if (trashbin != null)
        {
            DestroyDebugger.SafeDestroy(trashbin.transform.parent.gameObject);
            animator.SetBool("isOpen", false);
        }

        targetSpeed = tempSpeed;
        isProcessingTrash = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TrashBin"))
        {
            StartCoroutine(FindedTrashBin(other.gameObject));
            countBinSpawn++;
        }
    }
}
