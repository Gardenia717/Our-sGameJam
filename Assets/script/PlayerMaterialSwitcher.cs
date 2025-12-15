using UnityEngine;

public class PlayerMaterialSwitcher : MonoBehaviour
{
    // �������飬��Inspector�и�ֵ
    public Material[] materials;

    // ��ǰ��������

    // Player����Ⱦ�����֧��SkinnedMeshRenderer��MeshRenderer��
    private int currentIndex = 0;
    private Renderer playerRenderer;

    void Start()
    {
        // ��ȡPlayer�������Ⱦ���
        playerRenderer = GetComponent<Renderer>();

        // ��ʼ������
        if (materials.Length > 0)
        {
            playerRenderer.material = materials[0];
        }
        else
        {
            Debug.LogError("Player��������δ��ֵ��");
        }
    }

    void Update()
    {
        // ����Tab���л�����
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SwitchMaterial1();
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SwitchMaterial2();
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            SwitchMaterial3();
        }

        void SwitchMaterial1()
        {
            playerRenderer.material = new Material(materials[1]);
            Debug.Log($"Player�л������ʣ�{materials[1].name}");
            currentIndex = 1;
        }
        void SwitchMaterial2()
        {
            playerRenderer.material = new Material(materials[0]);
            Debug.Log($"Player�л������ʣ�{materials[0].name}");
            currentIndex = 0;
        }
        void SwitchMaterial3()
        {
            playerRenderer.material = new Material(materials[2]);
            Debug.Log($"Player�л������ʣ�{materials[2].name}");
            currentIndex = 2;
        }
    }
    public int GetCurrentMaterialIndex()
    {
        return currentIndex;
    }
}
