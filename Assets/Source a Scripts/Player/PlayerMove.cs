using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed, tempSpeed;
    public float rotationSpeed = 10f;
    public SkillScriptableObject skillData;

    [Header("References")]
    public Joystick joystick;
    public Transform cam; // Tham chiếu tới camera
    public CamManager camManager;

    private Rigidbody rb;
    private Vector3 startPos;
    private Quaternion startRot;

    [Header("Buff")]
    public TimingBar timingBar;
    public bool isBuff = false;
    public GameObject Buff1, Buff2;

    [Header("Animate")]
    public Animator animator;

    private void Awake()
    {
        moveSpeed = skillData.skillCount;
        tempSpeed = moveSpeed;
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Start()
    {
        // Lưu vị trí và góc ban đầu của player
        startPos = transform.position;
        startRot = transform.rotation;
        // lấy cam là obj tag MainCamera
        if (cam == null)
        {
            cam = Camera.main.transform;
        }
        if (camManager == null)
        {
            camManager = GameObject.FindWithTag("Camanager").GetComponent<CamManager>();
        }
    }

    private void FixedUpdate()
    {
        if (joystick == null)
        {
            joystick = FindObjectOfType<Joystick>();
        }

        if(timingBar == null)
        {
            timingBar = FindObjectOfType<TimingBar>();
        }
        StartCoroutine(BuffSpeed());

        if (!camManager.isPlay)
        {
            // Reset về vị trí + xoay ban đầu
            transform.position = startPos;
            transform.rotation = startRot;

            // Dừng mọi vận tốc
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            return;
        }

        // Lấy input từ joystick
        float h = joystick.Horizontal;
        float v = joystick.Vertical;

        // Hướng di chuyển ban đầu
        Vector3 move = new Vector3(h, 0, v);

        if (move.magnitude > 0.1f)
        {
            // Lấy hướng của camera (bỏ trục Y)
            Vector3 camForward = cam.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = cam.right;
            camRight.y = 0f;
            camRight.Normalize();

            // Đổi hướng move theo hướng camera
            Vector3 moveDir = (camForward * v + camRight * h).normalized;

            // Di chuyển
            rb.velocity = new Vector3(moveDir.x * moveSpeed, rb.velocity.y, moveDir.z * moveSpeed);

            // Xoay mặt player theo hướng di chuyển
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);

            // 👉 Thêm dòng này để bật animation chạy
            animator.SetBool("isRun", true);
        }
        else
        {
            // Không di chuyển ngang, chỉ giữ lại velocity Y (vd: gravity)
            rb.velocity = new Vector3(0, rb.velocity.y, 0);

            // 👉 Thêm dòng này để tắt animation chạy
            animator.SetBool("isRun", false);
        }


        StartCoroutine(BalanceSpeed());
    }

    IEnumerator BuffSpeed()
    {
        if (timingBar.score >= 80 && !isBuff)
        {
            Buff1.SetActive(true);
            Buff2.SetActive(true);
            moveSpeed *= 2;
            isBuff = true;                
        }
        else yield break;
    }
    
    IEnumerator BalanceSpeed()
    {   
        if (!isBuff && !camManager.isPlay) yield break;

        yield return new WaitForSeconds(2f);
        moveSpeed = tempSpeed;
        Buff1.SetActive(false);
        Buff2.SetActive(false);
    }
}
