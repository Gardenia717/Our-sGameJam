using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Elavetorconrtol : MonoBehaviour
{

    // ����ʹ�� x �� z ����

    // Start is called before the first frame update
    private Vector3 lowPoint;   
    private Vector3 highPoint;   
    private Vector3 currentTarget;
    [Header("��������")]
    public float liftHeight;
    [Header("�ٶ�(m/s)")]
    public float speed;

    bool goingUp = true;
    bool stopAtLow = false;      // true = ���͵��ͣ��

    public void GoUp()            // ���봥����ʱ����
    {
        stopAtLow = false;       // ѭ��ģʽ
        currentTarget = highPoint;
        enabled = true;          // ȷ���˶�����
    }

    public void GoDown()          // �뿪������ʱ����
    {
        stopAtLow = true;        // �ص�ͣ��ģʽ
        currentTarget = lowPoint;
        enabled = true;          // �����ͣ�����´�
    }

    void Awake()
    {
        lowPoint = transform.position;
        highPoint = lowPoint + new Vector3(0, liftHeight, 0);
        currentTarget = lowPoint;
        enabled = false;         // Ĭ�Ͼ�ֹ
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, currentTarget, speed * Time.deltaTime);

        if (transform.position == currentTarget)
        {
            // ���͵��ұ�Ҫ��ͣ�� �� ��ͣ
            if (currentTarget == lowPoint && stopAtLow)
            {
                enabled = false;
                return;
            }

            // ����ѭ����ͷ
            if (currentTarget == highPoint) goingUp = false;
            else if (currentTarget == lowPoint) goingUp = true;
            currentTarget = goingUp ? highPoint : lowPoint;
        }
    }
}
