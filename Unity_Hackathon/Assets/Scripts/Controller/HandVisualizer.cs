// HandVisualizer.cs
// UDPReceiverから受信したy座標データでオブジェクトを動かす
using UnityEngine;

public class HandVisualizer : MonoBehaviour
{
	// UDPReceiverの参照（Inspectorでセット）
	public UDPReceiver udpReceiver;

	// ワールドy座標の範囲（例: -3〜3）
	public Vector2 worldYRange = new Vector2(-3f, 3f);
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
		if (udpReceiver == null) return;
		string yStr = udpReceiver.latestYString;
		if (string.IsNullOrEmpty(yStr)) return;

		if (float.TryParse(yStr, out float yNorm))
		{
			// -0.5to1.5が前提として、それ以外はクランプ
			float clampedY = Mathf.Clamp(yNorm, -0.5f, 1.5f);
			// 0to1 にマッピング
			float normalizedY = Mathf.InverseLerp(-0.5f, 1.5f, clampedY);
			// -6to6にマッピング
			// 壁の大きさが12なので
			float mappedY = Mathf.Lerp(worldYRange.x, worldYRange.y, normalizedY);
			// 反転させる
			float mappedY_reversed = -mappedY;
			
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
