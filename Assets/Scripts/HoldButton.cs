using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 画面のボタンからの入力を、クレーンに渡すための仮想の入力
public static class VirtualInput
{
    static float horizontal;
    static float vertical;

    public static float Horizontal => Normalize(horizontal);
    public static float Vertical => Normalize(vertical);

    static float Normalize(float v)
    {
        return Mathf.Abs(v) < 0.001f ? 0f : Mathf.Clamp(v, -1f, 1f);
    }

    public static void Add(HoldButton.Axis axis, float value)
    {
        if (axis == HoldButton.Axis.Horizontal) horizontal += value;
        else vertical += value;
    }
}

// 押している間だけ、仮想の入力値を出すボタン（Image を付けたオブジェクトに付ける）
// 例：右ボタン = Horizontal / 1、上ボタン = Vertical / 1
// 押せない状態（Interactable がオフ）のときは、灰色の画像になり、押しても反応しない
public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Axis { Horizontal, Vertical }

    [SerializeField] Axis axis = Axis.Horizontal;
    [SerializeField] float value = 1f;            // 押している間の入力値

    [Header("見た目")]
    [SerializeField] Image image;                 // ボタンの画像（未設定なら、このオブジェクトの Image を使う）
    [SerializeField] Sprite pressedSprite;        // 押している間の画像（押していないときの画像は、Image に設定したもの）
    [SerializeField] Sprite disabledSprite;       // 押せないときの画像（灰色）
    [SerializeField] float pressedScale = 1f;     // 押している間の大きさ（Pressed Sprite を設定しない場合は 0.92 になる）
    [SerializeField] Color disabledColor = new Color(0.6f, 0.6f, 0.6f, 1f); // Disabled Sprite がない場合の色

    Sprite normalSprite;
    Color normalColor = Color.white;
    bool initialized;
    bool pressed;
    bool interactable = true;

    public bool Interactable => interactable;

    void Awake()
    {
        Init();
    }

    void OnEnable()
    {
        Refresh();
    }

    void Init()
    {
        if (initialized) return;
        initialized = true;

        if (image == null) image = GetComponent<Image>();
        if (image != null)
        {
            normalSprite = image.sprite;
            normalColor = image.color;
        }
    }

    // 押せる／押せないを切り替える
    public void SetInteractable(bool on)
    {
        Init();
        if (interactable == on) return;

        interactable = on;
        if (!on) Release(); // 押している途中で押せなくなったら、離したことにする
        Refresh();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!interactable || pressed) return;

        pressed = true;
        VirtualInput.Add(axis, value);
        Refresh();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Release();
    }

    // ボタンが非表示になったときも、離したことにする
    void OnDisable()
    {
        Release();
    }

    void Release()
    {
        if (!pressed) return;

        pressed = false;
        VirtualInput.Add(axis, -value);
        Refresh();
    }

    // 今の状態（押せない／押している／通常）に合わせて、見た目を変える
    void Refresh()
    {
        Init();

        if (!interactable)
        {
            transform.localScale = Vector3.one;
            if (image == null) return;

            if (disabledSprite != null)
            {
                image.sprite = disabledSprite;
                image.color = normalColor;
            }
            else
            {
                image.sprite = normalSprite;
                image.color = disabledColor;
            }
            return;
        }

        if (image != null) image.color = normalColor;

        if (image != null && pressedSprite != null)
        {
            image.sprite = pressed ? pressedSprite : normalSprite;
            transform.localScale = Vector3.one * (pressed ? pressedScale : 1f);
        }
        else
        {
            if (image != null) image.sprite = normalSprite;
            transform.localScale = Vector3.one * (pressed ? 0.92f : 1f);
        }
    }
}
