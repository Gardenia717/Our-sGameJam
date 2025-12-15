using UnityEngine;

public class rotateOnCondition : MonoBehaviour
{
    // ָ����תĿ�����壨Ҫ��ת�����壩
    public GameObject menObj;
    // ָ����ת���ģ������壩
    public Transform zhou;
    // ��������ǩ������ʶ��center��������
    public string touchTriggerTag = "touch";
    // Player��������
    public GameObject player;
    // Ŀ����������������ǲ���2��������0��ʼ���Ӧ1�������ʵ�ʵ�����
    public int targetMaterialIndex = 1;
    // ��ת�Ƕ�
    public float rotateAngle = 90f;
    // �Ƿ��Ѵ�����ת
    private bool hasRotated = false;

    private Renderer playerRenderer;

    public Material[] playerMaterials;

    private Animator anim;

    void Start()
    {
        anim = menObj.GetComponent<Animator>();
        // ��ʼ��playerRenderer
        if (player != null)
        {
            playerRenderer = player.GetComponent<Renderer>();
            if (playerRenderer == null)
            {
                Debug.LogError("Player������û��Renderer�����");
            }
        }
        else
        {
            Debug.LogError("Player����δ���䣡");
        }
    }

    // �����봥����
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("��������: " + other.gameObject.name);

        // �ж��Ƿ���center������
        if (other.CompareTag(touchTriggerTag))
        {
            CheckConditionAndRotate();
        }
    }

    // ���������ִ����ת
    private void CheckConditionAndRotate()
    {
        // ����Ҫ������Ƿ��ѳ�ʼ��
        if (playerRenderer == null || menObj == null || zhou == null)
        {
            Debug.LogError("��Ҫ�����δ��ʼ����");
            return;
        }

        // ����Ƿ��Ѿ���ת��
        if (hasRotated)
        {
            Debug.Log("�Ѿ���ת���ˣ�����");
            return;
        }


        // ��������Ƿ���Ч
        if (targetMaterialIndex < 0 || targetMaterialIndex >= playerMaterials.Length)
        {
            Debug.LogError($"�������� {targetMaterialIndex} ������Χ�����ֻ�� {playerMaterials.Length} �����ʡ�");
            return;
        }

        // ��ȡ��ǰ����Ĳ��ʣ������ʣ�
        Material activeMaterial = playerRenderer.material;
        Material targetMaterial = playerMaterials[targetMaterialIndex];

        Debug.Log($"������: ��ǰ����={activeMaterial.name}, Ŀ�����={targetMaterial.name}");

        // �Ƚϲ������ƣ����ɿ��ķ�ʽ��
        if (activeMaterial.name.Replace(" (Instance)", "") == targetMaterial.name.Replace(" (Instance)", ""))
        {
            Debug.Log("����ƥ�䣬ִ����ת");
            anim.SetBool("play", true);

            // ִ����ת����Y����תָ���Ƕ�

            hasRotated = true; // �������ת�������ظ�����

            Debug.Log($"��ת��ɣ���ǰ�Ƕ�: {menObj.transform.eulerAngles}");
        }
        else
        {
            Debug.Log("���ʲ�ƥ�䣬��ִ����ת");
            anim.SetBool("play", false);

        }
    }

    // �뿪������ʱ���ñ�ǣ���ѡ�������ٴδ�����
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(touchTriggerTag))
        {
            Debug.Log("�뿪��������������ת���");
            hasRotated = false;
        }
    }
}
