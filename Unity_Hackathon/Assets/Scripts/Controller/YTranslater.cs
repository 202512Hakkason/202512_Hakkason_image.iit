using UnityEngine;

/// <summary>
/// yNorm（-0.5〜1.5）→ワールド座標（例：-6〜6）→反転 への変換を共通化するユーティリティ
/// </summary>
public static class YTranslater
{
    // 可動y座標範囲
    public static Vector2 worldYRange = new Vector2(-6f, 6f);
	/// <summary>
	/// yNorm（-0.5〜1.5）をワールド座標範囲にマッピングし、反転値を返す
	/// </summary>
	/// <param name="yNorm">UDPで受信したy座標（-0.5〜1.5想定）</param>
	/// <param name="worldYRange">ワールド座標範囲（例：-6〜6）</param>
	/// <returns>反転後のワールド座標値</returns>
	public static float ToMappedYReversed(float yNorm)
	{
        // -0.5to1.5が前提として、それ以外はクランプ
		float clampedY = Mathf.Clamp(yNorm, -0.5f, 1.5f);
        // 0to1 にマッピング
		float normalizedY = Mathf.InverseLerp(-0.5f, 1.5f, clampedY);
        // -6to6にマッピング
        // 壁の大きさが12なので
		float mappedY = Mathf.Lerp(worldYRange.x, worldYRange.y, normalizedY);
        // 反転させる
		return -mappedY;
	}
}
