using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    int score;        // 獲得した景品のポイントの合計
    int prizeCount;   // 獲得した景品の個数
    int playsLeft;
    Rigidbody pendingPrize; // 出口に落とすために離した、最後の景品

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
    }

    void OnDestroy()
    {
        if (crane != null)
        {
            crane.PlayStarted -= OnPlayStarted;
            crane.PlayEnded -= OnPlayEnded;
            crane.PrizeReleased -= OnPrizeReleased;
        }
        if (goal != null) goal.PrizeObtained -= OnPrizeObtained;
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

    IEnumerator GameOver()
    {
        GameEnding?.Invoke();  // 操作ボタンを、押せない状態にする
        crane.enabled = false; // これ以上、操作できないようにする

        // 最後に離した景品が、出口に入る（または止まる）まで待つ
        // 出口に入ると、景品は削除され、スコアが先に加算される
        float waited = 0f;
        while (pendingPrize != null && waited < maxPrizeWait)
        {
            // 落ち始める前に「止まっている」と誤判定しないよう、最初の 0.5 秒は待つ
            if (waited > 0.5f && pendingPrize.IsSleeping()) break;
            waited += Time.deltaTime;
            yield return null;
        }

        // 結果を出すまでの、少しの間
        yield return new WaitForSeconds(resultDelay);

        resultText.text = $"ゲーム終了\n獲得数: {prizeCount}個\nスコア: {score}点";
        resultPanel.SetActive(true);
        GameEnded?.Invoke();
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
