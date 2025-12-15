using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LiftTrigger : MonoBehaviour
{
    public Elavetorconrtol platform;   // ��ƽ̨
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Attractor"))
        {
            Debug.Log("1");
            platform.GoUp();
        }
    }

    // �뿪�ͻصײ�ͣ
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Attractor"))
            platform.GoDown();
    }
}
