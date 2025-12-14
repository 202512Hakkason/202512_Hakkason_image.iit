// CubeFeedback.cs (�}�e���A���u�������o�[�W����)
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CubeFeedback : MonoBehaviour
{
    [Header("")]
    // �� �������ɐ؂�ւ���}�e���A�� (Inspector�Őݒ�)
    public Material correctMaterial;

    [Header("")]
    // �� �s�������ɖ߂����̃}�e���A�� (Inspector�Őݒ�)
    public Material defaultMaterial;

    private Renderer cubeRenderer;
    private GameManager gameManager;

    // ���o�t�B�[�h�o�b�N
    private AudioSource audioSource;
    public AudioClip[] scaleClips;

    void Start()
    {
        cubeRenderer = GetComponent<Renderer>();

        if (cubeRenderer == null || defaultMaterial == null)
        {
            Debug.LogError("Rendere");
            enabled = false;
            return;
        }

        audioSource = GetComponent<AudioSource>();

        gameManager = FindObjectOfType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogError("GameManagerが見つかりません。スコア機能が動作しません。");
        }

        // Cube���̂�Rigidbody��Collider���K�v�Ȃ��Ƃ��m�F
        if (GetComponent<Rigidbody>() == null)
        {
            Debug.LogError("C");
        }

        // �J�n���ACube��Renderer��defaultMaterial���ݒ肳��Ă��邱�Ƃ��m�F/�ݒ�
        // (sharedMaterial�̔�r�O�ɁAmaterial��������)
        if (cubeRenderer.sharedMaterial != defaultMaterial)
        {
            cubeRenderer.material = defaultMaterial;
        }
    }

    // ----------------------------------------------------
    // Cube���R���C�_�[�ɓ������Ƃ� (���̐���̂�)
    // ----------------------------------------------------
    void OnTriggerEnter(Collider other)
    {
        BandCollider bandCol = other.GetComponent<BandCollider>();
        if (bandCol != null)
        {
            int enteredBandIndex = bandCol.bandIndex;

            // ���̍Đ��i�w�ɓ������特���o���j
            if (audioSource != null && scaleClips != null && enteredBandIndex < scaleClips.Length)
            {
                // ���ɕʂ̉����Đ����łȂ��ꍇ�̂ݍĐ�
                if (!audioSource.isPlaying)
                {
                    AudioClip clip = scaleClips[enteredBandIndex];
                    if (clip != null)
                    {
                        audioSource.clip = clip;
                        audioSource.Play();
                    }
                }
            }
        }
    }

    // ----------------------------------------------------
    // Cube���R���C�_�[�̒��ɂ���ԁA���t���[�����s (�F�̌p������p)
    // ----------------------------------------------------
    void OnTriggerStay(Collider other)
    {
        BandCollider bandCol = other.GetComponent<BandCollider>();
        if (bandCol != null)
        {
            int enteredBandIndex = bandCol.bandIndex;

            // �����̑w�̃C���f�b�N�X�����A���^�C���Ŏ擾
            int correctBandIndex = bandCol.bandController.ActiveBandIndex;

            // 1. ���𔻒�i�}�e���A����؂�ւ���j
            if (enteredBandIndex == correctBandIndex)
            {
                // �����̏ꍇ: �}�e���A���𐳉�F�ɐ؂�ւ�
                // sharedMaterial�Ŕ�r���Amaterial�ő�����邱�ƂŁA�C���X�y�N�^�[�ݒ肪�㏑�������
                if (cubeRenderer.sharedMaterial != correctMaterial)
                {
                    cubeRenderer.material = correctMaterial;
                }

                if (gameManager != null)
                {
                    float scoreToAdd = gameManager.ScoreRatePerSecond * Time.deltaTime;
                    GameManager.TotalScore += scoreToAdd;
                    
                    Debug.Log($"Score Added! Total: {Mathf.RoundToInt(GameManager.TotalScore)}");
                }
            }
            else
            {
                // ̏ꍇ:}eA̐Fɖ߂
                if (cubeRenderer.sharedMaterial != defaultMaterial)
                {
                    cubeRenderer.material = defaultMaterial;
                }
            }
        }
    }


    // ----------------------------------------------------
    // Cube���R���C�_�[����o���Ƃ� (���ƐF�̃��Z�b�g)
    // ----------------------------------------------------
    void OnTriggerExit(Collider other)
    {
        BandCollider bandCol = other.GetComponent<BandCollider>();
        if (bandCol != null)
        {
            // �R���C�_�[����o����A�}�e���A�������̐F�ɖ߂�
            if (cubeRenderer.sharedMaterial != defaultMaterial)
            {
                cubeRenderer.material = defaultMaterial;
            }

            // �R���C�_�[����o���特���~����
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}