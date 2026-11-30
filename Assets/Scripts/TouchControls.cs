using TMPro;
using UnityEngine;

// タッチ操作のボタンを、クレーンの状態に合わせて「押せる／押せない（灰色）」に切り替える
// 横の位置を決めるとき → 右ボタンだけ押せる
// 奥行きの位置を決めるとき → 上ボタンだけ押せる
// それ以外（降下中など）、およびゲーム終了の処理に入ってから → どちらも押せない
public class TouchControls : MonoBehaviour
{
    [SerializeField] CraneController crane;
    [SerializeField] CraneGameManager manager;
    [SerializeField] HoldButton rightButton;       // 横の位置を決めるボタン
    [SerializeField] HoldButton upButton;          // 奥行きの位置を決めるボタン
    [SerializeField] TMP_Text hintText;            // 説明の文字（なくてもよい）
    [SerializeField] bool hideOnDesktop = false;   // タッチ非対応の環境（パソコンなど）では、ボタンを隠す（キーボードだけで遊ばせたいとき）

    const string HintX = "右のボタンで横の位置を決めよう（離すと決定）";
    const string HintZ = "上のボタンで奥の位置を決めよう（離すと決定）";

    bool finished; // ゲームの終了処理に入ったら true（以降は、ずっと押せない状態にする）

    void Start()
    {
        // 初期設定では、すべての環境でボタンを表示する（パソコンや WEB では、マウスでも押せる）
        bool isTouchDevice = Input.touchSupported || Application.isMobilePlatform;

        if (hideOnDesktop && !isTouchDevice)
        {
            gameObject.SetActive(false); // キーボードだけで遊ばせる設定のときは、ボタンを出さない
            return;
        }

        crane.StateChanged += OnStateChanged;
        if (manager != null) manager.GameEnding += OnGameEnding;

        Apply(CraneController.State.MoveX); // 最初は、横の位置を決める状態
    }

    void OnDestroy()
    {
        if (crane != null) crane.StateChanged -= OnStateChanged;
        if (manager != null) manager.GameEnding -= OnGameEnding;
    }

    void OnStateChanged(CraneController.State state)
    {
        if (finished) return; // 終了処理に入った後は、状態が変わっても、押せるようにしない
        Apply(state);
    }

    // 最後のプレイが終わった時点で、両方のボタンを押せない状態にする
    void OnGameEnding()
    {
        finished = true;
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
