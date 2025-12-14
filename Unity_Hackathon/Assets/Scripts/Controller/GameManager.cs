// GameManager.cs (スコア管理用)
using UnityEngine;
public class GameManager : MonoBehaviour
{
    // staticにすることで、どこからでも簡単にスコアを更新できます
    
    public static float TotalScore = 0f; 
    
    
    
    // 1秒あたりの加点レートをInspectorで設定可能にする
    public float ScoreRatePerSecond = 10f; 
    
    // ... (他のゲーム管理ロジック)
}