using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// ゲーム開始時のカウントダウンを管理するクラス。
/// カウントダウン終了時に、ゲーム内の時間と、他のコントローラーの処理を開始します。
/// </summary>
public class GameDirector : MonoBehaviour
{
    [Header("UI設定")]
    public TextMeshProUGUI countdownText;

    // 連携するコントローラーの参照
    private BandFlashController bandController;
    private GameSceneTimer sceneTimer;

    void Start()
    {
        // 参照の取得
        bandController = FindObjectOfType<BandFlashController>();
        sceneTimer = FindObjectOfType<GameSceneTimer>();

        if (bandController == null)
        {
            Debug.LogError("BandFlashControllerが見つかりませんでした。");
        }
        if (sceneTimer == null)
        {
            Debug.LogError("GameSceneTimerが見つかりませんでした。");
        }

        // ゲームが始まった瞬間、世界の時間（物理演算やアニメーションなど）を完全に止めます。
        Time.timeScale = 0f;

        // カウントダウン処理（コルーチン）をスタート！
        StartCoroutine(CountdownCoroutine());
    }

    // 時間差で処理を実行するためのコルーチン
    IEnumerator CountdownCoroutine()
    {
        // --- 3, 2, 1 の表示 ---
        countdownText.text = "3";
        yield return new WaitForSecondsRealtime(1.0f);

        countdownText.text = "2";
        yield return new WaitForSecondsRealtime(1.0f);

        countdownText.text = "1";
        yield return new WaitForSecondsRealtime(1.0f);

        // --- START! ---
        countdownText.text = "START!";

        // --------------------------------------------------------------------
        // ★重要: 初期化処理を、時間を動かす直前に実行します
        // --------------------------------------------------------------------
        float startTime = Time.time;
        if (bandController != null)
        {
            bandController.Initialize(); // CSV読み込みと初期設定
        }
        float loadingTime = Time.time - startTime;

        if (sceneTimer != null)
        {
            // GameSceneTimerに計測した初期化時間を渡す（必要であれば）
            // 現状のGameSceneTimerにはその機能がないため、ログのみ
            Debug.Log($"初期化完了。CSV読み込み（初期化）時間: {loadingTime.ToString("F3")}秒");
        }
        // --------------------------------------------------------------------

        // ★ここで時間を動かす！（世界が動き出す）
        Time.timeScale = 1f;

        // STARTの文字を1秒間だけ表示したままにする
        yield return new WaitForSeconds(1.0f);

        // 文字を消す
        countdownText.text = "";
    }
}