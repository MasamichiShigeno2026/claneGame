using UnityEngine;

// BGM と効果音を、ゲームの出来事に合わせて再生する
// AudioSource は自動で作るので、Inspector では AudioClip を設定するだけでよい
// （設定しなかった項目は、音が鳴らないだけで、エラーにはならない）
public class CraneAudio : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] CraneController crane;
    [SerializeField] PrizeGoal goal;
    [SerializeField] CraneGameManager manager;

    [Header("BGM")]
    [SerializeField] AudioClip bgm;
    [Range(0f, 1f)]
    [SerializeField] float bgmVolume = 0.4f;

    [Header("効果音")]
    [SerializeField] AudioClip moveLoop;     // クレーンが動いている間、ループして鳴る音
    [SerializeField] AudioClip armOpen;      // アームが開く
    [SerializeField] AudioClip armClose;     // アームが閉じる
    [SerializeField] AudioClip grabSuccess;  // 景品をつかんだ
    [SerializeField] AudioClip grabMiss;     // 何もつかめなかった
    [SerializeField] AudioClip prizeSlip;    // 運んでいる途中で、景品が落ちた
    [SerializeField] AudioClip prizeGet;     // 景品を獲得した
    [SerializeField] AudioClip gameOver;     // ゲーム終了

    [Header("音量")]
    [Range(0f, 1f)]
    [SerializeField] float seVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] float moveVolume = 0.5f;

    AudioSource bgmSource;
    AudioSource seSource;
    AudioSource moveSource;

    void Start()
    {
        bgmSource = CreateSource(loop: true);
        seSource = CreateSource(loop: false);
        moveSource = CreateSource(loop: true);

        bgmSource.clip = bgm;
        bgmSource.volume = bgmVolume;
        moveSource.clip = moveLoop;
        moveSource.volume = moveVolume;

        if (bgm != null) bgmSource.Play();

        crane.StateChanged += OnStateChanged;
        crane.PrizeGrabbed += OnPrizeGrabbed;
        crane.PrizeMissed += OnPrizeMissed;
        crane.PrizeSlipped += OnPrizeSlipped;
        goal.PrizeObtained += OnPrizeObtained;
        if (manager != null) manager.GameEnded += OnGameEnded;
    }

    void OnDestroy()
    {
        if (crane != null)
        {
            crane.StateChanged -= OnStateChanged;
            crane.PrizeGrabbed -= OnPrizeGrabbed;
            crane.PrizeMissed -= OnPrizeMissed;
            crane.PrizeSlipped -= OnPrizeSlipped;
        }
        if (goal != null) goal.PrizeObtained -= OnPrizeObtained;
        if (manager != null) manager.GameEnded -= OnGameEnded;
    }

    // 移動中の音は、動いている間だけ鳴らす
    void Update()
    {
        if (moveSource.clip == null) return;

        bool moving = crane.enabled && crane.IsMoving;

        if (moving && !moveSource.isPlaying) moveSource.Play();
        else if (!moving && moveSource.isPlaying) moveSource.Stop();
    }

    // 状態が変わったときの効果音
    void OnStateChanged(CraneController.State state)
    {
        switch (state)
        {
            case CraneController.State.Down:    PlaySE(armOpen);  break; // 降下しながら開く
            case CraneController.State.Grab:    PlaySE(armClose); break; // 閉じてつかむ
            case CraneController.State.Release: PlaySE(armOpen);  break; // 開いて離す
            case CraneController.State.Close:   PlaySE(armClose); break; // 閉じて元に戻る
        }
    }

    void OnPrizeGrabbed() { PlaySE(grabSuccess); }
    void OnPrizeMissed()  { PlaySE(grabMiss); }
    void OnPrizeSlipped() { PlaySE(prizeSlip); }
    void OnPrizeObtained(int points) { PlaySE(prizeGet); }

    void OnGameEnded()
    {
        bgmSource.Stop();
        PlaySE(gameOver);
    }

    void PlaySE(AudioClip clip)
    {
        if (clip != null) seSource.PlayOneShot(clip, seVolume);
    }

    AudioSource CreateSource(bool loop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f; // 2D サウンド（距離で小さくならない）
        return source;
    }
}
