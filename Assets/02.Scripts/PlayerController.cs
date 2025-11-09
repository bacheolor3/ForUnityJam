using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animation))]
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public float turnSmoothTime = 0.08f;
    [SerializeField] float jumpBlendLock = 0.15f; // 점프 직후 전환 금지 시간
    float jumpLockUntil = 0f;

    [Header("카메라 설정")]
    public Transform cameraHolder;    // 플레이어 자식 (카메라를 담는 빈 오브젝트)
    public float mouseSensitivity = 100f;
    public float pitchLimit = 80f;

    [Header("Animation Clip Names (Animation 컴포넌트에 있는 이름과 동일)")]
    public string idleClip = "idle";
    public string runFClip = "run";
    public string runBackClip = "runback";
    public string runLeftClip = "runleft";
    public string runRightClip = "runright";
    public string jumpClip = "jump";
    public string landClip = "jump-land";
    // 승패 같은 연출이 필요하면 아래 메서드로 재생: PlayWin(), PlayLose()

    private CharacterController controller;
    private Animation anim;

    private Vector3 velocity;
    private bool wasGrounded;
    private float xRotation = 0f;
    private float turnRef;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animation>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 루프/원샷 권장 설정(필요 시 Inspector에서 바꿔도 됨)
        SetWrap(idleClip, WrapMode.Loop);
        SetWrap(runFClip, WrapMode.Loop);
        SetWrap(runBackClip, WrapMode.Loop);
        SetWrap(runLeftClip, WrapMode.Loop);
        SetWrap(runRightClip, WrapMode.Loop);
        SetWrap(jumpClip, WrapMode.ClampForever);
        SetWrap(landClip, WrapMode.ClampForever);

        Cross(idleClip, 0f); // 시작은 idle
    }

    void Update()
    {
        Move();
        Look();
    }

    void Move()
    {
        bool grounded = controller.isGrounded;

        // ===== 입력 =====
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(moveX, 0f, moveZ);
        input = Vector3.ClampMagnitude(input, 1f);

       // ===== 회전(카메라 기준) + 이동 =====

        // 1) 카메라 기준 이동 벡터 만들기 (부호 유지: 앞/뒤/좌/우)
        Vector3 camF = Camera.main ? Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized
                                : transform.forward;
        Vector3 camR = Camera.main ? Vector3.ProjectOnPlane(Camera.main.transform.right,   Vector3.up).normalized
                                : transform.right;


        // ===== 이동 =====
        // 입력(z: 전/후, x: 좌/우)을 카메라 기준으로 합성
        Vector3 move = camF * input.z + camR * input.x;   // ← 부호 살아있음(뒤로가면 진짜 뒤로 이동)
        controller.Move(move * moveSpeed * Time.deltaTime);

        // 2) 회전: 전진할 때만(원하면 항상 회전해도 됨)
        if (input.sqrMagnitude > 0.0001f && input.z >= 0f)   // 뒤로갈 땐 캐릭터가 뒤로 걸어가게 유지
        {
            float targetY = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            float y = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetY, ref turnRef, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, y, 0f);
        }

        // ===== 점프/중력/착지 =====
        if (grounded)
        {
            if (!wasGrounded) // 막 착지한 순간
                Cross(landClip, 0.06f);

            if (velocity.y < 0f) velocity.y = -2f;

            if (Input.GetButtonDown("Jump"))
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                Cross(jumpClip, 0.05f);
                jumpLockUntil = Time.time + jumpBlendLock;   // ★ 이 동안 로코모션 전환 금지
            }
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);

       // 지상 로코모션 애니는 점프 잠금이 끝나고, jump가 재생 중이 아닐 때만
        if (grounded && Time.time >= jumpLockUntil && !anim.IsPlaying(jumpClip))
        {
            PlayLocomotionByDirection(input);
        }
        wasGrounded = grounded;
    }

    void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -pitchLimit, pitchLimit);

        if (cameraHolder)
            cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    void PlayLocomotionByDirection(Vector3 input)
    {
        if (input.sqrMagnitude < 0.01f)
        {
            Cross(idleClip, 0.08f);
            return;
        }

        // 입력을 카메라 기준으로 분류(전/후/좌/우)
        Vector3 camAligned = Quaternion.Euler(0f, CameraYaw(), 0f) * input;
        Vector3 local = transform.InverseTransformDirection(camAligned).normalized;

        if (local.z > 0.6f)           Cross(runFClip, 0.06f);
        else if (local.z < -0.6f)     Cross(runBackClip, 0.06f);
        else if (local.x > 0f)        Cross(runRightClip, 0.06f);
        else                          Cross(runLeftClip, 0.06f);
    }

    float CameraYaw()
    {
        var cam = Camera.main;
        return cam ? cam.transform.eulerAngles.y : transform.eulerAngles.y;
    }

    void Cross(string clip, float fade = 0.1f)
    {
        if (string.IsNullOrEmpty(clip)) return;
        if (!anim.GetClip(clip)) return;
        anim.CrossFade(clip, fade);
    }

    void SetWrap(string clip, WrapMode mode)
    {
        if (!string.IsNullOrEmpty(clip) && anim[clip] != null)
            anim[clip].wrapMode = mode;
    }

    // 외부에서 호출용(승/패 등 연출)
    public void PlayWin()  => Cross("WIN", 0.1f);
    public void PlayLose() => Cross("LOSE", 0.1f);
}
