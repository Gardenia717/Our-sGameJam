using UnityEngine;

public class CubeForce : MonoBehaviour
{
    private Rigidbody rb;
    private bool firstForce = true;   // 非 readonly

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;        // 初始冻结
    }

    void FixedUpdate()
    {
        BallAttract driver = FindObjectOfType<BallAttract>();
        if (!driver) return;

        Vector3 dir = driver.Position - transform.position;
        if (dir.magnitude < 0.1f) return;
        dir.Normalize();

        bool attract = driver.IsAttracting;
        Vector3 f = attract ? dir : -dir;

        // 第一次受力时解锁
        if (firstForce)
        {
            rb.isKinematic = false;
            firstForce = false;
        }

        rb.AddForce(f * driver.force, ForceMode.Acceleration);
    }
}