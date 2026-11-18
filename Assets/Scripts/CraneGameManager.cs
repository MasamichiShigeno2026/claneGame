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
    [SerializeField] float resultDelay = 2f;    // 最後のプレイの後、景品が落ちるのを待つ時間（秒）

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

    // 結果の画面が出たときに通知する（効果音などに使う）
    public event System.Action GameEnded;

    void Start()
    {
        playsLeft = maxPlays;
        resultPanel.SetActive(false);
        UpdateUI();

        crane.PlayStarted += OnPlayStarted;
        crane.PlayEnded += OnPlayEnded;
        goal.PrizeObtained += OnPrizeObtained;
    }

    void OnDestroy()
    {
        if (crane != null)
        {
            crane.PlayStarted -= OnPlayStarted;
            crane.PlayEnded -= OnPlayEnded;
        }
        if (goal != null) goal.PrizeObtained -= OnPrizeObtained;
    }

    // 降下が始まったら、1プレイを消費する
    void OnPlayStarted()
    {
        playsLeft = Mathf.Max(0, playsLeft - 1);
        UpdateUI();
    }

    // 1プレイが終わったとき、回数が残っていなければゲーム終了
    void OnPlayEnded()
    {
        if (playsLeft <= 0)
            StartCoroutine(GameOver());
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
        crane.enabled = false; // これ以上、操作できないようにする

        // 最後に離した景品が、出口に落ちるのを待つ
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
