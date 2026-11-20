using UnityEngine;

// 画面の縦横比が変わっても、筐体の横幅が切れないように、カメラの画角を自動で調整する
// 基準の解像度で見た目を決めたときの、横の映る範囲を保つ
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    [SerializeField] Vector2 referenceResolution = new Vector2(1080f, 2340f); // 基準の解像度

    Camera cam;
    float designVerticalFov; // 基準の縦横比で、見た目を決めたときの縦の画角
    float horizontalFov;     // そのときの横の画角（これを保つ）
    float lastAspect;

    void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam.orthographic) return; // 平行投影のカメラでは、何もしない

        designVerticalFov = cam.fieldOfView;
        float designAspect = referenceResolution.x / referenceResolution.y;
        horizontalFov = 2f * Mathf.Atan(Mathf.Tan(designVerticalFov * Mathf.Deg2Rad * 0.5f) * designAspect) * Mathf.Rad2Deg;

        Apply();
    }

    void Update()
    {
        if (cam.orthographic) return;
        if (!Mathf.Approximately(cam.aspect, lastAspect)) Apply();
    }

    void Apply()
    {
        lastAspect = cam.aspect;

        // 横の画角を保つために必要な、縦の画角
        float fromWidth = 2f * Mathf.Atan(Mathf.Tan(horizontalFov * Mathf.Deg2Rad * 0.5f) / cam.aspect) * Mathf.Rad2Deg;

        // 基準より縦長の画面では fromWidth、横長の画面では基準の縦の画角を使う
        cam.fieldOfView = Mathf.Max(designVerticalFov, fromWidth);
    }
}
