using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public class BandFlashController : MonoBehaviour
{
    // === 外部参照可能 ===
    [NonSerialized]
    public int ActiveBandIndex = -1; // 現在光っている層のインデックス (-1は非アクティブを示す)

    // === Inspectorで設定する項目 ===
    [Header("連携")]
    public Renderer targetRenderer; // QuadにアタッチされているRendererをInspectorで設定する

    [Header("設定")]
    public TextAsset csvFile; // CSVファイルをInspectorにドラッグ&ドロップ
    public int bandCount = 6;
    public float flashInterval = 0.3f; // CSVの次の数字を読み込む間隔（秒）

    // === 内部変数 ===
    private List<int> bandData;
    private int dataIndex = 0;

    // ★修正: 絶対時刻ではなく、前回のフラッシュからの経過時間を計測する
    private float timeSinceLastFlash = 0f;

    private bool isInitialized = false;
    private Material runtimeMaterialInstance;

    void Start()
    {
        // Start() は Initialize() が呼ばれるまでの待機状態として扱う
        if (!isInitialized)
        {
            // GameDirectorからの呼び出しがない場合でも、自立してInitializeを実行できるようにする
            // （ただし、この場合Time.timeScaleの影響を強く受ける）
            // Initialize(); 
        }
    }

    // GameDirectorから呼び出され、初期化とCSV読み込みを行うパブリックメソッド
    public void Initialize()
    {
        if (isInitialized) return;

        // 1. レンダラーのチェックとマテリアルインスタンスの取得
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
            // ... (エラーチェックは省略) ...
        }
        runtimeMaterialInstance = targetRenderer.material;
        if (runtimeMaterialInstance == null)
        {
            Debug.LogError("Rendererからマテリアルインスタンスを取得できませんでした。");
            enabled = false;
            return;
        }

        // 2. CSVデータの読み込みとパースを実行
        LoadCSVData();

        if (bandData == null || bandData.Count == 0)
        {
            Debug.LogError("CSVデータが見つからないか、読み込めませんでした。");
            enabled = false;
            return;
        }

        // 3. Shaderの初期設定
        runtimeMaterialInstance.SetFloat("_BandCount", (float)bandCount);
        runtimeMaterialInstance.SetFloat("_ColorDuration", flashInterval);

        // シーン開始時、マテリアルに光を消すための初期値を確実に設定する
        runtimeMaterialInstance.SetFloat("_ActiveBandIndex", -1f);
        runtimeMaterialInstance.SetFloat("_ColorStartTime", -100f);

        // 初回実行のための時間変数をリセット
        timeSinceLastFlash = 0f;
        isInitialized = true;
    }


    private void LoadCSVData()
    {
        if (csvFile == null)
        {
            Debug.LogError("CSVファイル (TextAsset) が設定されていません。");
            bandData = new List<int>();
            return;
        }

        string text = csvFile.text;
        string[] values = text.Split(new char[] { ',', '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries);

        bandData = values.Select(val =>
        {
            if (int.TryParse(val, out int index)) return index;
            return -1;
        }).Where(index => index >= 0)
          .ToList();
    }

    void Update()
    {
        // 初期化が完了していない場合は処理しない
        if (!isInitialized) return;

        // ★修正: Time.deltaTimeを累積 (Time.timeScale=0fならdeltaTime=0で停止)
        timeSinceLastFlash += Time.deltaTime;

        // 1. 次のフラッシュ時刻が来ているか（累積時間が間隔を超えたか）をチェック
        if (timeSinceLastFlash >= flashInterval && bandData.Count > 0)
        {
            // データインデックスがリストの範囲外にならないように調整（ループ処理）
            if (dataIndex >= bandData.Count)
            {
                dataIndex = 0; // データが最後まで行ったら最初に戻る (ループ)
            }

            int csvValue = bandData[dataIndex];
            float activeBandIndexFloat;
            float colorStartTime;

            // 2. CSVの値に応じてシェーダーに送るインデックスを決定
            if (csvValue == 0)
            {
                ActiveBandIndex = -1;
                activeBandIndexFloat = -1;
                colorStartTime = -100f;
            }
            else // CSV値が 1〜6 の場合
            {
                int targetIndex = csvValue - 1;

                if (targetIndex >= 0 && targetIndex < bandCount)
                {
                    ActiveBandIndex = targetIndex;
                    activeBandIndexFloat = (float)targetIndex;
                    colorStartTime = Time.time; // 実時間 (ゲーム開始からの経過時間) はそのまま利用
                }
                else
                {
                    Debug.LogWarning($"CSV値 {csvValue} が設定された bandCount {bandCount} の範囲外です。スキップします。");
                    ActiveBandIndex = -1;
                    activeBandIndexFloat = -1;
                    colorStartTime = -100f;
                }
            }

            // 3. Shaderに新しい点灯情報を送る
            runtimeMaterialInstance.SetFloat("_ActiveBandIndex", activeBandIndexFloat);
            runtimeMaterialInstance.SetFloat("_ColorStartTime", colorStartTime);

            // 4. 次の処理のためのインデックスと時間を更新
            dataIndex++;
            // 【修正点】累積時間をリセットし、間隔を超えた分を次回に持ち越す
            timeSinceLastFlash -= flashInterval;
        }
    }
}