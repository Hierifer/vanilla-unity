using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public float mouseSensitivity = 100f;
    public float distanceFromTarget = 10f;
    public Vector2 pitchLimits = new Vector2(-40, 85);
    public Vector3 offset = new Vector3(0, 1.5f, 0); // 目标点的垂直/基础偏移
    public float screenXOffset = 0f; // 屏幕水平偏移（过肩视角：正数相机右移，玩家在屏幕左侧）
    public LayerMask collisionLayers = 1; // 默认只检测 Default 层，建议在 Inspector 中设置为 Everything 但排除 Player 层
    public float cameraCollisionRadius = 0.3f; // 相机碰撞检测半径
    public float minDistance = 0.5f; // 相机距离目标的最小距离

    private float xRotation = 0f;
    private float yRotation = 0f;
    private float currentDistance;

    void Start()
    {
        currentDistance = distanceFromTarget;

        // 如果没有手动赋值 Target，尝试自动查找标签为 "Player" 的对象
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                Debug.LogWarning("CameraController: 请手动将 Player 拖入 Target 槽位，或者给 Player 设置 'Player' 标签。");
            }
        }

        // 初始化角度
        Vector3 angles = transform.eulerAngles;
        xRotation = 45f; // 默认俯视 45 度
        yRotation = angles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, pitchLimits.x, pitchLimits.y);

        Quaternion rotation = Quaternion.Euler(xRotation, yRotation, 0);
        
        // 1. 计算基础焦点（通常是玩家头部或胸部）
        Vector3 focusPoint = target.position + offset;
        
        // 2. 应用屏幕偏移（过肩视角逻辑）
        // 如果 screenXOffset > 0，相机向右移动，焦点看起来会偏左
        Vector3 cameraOffset = rotation * Vector3.right * screenXOffset;
        Vector3 finalFocusPoint = focusPoint + cameraOffset;

        // 计算理想位置的方向
        Vector3 direction = rotation * Vector3.back; // Vector3.back is (0, 0, -1)

        // 碰撞检测 (Spring Arm)
        RaycastHit hit;
        float targetDist = distanceFromTarget;

        // 使用 SphereCast 检测相机路径上的障碍物
        // 从 finalFocusPoint 向相机方向发射
        if (Physics.SphereCast(finalFocusPoint, cameraCollisionRadius, direction, out hit, distanceFromTarget, collisionLayers))
        {
            // 如果碰到障碍物，将距离缩短到障碍物位置
            targetDist = hit.distance;
        }

        // 平滑过渡距离
        currentDistance = Mathf.Lerp(currentDistance, targetDist, Time.deltaTime * 20f);
        if (currentDistance < minDistance) currentDistance = minDistance;

        Vector3 position = finalFocusPoint + direction * currentDistance;

        transform.rotation = rotation;
        transform.position = position;
    }

    // 在 Scene 视图中绘制调试球，方便调整 Offset
    void OnDrawGizmosSelected()
    {
        if (target != null)
        {
            Gizmos.color = Color.red;
            Vector3 focusPoint = target.position + offset;
            Gizmos.DrawWireSphere(focusPoint, 0.2f);
            
            if (screenXOffset != 0)
            {
                Gizmos.color = Color.green;
                // 注意：这里无法准确预知运行时的 rotation，只能画出基础 offset
                Gizmos.DrawWireSphere(focusPoint, 0.1f);
            }
        }
    }
}
