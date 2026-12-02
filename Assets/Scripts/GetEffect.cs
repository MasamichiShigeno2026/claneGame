using System.Collections;
using UnityEngine;

// 景品をゲットしたときに、ネオン管の光と、ライトの明るさを、何度か点滅させる
// 空のオブジェクトに付けて、Goal、ネオン管、ライトを設定する
public class GetEffect : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] PrizeGoal goal;
    [SerializeField] Renderer[] neonRenderers;   // ネオン管（Material：CabinetNeon を使っている Mesh Renderer）
    [SerializeField] Light cabinetLight;         // CabinetLight

    [Header("ネオン管（Emission の Intensity）")]
    [SerializeField] float neonBaseIntensity = 3.5f;  // 元の値（Material に設定している値）
    [SerializeField] float neonPeakIntensity = 8f;    // 光らせたときの値

    [Header("ライト（Intensity）")]
    [SerializeField] float lightBaseIntensity = 200f;   // 元の値（Light に設定している値）
    [SerializeField] float lightPeakIntensity = 2000f;  // 光らせたときの値

    [Header("点滅")]
    [SerializeField] int flashCount = 3;      // 点滅の回数
    [SerializeField] float onTime = 0.12f;    // 明るい状態を保つ時間（秒）
    [SerializeField] float offTime = 0.12f;   // 元の状態に戻している時間（秒）

    static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    Material[] materials;     // ネオン管の Material（コピー）
    Color[] baseColors;       // 元の Emission の色
    float neonPeakFactor;     // 光らせたときの、元の何倍か
    float lightBaseRaw;       // ライトの、元の Intensity
    float lightPeakFactor;
    Coroutine running;

    void Start()
    {
        // Material はコピー（インスタンス）して使う。元の Material ファイルは、変更しない
        int count = neonRenderers != null ? neonRenderers.Length : 0;
        materials = new Material[count];
        baseColors = new Color[count];
        for (int i = 0; i < count; i++)
        {
            if (neonRenderers[i] == null) continue;
            materials[i] = neonRenderers[i].material;
            baseColors[i] = materials[i].GetColor(EmissionColorId);
        }

        // HDR カラーの Intensity は、露出の段数（1 増えるごとに 2 倍）なので、差の分だけ 2 の累乗で掛ける
        neonPeakFactor = Mathf.Pow(2f, neonPeakIntensity - neonBaseIntensity);

        // ライトは、倍率で計算する（元の値に、ピークの値 ÷ 元の値 を掛ける）
        if (cabinetLight != null) lightBaseRaw = cabinetLight.intensity;
        lightPeakFactor = lightBaseIntensity > 0f ? lightPeakIntensity / lightBaseIntensity : 1f;

        if (goal != null) goal.PrizeObtained += OnPrizeObtained;
    }

    void OnDestroy()
    {
        if (goal != null) goal.PrizeObtained -= OnPrizeObtained;

        // 作ったコピーを、片付ける
        if (materials != null)
        {
            foreach (Material m in materials)
                if (m != null) Destroy(m);
        }
    }

    // 途中で止まったときも、元の明るさに戻す
    void OnDisable()
    {
        Apply(false);
        running = null;
    }

    void OnPrizeObtained(int points)
    {
        // 点滅の途中で、次の景品を獲得したら、最初からやり直す
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        for (int i = 0; i < flashCount; i++)
        {
            Apply(true);
            yield return new WaitForSeconds(onTime);

            Apply(false);
            yield return new WaitForSeconds(offTime);
        }

        running = null;
    }

    // peak = true で光らせた状態、false で元の状態にする
    void Apply(bool peak)
    {
        if (materials != null)
        {
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == null) continue;

                Color c = baseColors[i] * (peak ? neonPeakFactor : 1f);
                c.a = baseColors[i].a;
                materials[i].SetColor(EmissionColorId, c);
            }
        }

        if (cabinetLight != null)
            cabinetLight.intensity = lightBaseRaw * (peak ? lightPeakFactor : 1f);
    }
}
