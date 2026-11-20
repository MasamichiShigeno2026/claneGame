using TMPro;
using UnityEngine;

// タッチ操作のボタンを、クレーンの状態に合わせて「押せる／押せない（灰色）」に切り替える
// 横の位置を決めるとき → 右ボタンだけ押せる
// 奥行きの位置を決めるとき → 上ボタンだけ押せる
// それ以外（降下中など） → どちらも押せない
public class TouchControls : MonoBehaviour
{
    [SerializeField] CraneController crane;
    [SerializeField] CraneGameManager manager;
    [SerializeField] HoldButton rightButton;       // 横の位置を決めるボタン
    [SerializeField] HoldButton upButton;          // 奥行きの位置を決めるボタン
    [SerializeField] TMP_Text hintText;            // 説明の文字（なくてもよい）
    [SerializeField] bool showOnDesktop = false;   // パソコンや Editor でも表示する（動作確認用）

    const string HintX = "右のボタンで横の位置を決めよう（離すと決定）";
    const string HintZ = "上のボタンで奥の位置を決めよう（離すと決定）";

    void Start()
    {
        bool useTouch = showOnDesktop || Input.touchSupported || Application.isMobilePlatform;

        if (!useTouch)
        {
            gameObject.SetActive(false); // キーボードで遊ぶ環境では、ボタンを出さない
            return;
        }

        crane.StateChanged += OnStateChanged;
        if (manager != null) manager.GameEnded += OnGameEnded;

        Apply(CraneController.State.MoveX); // 最初は、横の位置を決める状態
    }

    void OnDestroy()
    {
        if (crane != null) crane.StateChanged -= OnStateChanged;
        if (manager != null) manager.GameEnded -= OnGameEnded;
    }

    void OnStateChanged(CraneController.State state)
    {
        Apply(state);
    }

    void OnGameEnded()
    {
        SetButtons(false, false, "");
    }

    void Apply(CraneController.State state)
    {
        bool xPhase = state == CraneController.State.MoveX;
        bool zPhase = state == CraneController.State.MoveZ;

        SetButtons(xPhase, zPhase, xPhase ? HintX : (zPhase ? HintZ : ""));
    }

    void SetButtons(bool rightOn, bool upOn, string hint)
    {
        if (rightButton != null) rightButton.SetInteractable(rightOn);
        if (upButton != null) upButton.SetInteractable(upOn);
        if (hintText != null) hintText.text = hint;
    }
}
