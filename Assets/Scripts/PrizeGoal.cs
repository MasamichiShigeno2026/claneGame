using UnityEngine;

// 景品の出口（Is Trigger の Collider を付けたオブジェクト）に付ける
public class PrizeGoal : MonoBehaviour
{
    [SerializeField] string prizeTag = "Prize";

    // 景品が出口に入ったときに通知する（引数は、その景品のポイント）
    public event System.Action<int> PrizeObtained;

    public int Score { get; private set; }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(prizeTag)) return;

        // Collider が子オブジェクトにあっても、景品全体を対象にする
        GameObject prizeObject = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        // Prize スクリプトがあればそのポイント、なければ 1 点
        Prize prize = prizeObject.GetComponent<Prize>();
        if (prize != null)
        {
            if (prize.Collected) return; // 複数の Collider で、二重に数えない
            prize.Collected = true;
        }
        int points = prize != null ? prize.Points : 1;

        Score += points;
        Debug.Log($"ゲット！ {points}点（合計 {Score}点）");
        PrizeObtained?.Invoke(points);

        Destroy(prizeObject);
    }
}
