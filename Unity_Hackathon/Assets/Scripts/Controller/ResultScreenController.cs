using UnityEngine;
using TMPro;

/// <summary>
/// リザルト画面でのスコア表示を管理します。
/// </summary>
public class ResultScreenController : MonoBehaviour
{
    // Inspectorで「scores here」と書かれている TextMeshProUGUI を設定
    [Header("UI参照")]
    public TextMeshProUGUI scoreText;

    void Start()
    {
        // UIコンポーネントが設定されているかチェック
        if (scoreText == null)
        {
            Debug.LogError("スコア表示用の TextMeshProUGUI が設定されていません。Inspectorを確認してください。");
            return;
        }

        // 静的変数から最終スコアを取得
        float finalScore = GameManager.TotalScore;

        // スコアを整数に丸めて表示（ゲームで使われている丸め方に合わせる）
        int roundedScore = Mathf.RoundToInt(finalScore);

        // UIにスコアを設定
        scoreText.text = roundedScore.ToString();

        Debug.Log($"リザルト画面: 最終スコア {roundedScore} を表示しました。");

        // オプション: スコア表示の直前の「SCORE」の部分も更新する場合
        // scoreText.text = $"SCORE\n{roundedScore}"; 
    }
}