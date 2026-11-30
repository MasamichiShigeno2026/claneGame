using UnityEngine;
using UnityEngine.SceneManagement;

// スタート画面（タイトル）のボタンの処理
// 空のオブジェクトに付けて、各ボタンの On Click から、下の public メソッドを呼ぶ
public class TitleMenu : MonoBehaviour
{
    [SerializeField] string gameSceneName = "GameScene"; // 「スタート」で読み込むシーンの名前
    [SerializeField] GameObject quitButton;              // 「終了」ボタン（スマホと WEB では、自動で隠す）
    [SerializeField] GameObject howToPanel;              // 「あそびかた」の画面（なくてもよい）

    void Start()
    {
        if (howToPanel != null) howToPanel.SetActive(false);

        // スマホと WEB では、終了ボタンは動作しない（または置かないのが一般的）ので隠す
        bool canQuit = !Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer;
        if (quitButton != null) quitButton.SetActive(canQuit);
    }

    // 「スタート」ボタン
    public void OnStartButton()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // 「あそびかた」ボタン
    public void ShowHowTo()
    {
        if (howToPanel != null) howToPanel.SetActive(true);
    }

    // 「あそびかた」画面の「閉じる」ボタン
    public void HideHowTo()
    {
        if (howToPanel != null) howToPanel.SetActive(false);
    }

    // 「終了」ボタン
    public void OnQuitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Editor では、Play を止める
#else
        Application.Quit();
#endif
    }
}
