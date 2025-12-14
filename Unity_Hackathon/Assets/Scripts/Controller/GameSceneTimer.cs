using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneTimer : MonoBehaviour
{
    // === Inspectorで設定する項目 ===
    [Header("計測設定")]
    public string nextSceneName = "ResultScene"; // 遷移先のリザルトシーン名
    public float sceneDuration = 20.0f;          // このシーンの目標継続時間（秒）

    // === 時間管理 ===
    private float elapsedTime = 0f; // シーンがロードされてからの経過時間 (Time.deltaTimeで累積)

    void Start()
    {
        // 経過時間をリセット（リセットはStartで行う）
        elapsedTime = 0f;

        // Time.timeScaleが0の間はUpdateが呼ばれても時間が進まないため、
        // 実質的にカウントダウンが完了するまで計測は開始されない。
        Debug.Log($"ゲームシーンの経過時間計測を開始待機中です。目標: {sceneDuration}秒");
    }

    void Update()
    {
        // Time.timeScaleが1f（ゲーム時間が動いている）のときのみ、時間が累積される
        elapsedTime += Time.deltaTime;

        // 経過時間が目標時間を超えたかチェック
        if (elapsedTime >= sceneDuration)
        {
            Debug.Log($"{sceneDuration}秒が経過しました。リザルト画面へ遷移します。");
            GoToResultScene();
        }
    }

    private void GoToResultScene()
    {
        // 遷移前にTime.timeScaleをリセット（重要）
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    // 現在のシーン経過時間を取得するメソッド
    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}