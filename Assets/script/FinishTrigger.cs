using UnityEngine;

/// <summary>
/// 挂在终点平台的触发盒上：玩家（tag = touch，即 Player）进入触发范围就通知 FinishManager 弹出结算界面。
/// </summary>
public class FinishTrigger : MonoBehaviour
{
    public FinishManager manager;

    private void Awake()
    {
        if (manager == null) manager = FindObjectOfType<FinishManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (manager == null) return;

        // Player 本体与子物体 PlayerObj 都带碰撞体，tag 可能挂在刚体所在物体上
        bool isPlayer = other.CompareTag("touch")
            || (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("touch"));

        if (isPlayer) manager.Complete();
    }
}
