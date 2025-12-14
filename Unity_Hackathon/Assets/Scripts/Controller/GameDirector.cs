using System.Collections;
using UnityEngine;
using TMPro; // TextMeshPro（UIの文字）を操るために必要

/// <summary>
/// ゲーム開始時のカウントダウンを管理するクラス。
/// カウントダウン中はゲーム内時間を止めて、操作できないようにしています。
/// </summary>
public class GameDirector : MonoBehaviour
{
    [Header("UI設定")] // Inspectorで見出しをつける
    // ★ここにHierarchyの「CountdownText」をドラッグ＆ドロップして紐付ける！
    public TextMeshProUGUI countdownText;

    void Start()
    {
        // ゲームが始まった瞬間、世界の時間（物理演算やアニメーションなど）を完全に止めます。
        // これにより、カウントダウン中に敵やボールが勝手に動くのを防ぎます。
        Time.timeScale = 0f; 

        // カウントダウン処理（コルーチン）をスタート！
        StartCoroutine(CountdownCoroutine());
    }

    // 時間差で処理を実行するためのコルーチン
    IEnumerator CountdownCoroutine()
    {
        // --- 3 ---
        countdownText.text = "3";
        // ★重要：Time.timeScale = 0 の時は、普通の WaitForSeconds だと永久に止まってしまいます。
        // 必ず「WaitForSecondsRealtime」（現実世界での1秒）を使います。
        yield return new WaitForSecondsRealtime(1.0f);

        // --- 2 ---
        countdownText.text = "2";
        yield return new WaitForSecondsRealtime(1.0f);

        // --- 1 ---
        countdownText.text = "1";
        yield return new WaitForSecondsRealtime(1.0f);

        // --- START! ---
        countdownText.text = "START!";

        // ★ここで時間を動かす！（世界が動き出す）
        // これ以降、物理演算やUpdate関数などが正常に動き始めます。
        Time.timeScale = 1f;

        // STARTの文字を1秒間だけ表示したままにする
        // （ここは時間が動き出した後なので、普通の WaitForSeconds でも動きます）
        yield return new WaitForSeconds(1.0f);
        
        // 文字を消す
        countdownText.text = "";
    }
}