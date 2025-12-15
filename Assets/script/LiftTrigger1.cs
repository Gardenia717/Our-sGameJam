using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LiftTrigger1 : MonoBehaviour
{
    public Elavetorconrtol platform1;   // ��ƽ̨
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Star_Up1")
            platform1.GoUp();
    }

    // �뿪�ͻصײ�ͣ
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Star_Up1")
            platform1.GoDown();
    }
}
