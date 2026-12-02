using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 獲得数とスコア、残りプレイ回数を管理し、UI に表示する。回数が尽きたらゲームを終了する
public class CraneGameManager : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] CraneController crane;
    [SerializeField] PrizeGoal goal;

    [Header("ルール")]
    [SerializeField] int maxPlays = 5;          // プレイできる回数
    [SerializeField] float maxPrizeWait = 10f;  // 最後に離した景品が、落ちて止まるのを待つ時間の上限（秒）
    [SerializeField] float resultDelay = 1f;    // 景品が落ちた後、結果の画面を出すまでの間（秒）

    [Header("シーン")]
    [SerializeField] string titleSceneName = "TitleScene"; // 「タイトルへ」で読み込むシーンの名前

    [Header("UI")]
    [SerializeField] TMP_Text scoreText;        // スコア
    [SerializeField] TMP_Text playsText;        // 残りプレイ回数
    [SerializeField] GameObject resultPanel;    // 結果の画面
    [SerializeField] TMP_Text resultText;       // 結果の文章
    [SerializeField] Transform prizeListRoot;   // 獲得した景品の画像を並べる場所（なくてもよい）
    [SerializeField] float iconSize = 160f;     // 景品の画像の大きさ

    int score;        // 獲得した景品のポイントの合計
    int prizeCount;   // 獲得した景品の個数
    int playsLeft;
    Rigidbody pendingPrize; // 出口に落とすために離した、最後の景品
    readonly List<Sprite> collectedIcons = new List<Sprite>(); // 獲得した景品の画像

    // 結果の画面が出たときに通知する（効果音などに使う）
    public event System.Action GameEnded;

    // 最後のプレイが終わり、ゲームの終了処理に入ったときに通知する（操作ボタンを押せなくするなどに使う）
    public event System.Action GameEnding;

    void Start()
    {
        playsLeft = maxPlays;
        resultPanel.SetActive(false);
        UpdateUI();

        crane.PlayStarted += OnPlayStarted;
        crane.PlayEnded += OnPlayEnded;
        crane.PrizeReleased += OnPrizeReleased;
        goal.PrizeObtained += OnPrizeObtained;
        goal.PrizeCollected += OnPrizeCollected;
    }

    void OnDestroy()
    {
        if (crane != null)
        {
            crane.PlayStarted -= OnPlayStarted;
            crane.PlayEnded -= OnPlayEnded;
            crane.PrizeReleased -= OnPrizeReleased;
        }
        if (goal != null)
        {
            goal.PrizeObtained -= OnPrizeObtained;
            goal.PrizeCollected -= OnPrizeCollected;
        }
    }

    // 降下が始まったら、1プレイを消費する
    void OnPlayStarted()
    {
        playsLeft = Mathf.Max(0, playsLeft - 1);
        pendingPrize = null;
        UpdateUI();
    }

    // 1プレイが終わったとき、回数が残っていなければゲーム終了
    void OnPlayEnded()
    {
        if (playsLeft <= 0)
            StartCoroutine(GameOver());
    }

    // 出口に落とす景品を、記録する
    void OnPrizeReleased(Rigidbody prize)
    {
        pendingPrize = prize;
    }

    // 景品が出口に入ったら、そのポイントを加算する
    void OnPrizeObtained(int points)
    {
        prizeCount++;
        score += points;
        UpdateUI();
    }

    // 獲得した景品の画像を、記録する
    void OnPrizeCollected(Prize prize)
    {
        if (prize != null && prize.Icon != null) collectedIcons.Add(prize.Icon);
    }

    IEnumerator GameOver()
    {
        GameEnding?.Invoke();  // 操作ボタンを、押せない状態にする
        crane.enabled = false; // これ以上、操作できないようにする

        // 最後に離した景品が、出口に入る（または止まる）まで待つ
        // 出口に入った景品は、そのときにスコアが加算される（景品は、出口に残る）
        Prize pendingInfo = pendingPrize != null ? pendingPrize.GetComponent<Prize>() : null;
        float waited = 0f;
        while (pendingPrize != null && waited < maxPrizeWait)
        {
            if (pendingInfo != null && pendingInfo.Collected) break; // 出口に入った（数え済み）
            // 落ち始める前に「止まっている」と誤判定しないよう、最初の 0.5 秒は待つ
            if (waited > 0.5f && pendingPrize.IsSleeping()) break;
            waited += Time.deltaTime;
            yield return null;
        }

        // 結果を出すまでの、少しの間
        yield return new WaitForSeconds(resultDelay);

        resultText.text = $"ゲーム終了\n獲得数: {prizeCount}個\nスコア: {score}点";
        ShowCollectedPrizes();
        resultPanel.SetActive(true);
        GameEnded?.Invoke();
    }

    // 獲得した景品の画像を、結果の画面に並べる
    void ShowCollectedPrizes()
    {
        if (prizeListRoot == null) return;

        // 念のため、前の表示を消す
        for (int i = prizeListRoot.childCount - 1; i >= 0; i--)
            Destroy(prizeListRoot.GetChild(i).gameObject);

        foreach (Sprite icon in collectedIcons)
        {
            GameObject go = new GameObject("PrizeIcon", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(prizeListRoot, false);

            RectTransform rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(iconSize, iconSize);

            Image image = go.GetComponent<Image>();
            image.sprite = icon;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        // 1つも獲得していないときは、並べる場所ごと隠す
        prizeListRoot.gameObject.SetActive(collectedIcons.Count > 0);
    }

    void UpdateUI()
    {
        scoreText.text = $"スコア: {score}";
        playsText.text = $"残り: {playsLeft}回";
    }

    // 「もう一度」ボタンから呼ぶ。シーンを読み込み直して、最初からやり直す
    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // 「タイトルへ」ボタンから呼ぶ。スタート画面に戻る
    public void ReturnToTitle()
    {
        SceneManager.LoadScene(titleSceneName);
    }
}
