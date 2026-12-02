using UnityEngine;

// 景品の種類ごとの設定
// 景品の Prefab のうち、Rigidbody が付いているルートのオブジェクトに付ける
public class Prize : MonoBehaviour
{
    [SerializeField] string prizeName = "景品";
    [SerializeField] int points = 1;   // 獲得したときのポイント
    [SerializeField] Sprite icon;      // 結果の画面に並べる画像

    public string PrizeName => prizeName;
    public int Points => points;
    public Sprite Icon => icon;

    // 出口で二重に数えないためのフラグ
    public bool Collected { get; set; }
}
