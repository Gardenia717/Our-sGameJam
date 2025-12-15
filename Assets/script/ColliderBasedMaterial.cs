using UnityEngine;

public class MaterialBasedObjectController : MonoBehaviour
{
    [Header("目标设置")]
    public PlayerMaterialSwitcher playerMaterialSwitcher; // 拖入Player的材质切换脚本

    [Header("材质设置")]
    public int targetMaterialIndex = 1; // 需要物体有碰撞箱时的材质索引

    private Collider[] objectColliders;
    private bool collisionsEnabled = false;

    private void Start()
    {
        if (playerMaterialSwitcher == null)
        {
            // 自动查找Player上的材质切换脚本
            playerMaterialSwitcher = FindObjectOfType<PlayerMaterialSwitcher>();
        }

        // 获取组件
        objectColliders = gameObject.GetComponentsInChildren<Collider>();
        // 初始更新一次碰撞箱状态
        UpdateObjectColliders();
    }

    private void Update()
    {
        // 每帧检查材质是否变化
        UpdateObjectColliders();
    }

    private void UpdateObjectColliders()
    {
        if (playerMaterialSwitcher != null)
        {
            // 获取当前材质索引
            int currentIndex = playerMaterialSwitcher.GetCurrentMaterialIndex();
            bool shouldShow = (currentIndex == targetMaterialIndex);

            SetCollidersEnabled(shouldShow);
        }
    }

    // 设置碰撞器启用状态
    public void SetCollidersEnabled(bool enabled)
    {
        foreach (Collider collider in objectColliders)
        {
            if (collider != null)
            {
                collider.enabled = enabled;
            }
        }
        collisionsEnabled = enabled;
    }
}