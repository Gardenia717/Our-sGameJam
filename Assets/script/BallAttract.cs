using UnityEngine;
using System.Collections.Generic;  // 用于管理附着物体的列表

public class BallAttract : MonoBehaviour
{
    [Header("拖材质")]
    public Material mat4;   // 排斥材质
    public Material mat5;   // 吸引材质

    [Header("力参数")]
    public float force;             // 力的大小
    public float attractRange = 5f; // 吸引/排斥的有效范围
    public float attachDistance = 1f; // 触发附着的距离（物体靠近到这个距离时附着）

    [Header("解除附着设置")]
    public KeyCode detachKey = KeyCode.Alpha4; // 按6键解除所有附着

    private Renderer rend;
    private List<GameObject> attachedObjects = new List<GameObject>(); // 存储已附着的物体

    void Awake() => rend = GetComponent<Renderer>();

    void Update()
    {
        // 1. 切换材质（原功能保留）
        if (Input.GetKeyDown(KeyCode.Alpha4)) rend.material = mat4;
        if (Input.GetKeyDown(KeyCode.Alpha5)) rend.material = mat5;

        // 2. 新增：按指定按键解除所有附着
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            DetachAllObjects();
        }
    }

    void FixedUpdate()
    {
        // 检测范围内的所有碰撞体
        Collider[] colliders = Physics.OverlapSphere(transform.position, attractRange);

        foreach (Collider col in colliders)
        {
            // 跳过自身和已附着的物体
            if (col.gameObject == gameObject || attachedObjects.Contains(col.gameObject))
                continue;

            Rigidbody rb = col.GetComponent<Rigidbody>();
            if (rb == null) continue; // 只对带刚体的物体生效

            // 计算力的方向（朝向自己=吸引，远离自己=排斥）
            Vector3 direction = (transform.position - col.transform.position).normalized;
            if (!IsAttracting) direction = -direction; // 排斥时反转方向

            // 施加力（物理更新用Time.fixedDeltaTime更稳定）
            rb.AddForce(direction * force * Time.fixedDeltaTime);

            // 检测是否达到附着条件（吸引状态+距离足够近）
            if (IsAttracting && Vector3.Distance(transform.position, col.transform.position) < attachDistance)
            {
                AttachObject(col.gameObject, rb);
            }
        }
    }

    // 附着物体的逻辑
    private void AttachObject(GameObject obj, Rigidbody rb)
    {
        // 将物体设为当前物体的子物体（实现"附着在身上"）
        obj.transform.SetParent(transform);

        // 冻结刚体运动（避免附着后还受物理影响）
        rb.constraints = RigidbodyConstraints.FreezeAll;

        // 添加到已附着列表，避免重复处理
        attachedObjects.Add(obj);
    }

    // 新增：解除所有附着的逻辑
    private void DetachAllObjects()
    {
        foreach (GameObject obj in attachedObjects)
        {
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                obj.transform.SetParent(null); // 恢复为独立物体（脱离附着）
                rb.constraints = RigidbodyConstraints.None; // 恢复物理运动
            }
        }
        attachedObjects.Clear(); // 清空已附着列表
    }

    // 供外部读取的属性（原功能保留）
    public bool IsAttracting => rend.material.name.StartsWith("2");
    public Vector3 Position => transform.position;
}