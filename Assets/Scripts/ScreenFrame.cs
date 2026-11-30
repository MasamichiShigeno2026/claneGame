using UnityEngine;
using UnityEngine.UI;

// 画面の形が違っても、縦長の枠（ゲーム画面）に収めて表示する
// ・画面が枠より横長のとき（パソコンや WEB の横長ウィンドウなど）は、左右に黒帯を出す
// ・3D のカメラ、UI の枠（Frame）、Canvas の拡大縮小を、同じ枠に合わせる
// 空のオブジェクトに付けて、スタート画面とゲームの両方のシーンに置く
public class ScreenFrame : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] Camera gameCamera;            // 3D を映すカメラ（未設定なら Main Camera）
    [SerializeField] RectTransform frame;          // UI を収める枠（Canvas 直下の、空の UI オブジェクト）
    [SerializeField] CanvasScaler canvasScaler;    // Canvas の Canvas Scaler

    [Header("設定")]
    [SerializeField] Vector2 referenceResolution = new Vector2(1080f, 2340f); // 基準の解像度
    [SerializeField] float maxAspect = 9f / 16f;   // 枠の最大の縦横比（幅 ÷ 高さ）。これより横長の画面では、黒帯を出す
    [SerializeField] Color barColor = Color.black; // 黒帯の色

    int lastWidth;
    int lastHeight;

    void Awake()
    {
        if (gameCamera == null) gameCamera = Camera.main;

        CreateBackgroundCamera();
        Apply();
    }

    void Update()
    {
        // ウィンドウの大きさや、全画面の切り替えで、画面の大きさが変わったとき
        if (Screen.width != lastWidth || Screen.height != lastHeight) Apply();
    }

    // 黒帯の部分を塗りつぶすための、背景用のカメラを作る
    void CreateBackgroundCamera()
    {
        if (gameCamera == null) return;

        GameObject go = new GameObject("BackgroundCamera");
        go.transform.SetParent(transform, false);

        Camera bg = go.AddComponent<Camera>();
        bg.clearFlags = CameraClearFlags.SolidColor;
        bg.backgroundColor = barColor;
        bg.cullingMask = 0;                    // 何も描かず、塗りつぶしだけを行う
        bg.depth = gameCamera.depth - 1f;      // 3D のカメラより先に描く
    }

    void Apply()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        if (lastWidth <= 0 || lastHeight <= 0) return;

        float screenAspect = (float)lastWidth / lastHeight;

        // 枠の縦横比。画面が枠より横長なら、枠の形で止める
        float frameAspect = Mathf.Min(screenAspect, maxAspect);
        float widthRatio = frameAspect / screenAspect; // 画面の幅のうち、枠が占める割合（1 以下）
        float x = (1f - widthRatio) * 0.5f;            // 左の黒帯の幅の割合

        // 3D のカメラを、枠の範囲だけに映す
        if (gameCamera != null) gameCamera.rect = new Rect(x, 0f, widthRatio, 1f);

        // UI の枠を、同じ範囲にする
        if (frame != null)
        {
            frame.anchorMin = new Vector2(x, 0f);
            frame.anchorMax = new Vector2(x + widthRatio, 1f);
            frame.offsetMin = Vector2.zero;
            frame.offsetMax = Vector2.zero;
        }

        // Canvas の拡大縮小：基準の範囲が、画面に全部収まるように、幅か高さのどちらかに合わせる
        if (canvasScaler != null)
        {
            float referenceAspect = referenceResolution.x / referenceResolution.y;
            canvasScaler.matchWidthOrHeight = screenAspect > referenceAspect ? 1f : 0f;
        }
    }
}
