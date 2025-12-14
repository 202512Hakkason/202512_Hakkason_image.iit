// HandVisualizer.cs
// UDPReceiverから受信したy座標データでオブジェクトを動かす
using UnityEngine;

// YTranslaterを利用

public class HandVisualizer : MonoBehaviour
{
	// UDPReceiverの参照（Inspectorでセット）
	public UDPReceiver udpReceiver;

	// ワールドy座標の範囲（例: -3〜3）
	public Vector2 worldYRange = new Vector2(-6f, 6f);
	// x座標は固定値
	public float fixedX = 0f;
	// 補間速度
	public float lerpSpeed = 5f;

	// 目標位置
	private Vector3 targetPosition;

	void Start()
	{
		targetPosition = transform.position;
	}

	void Update()
	{
		// UDPからのy座標データ取得
		// だいたい-0.5〜1.5の範囲で来る想定
		if (udpReceiver == null) return;
		string yStr = udpReceiver.latestYString;
		// データが空なら何もしない
		if (string.IsNullOrEmpty(yStr)) return;

		if (float.TryParse(yStr, out float yNorm))
		{
			// YTranslaterで変換
			float mappedY_reversed = YTranslater.ToMappedYReversed(yNorm);

			// 目標位置更新
            targetPosition = new Vector3(fixedX, mappedY_reversed, transform.position.z);
            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                Time.deltaTime * lerpSpeed
            );

        }
    }
}
