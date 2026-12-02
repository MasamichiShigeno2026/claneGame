using System.Collections.Generic;
using UnityEngine;

// 景品の出口（Is Trigger の Collider を付けたオブジェクト）に付ける
// 景品が出口に入ると、ポイントを加算する。景品は削除せず、出口に残す
public class PrizeGoal : MonoBehaviour
{
    [SerializeField] string prizeTag = "Prize";

    // 景品が出口に入ったときに通知する（引数は、その景品のポイント）
    public event System.Action<int> PrizeObtained;

    // 景品が出口に入ったときに通知する（引数は、その景品の Prize。付いていなければ null）
    public event System.Action<Prize> PrizeCollected;

    public int Score { get; private set; }

    // Prize スクリプトが付いていない景品を、二重に数えないための記録
    readonly HashSet<GameObject> countedWithoutScript = new HashSet<GameObject>();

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
        if (!other.CompareTag(prizeTag)) return;

        // Collider が子オブジェクトにあっても、景品全体を対象にする
        Rigidbody rb = other.attachedRigidbody;
        GameObject prizeObject = rb != null ? rb.gameObject : other.gameObject;

        // アームがつかんでいる間（物理演算を止めている間）は、数えない
        if (rb != null && rb.isKinematic) return;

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
        Debug.Log($"ゲット！ {points}点（合計 {Score}点）");

        PrizeObtained?.Invoke(points);
        PrizeCollected?.Invoke(prize);

        // 景品は削除しない。出口に残る（やり直すときは、シーンの読み込みで消える）
    }
}
