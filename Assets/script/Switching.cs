using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialSwitch : MonoBehaviour
{
    public Material material = null;
    public GameObject cube = null;

    // Update方法每帧检测输入
    void Update()
    {
        // 检测Tab键按下（GetKeyDown确保只触发一次）
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            OnTabPressed(); // 调用材质切换逻辑
        }
    }

    // 材质切换核心逻辑
    void OnTabPressed()
    {
        // 空引用检查，避免报错
        if (cube == null)
        {
            Debug.LogError("Cube对象未指定！");
            return;
        }

        var meshRenderer = cube.GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            Debug.LogError("Cube对象缺少MeshRenderer组件！");
            return;
        }

        if (material == null)
        {
            Debug.LogError("目标材质未指定！");
            return;
        }

        // 赋值材质（若需独立实例，改用meshRenderer.material = material）
        meshRenderer.sharedMaterial = material;
        Debug.Log("Tab键触发材质切换成功！");
    }
}