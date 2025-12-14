using System.Collections;
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    public TextMeshProUGUI countdownText;

    void Start()
    {
        // ★変更1：ゲーム開始と同時に、世界を止める！
        Time.timeScale = 0f; 

        StartCoroutine(CountdownCoroutine());
    }

    IEnumerator CountdownCoroutine()
    {
        // --- 3 ---
        countdownText.text = "3";
        // ★変更2：全部 Realtime をつける（時間が止まっていても動くようにする）
        yield return new WaitForSecondsRealtime(1.0f);

        // --- 2 ---
        countdownText.text = "2";
        yield return new WaitForSecondsRealtime(1.0f);

        // --- 1 ---
        countdownText.text = "1";
        yield return new WaitForSecondsRealtime(1.0f);

        // --- START! ---
        countdownText.text = "START!";

        // ★変更3：ここで時間を動かす！（世界が動き出す）
        Time.timeScale = 1f;

        // 文字を消すのは、ゲームが動き出した後なので普通のWaitForSecondsでもOK
        // （もちろんRealtimeのままでもOK）
        yield return new WaitForSeconds(1.0f);
        countdownText.text = "";
    }
}