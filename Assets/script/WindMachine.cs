using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WingMachine : MonoBehaviour
{
    public float force = 20; //����
    public float range = 5f; //��Χ
    public float coneAngle = 30; //������н�
    private Collider[] colliders = new Collider[64]; //�洢��⵽����ײ��
    [Header("����")]
    public bool drawGizmos = true;
    public Color gizmoFillColor = new Color(0.2f, 0.6f, 1f, 0.12f);
    public Color gizmoEdgeColor = new Color(0.2f, 0.6f, 1f, 0.9f);
    private void FixedUpdate()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, range, colliders);//��ü�⵽����ײ������������s
        for (int i = 0; i < count; i++)
        {
            Collider collider = colliders[i];
            if (collider == null)
            {
                continue;//�����յ���ײ��  
            }
            Rigidbody rb = collider.GetComponent<Rigidbody>();//��ø���

            if (rb == null)
            {
                continue;//����û�и��������
            }
            Vector3 toTarget = (rb.transform.position - transform.position).normalized;//��÷���
            float distance = Vector3.Distance(rb.transform.position, transform.position);//��þ���
            float angle = Vector3.Angle(transform.forward, toTarget);
            if (angle > coneAngle) continue; // �������η�Χ
            float force1 = Mathf.Clamp01(1f - (distance / Mathf.Max(0.0001f, range))); // ˥��������Ӱ����������
            rb.AddForce(toTarget * force1 * force, ForceMode.Force);          // ����Ӧ�õ��������ģ�AddForce ���Զ�Ӧ�õ����ģ���ʹ��ѡ��� ForceMode force1����01֮��

        }
    }
    void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        Gizmos.color = gizmoFillColor;
        // ��һ���򻯵ı�ʾ��Χ�����Σ�
        Gizmos.DrawSphere(transform.position, 0.02f);

        // �����α���
        Gizmos.color = gizmoEdgeColor;
        Vector3 forward = transform.forward;
        Quaternion leftRot = Quaternion.AngleAxis(-coneAngle, transform.up);
        Quaternion rightRot = Quaternion.AngleAxis(coneAngle, transform.up);
        Vector3 leftDir = leftRot * forward * range;
        Vector3 rightDir = rightRot * forward * range;
        Gizmos.DrawLine(transform.position, transform.position + leftDir);
        Gizmos.DrawLine(transform.position, transform.position + rightDir);

        // �������м���������õر�������
        int steps = Mathf.Clamp(Mathf.CeilToInt(coneAngle / 5f), 1, 36);
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float a = Mathf.Lerp(-coneAngle, coneAngle, t);
            Quaternion rot = Quaternion.AngleAxis(a, transform.up);
            Vector3 dir = rot * forward * range;
            Gizmos.DrawLine(transform.position, transform.position + dir);
        }
    }

}