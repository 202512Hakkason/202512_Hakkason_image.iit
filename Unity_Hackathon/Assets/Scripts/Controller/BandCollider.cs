// BandCollider.cs
using UnityEngine;

public class BandCollider : MonoBehaviour
{
    [Header("a")]
    // ���̃R���C�_�[���\���w�̃C���f�b�N�X (0, 1, 2, ...)
    public int bandIndex = 0;

    [Header("b")]
    // BandFlashController���Q�Ƃ��āA���̃R���C�_�[���u�����v���ǂ����𔻒肷��
    public BandFlashController bandController;

    void Start()
    {
        // �O�̂��߃R���C�_�[���g���K�[�ݒ肳��Ă��邱�Ƃ��m�F
        Collider col = GetComponent<Collider>();
        if (col != null && !col.isTrigger)
        {
            col.isTrigger = true;
            Debug.LogWarning($"BandCollider ({gameObject.name}) �c");
        }

        // Renderer�𖳌��ɂ��Č����Ȃ��悤�ɂ���
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.enabled = false;
        }
    }
}