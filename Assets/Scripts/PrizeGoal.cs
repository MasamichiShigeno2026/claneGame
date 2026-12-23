using System.Collections.Generic;
using UnityEngine;

// 景品の出口（Is Trigger の Collider を付けたオブジェクト）に付ける
// 景品が出口に入ると、ポイントを加算する。景品は削除せず、出口に残す
public class PrizeGoal : MonoBehaviour
{
    [SerializeField] string prizeTag = "Prize";

    [Header("確認用")]
    [SerializeField] bool logRejected = true; // 出口に入ったのに、数えなかった物と、その理由を Console に表示する

    // 景品が出口に入ったときに通知する（引数は、その景品のポイント）
    public event System.Action<int> PrizeObtained;

    // 景品が出口に入ったときに通知する（引数は、その景品の Prize。付いていなければ null）
    public event System.Action<Prize> PrizeCollected;

    public int Score { get; private set; }

    // Prize スクリプトが付いていない景品を、二重に数えないための記録
    readonly HashSet<GameObject> countedWithoutScript = new HashSet<GameObject>();

    // 同じ理由のログを、何度も出さないための記録
    readonly HashSet<string> loggedReasons = new HashSet<string>();

    void OnTriggerEnter(Collider other)
    {
        TryCollect(other);
    }

    // 出口に積み重なった景品や、離した瞬間にすでに出口の中にいた景品も、数えられるようにする
    void OnTriggerStay(Collider other)
    {
        TryCollect(other);
    }

    void TryCollect(Collider other)
    {
        // Collider が子オブジェクトにあっても、景品全体を対象にする
        Rigidbody rb = other.attachedRigidbody;
        GameObject prizeObject = rb != null ? rb.gameObject : other.gameObject;

        if (!other.CompareTag(prizeTag))
        {
            // 壁や床などは、無視してよいので、Rigidbody が付いている物だけ、理由を表示する
            if (rb != null) Reject(other, prizeObject, $"タグが「{prizeTag}」ではありません（現在のタグ：{other.tag}）");
            return;
        }

        // アームがつかんでいる間（物理演算を止めている間）は、数えない
        if (rb != null && rb.isKinematic)
        {
            Reject(other, prizeObject, "Rigidbody の Is Kinematic がオンです（アームがつかんでいる間は、数えません）");
            return;
        }

        Prize prize = prizeObject.GetComponent<Prize>();
        if (prize != null)
        {
            if (prize.Collected) return; // すでに数えた景品
            prize.Collected = true;
        }
        else if (!countedWithoutScript.Add(prizeObject))
        {
            return;
        }

        int points = prize != null ? prize.Points : 1;

        Score += points;
        Debug.Log($"ゲット！ {prizeObject.name}：{points}点（合計 {Score}点）");

        PrizeObtained?.Invoke(points);
        PrizeCollected?.Invoke(prize);

        // 景品は削除しない。出口に残る（やり直すときは、シーンの読み込みで消える）
    }

    // 数えなかった理由を、1つの物につき、1回だけ表示する
    void Reject(Collider other, GameObject target, string reason)
    {
        if (!logRejected) return;

        string key = target.GetInstanceID() + reason;
        if (loggedReasons.Add(key))
            Debug.Log($"[PrizeGoal] 数えませんでした：{target.name}（{reason}）", target);
    }
}
