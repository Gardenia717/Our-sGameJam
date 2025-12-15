using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class die : MonoBehaviour
{
    public GameObject menuCanvas;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("touch"))
            menuCanvas.SetActive(true);
    }
}
