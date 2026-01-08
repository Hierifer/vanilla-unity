using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float gravity = 9.81f;
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    private Animator animator;
    private string currentAnimState;

    // 动画状态名称，需要与 Animator Controller 中的 State Name 保持一致
    const string ANIM_IDLE = "idle";
    const string ANIM_WALK = "walking";
    const string ANIM_RUN = "Running";
    const string ANIM_JUMP = "Jumping";

    void Start()
    {
        controller = GetComponent<CharacterController>();
        
        // 获取 Animator 组件
        // 优先查找名为 "Furina" 的子节点
        Transform modelTransform = transform.Find("Furina");
        if (modelTransform != null)
        {
            animator = modelTransform.GetComponent<Animator>();
        }

        // 如果没找到，尝试在自身或所有子节点查找
        if (animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        
        // 如果没有 CharacterController，自动添加一个并设置默认值
        if (controller == null)
        {
            controller = gameObject.AddComponent<CharacterController>();
            controller.center = new Vector3(0, 1, 0); // 假设模型原点在脚底
            controller.height = 2f;
            controller.radius = 0.5f;
        }

        // 自动查找主相机
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        // 锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 确保 controller 不为空
        if (controller == null) return;

        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // 如果有相机，则根据相机的平面方向移动
        Vector3 move = Vector3.zero;
        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            move = forward * z + right * x;

            // 角色旋转跟随相机
            Vector3 lookDir = cameraTransform.forward;
            lookDir.y = 0;
            if (lookDir != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(lookDir);
            }
        }
        else
        {
            move = transform.right * x + transform.forward * z;
        }

        // 跳跃
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * 2f * gravity);
        }

        // 重力
        velocity.y -= gravity * Time.deltaTime;
        
        // 处理跑步速度
        float currentMoveSpeed = moveSpeed;
        bool isSprint = Input.GetKey(KeyCode.LeftShift);
        if (isSprint)
        {
            currentMoveSpeed *= 2.0f; // 按住 Shift 加速
        }

        // 合并移动：水平移动 + 垂直移动
        Vector3 finalMovement = (move * currentMoveSpeed) + (Vector3.up * velocity.y);
        controller.Move(finalMovement * Time.deltaTime);

        UpdateAnimation(move, isSprint);
    }

    private void UpdateAnimation(Vector3 moveInput, bool isSprint)
    {
        if (animator == null) return;

        string newState = currentAnimState;

        // 优先级：空中 > 移动 > 待机
        if (!isGrounded)
        {
            newState = ANIM_JUMP;
        }
        else
        {
            if (moveInput.sqrMagnitude > 0.01f)
            {
                newState = isSprint ? ANIM_RUN : ANIM_WALK;
            }
            else
            {
                newState = ANIM_IDLE;
            }
        }

        // 状态切换
        if (currentAnimState != newState)
        {
            // 使用 CrossFade 平滑过渡
            animator.CrossFade(newState, 0.1f);
            currentAnimState = newState;
        }
    }
}
