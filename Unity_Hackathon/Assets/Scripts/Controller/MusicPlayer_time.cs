using UnityEngine;

public class MusicPlayer_time : MonoBehaviour
{
    [Header("UDP受信")]
    public UDPReceiver udpReceiver;

    [Header("音声クリップ（下→上）")]
    public AudioClip do_mp3;
    public AudioClip re_mp3;
    public AudioClip mi_mp3;
    public AudioClip fa_mp3;
    public AudioClip so_mp3;
    public AudioClip la_mp3;



    [Header("判定周期（秒）")]
    public float interval = 0.9f;   // 0.9秒ごとに音を鳴らす


    private AudioClip[] clips;
    private AudioSource audioSource;
    private float timer = 0f;

    void Start()
    {
        clips = new AudioClip[]
        {
            do_mp3, re_mp3, mi_mp3, fa_mp3, so_mp3, la_mp3
        };

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (udpReceiver == null) return;

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer -= interval;
            PlayNoteByPosition();
        }
    }

    void PlayNoteByPosition()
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

            // mappedY（-6〜6）を6分割して音 index を決定
            // 1区画の大きさを計算
            Vector2 worldYRange = new Vector2(-6f, 6f);
            float segmentSize = (worldYRange.y - worldYRange.x) / 6f;
            // mappedYからworldYRange.xを引き、どれだけ上にあるかを求め
            // それをsegmentSizeで割ることで、どの区画（0〜5）にいるかを計算
            int noteIndex = Mathf.FloorToInt((mappedY_reversed - worldYRange.x) / segmentSize);
            // 範囲外をクランプ
            noteIndex = Mathf.Clamp(noteIndex, 0, 5);

            audioSource.PlayOneShot(clips[noteIndex]);
        }
    }
}
