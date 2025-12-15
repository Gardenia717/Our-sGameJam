using UnityEngine;

public class GrapplingSystem : MonoBehaviour
{
    [Header("核心设置")]
    [Tooltip("用于检测的主相机")]
    public Camera mainCamera;
    [Tooltip("吸附区域的标签（需给区域Collider设置此标签）")]
    public string grappleAreaTag = "GrappleArea";
    [Tooltip("最大吸附距离")]
    public float maxGrappleDistance = 15f;
    [Tooltip("吸附移动速度")]
    public float grappleSpeed = 20f;
    [Tooltip("吸附时是否忽略重力")]
    public bool ignoreGravityWhenGrappling = true;
    [Tooltip("吸附到区域的中心点还是最近点")]
    public bool grappleToCenter = false;

    [Header("视觉反馈")]
    [Tooltip("准星图片（可选）")]
    public Texture2D crosshairTexture;
    [Tooltip("有效区域时的准星颜色")]
    public Color validTargetColor = Color.green;
    [Tooltip("无效区域时的准星颜色")]
    public Color invalidTargetColor = Color.red;

    // 私有变量
    private Collider currentGrappleArea; // 当前瞄准的吸附区域
    private Vector3 targetPosition; // 最终吸附目标位置
    private bool isGrappling = false; // 是否正在吸附中
    private Rigidbody rb; // 玩家刚体组件

    private void Start()
    {
        // 获取玩家刚体组件
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("未找到Rigidbody组件！请为玩家添加刚体", this);
        }

        // 如果未指定相机，自动获取主相机
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        // 检测瞄准的吸附区域
        DetectGrappleArea();

        // 处理吸附输入
        HandleGrappleInput();
    }

    private void FixedUpdate()
    {
        // 如果正在吸附，执行移动逻辑
        if (isGrappling && currentGrappleArea != null)
        {
            PerformGrappleMovement();
        }
    }

    /// <summary>
    /// 检测相机视角内的吸附区域
    /// </summary>
    private void DetectGrappleArea()
    {
        Ray ray = mainCamera.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        // 射线检测，只检测指定标签的区域Collider
        if (Physics.Raycast(ray, out hit, maxGrappleDistance))
        {
            if (hit.collider.CompareTag(grappleAreaTag))
            {
                currentGrappleArea = hit.collider;

                // 计算吸附目标位置：中心点或射线命中点
                if (grappleToCenter)
                {
                    targetPosition = currentGrappleArea.bounds.center;
                }
                else
                {
                    // 确保目标位置在区域内
                    targetPosition = currentGrappleArea.ClosestPoint(hit.point);
                }
                return;
            }
        }

        // 未检测到有效区域
        currentGrappleArea = null;
    }

    /// <summary>
    /// 处理吸附输入逻辑
    /// </summary>
    private void HandleGrappleInput()
    {
        // 按下T键且有有效区域时开始吸附
        if (Input.GetKeyDown(KeyCode.T) && currentGrappleArea != null && !isGrappling)
        {
            isGrappling = true;

            // 如果设置忽略重力，则暂时关闭重力
            if (rb != null && ignoreGravityWhenGrappling)
            {
                rb.useGravity = false;
            }
        }

        // 松开T键或到达目标位置时结束吸附
        if (Input.GetKeyUp(KeyCode.T) || (isGrappling &&
            Vector3.Distance(transform.position, targetPosition) < 1f))
        {
            isGrappling = false;

            // 恢复重力
            if (rb != null && ignoreGravityWhenGrappling)
            {
                rb.useGravity = true;
            }
        }
    }

    /// <summary>
    /// 执行吸附移动
    /// </summary>
    private void PerformGrappleMovement()
    {
        if (rb == null || currentGrappleArea == null) return;

        // 计算朝向目标位置的方向
        Vector3 direction = (targetPosition - transform.position).normalized;

        // 使用刚体移动玩家（保留Y轴移动，支持垂直区域吸附）
        rb.velocity = direction * grappleSpeed;
    }

    /// <summary>
    /// 绘制准星（可选）
    /// </summary>
    private void OnGUI()
    {
        if (crosshairTexture == null) return;

        // 设置准星位置在屏幕中心
        float crosshairSize = 32f;
        Rect crosshairRect = new Rect(
            (Screen.width - crosshairSize) / 2,
            (Screen.height - crosshairSize) / 2,
            crosshairSize,
            crosshairSize
        );

        // 根据是否有有效区域设置准星颜色
        GUI.color = currentGrappleArea != null ? validTargetColor : invalidTargetColor;
        GUI.DrawTexture(crosshairRect, crosshairTexture);
        GUI.color = Color.white; // 重置颜色
    }

    /// <summary>
    /// 绘制Gizmos辅助线（场景视图）
    /// </summary>
    private void OnDrawGizmos()
    {
        // 绘制射线检测范围
        if (mainCamera != null)
        {
            Gizmos.color = currentGrappleArea != null ? Color.green : Color.red;
            Ray ray = mainCamera.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));
            Gizmos.DrawLine(ray.origin, ray.origin + ray.direction * maxGrappleDistance);
        }

        // 绘制当前吸附区域和目标点
        if (currentGrappleArea != null)
        {
            // 绘制区域边界
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(currentGrappleArea.bounds.center, currentGrappleArea.bounds.size);

            // 绘制目标吸附点
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(targetPosition, 0.3f);
        }

        // 绘制当前吸附路径（如果正在吸附）
        if (isGrappling)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(transform.position, targetPosition);
        }
    }
}


