using UnityEngine;

// 景品の出口（Is Trigger の Collider を付けたオブジェクト）に付ける
public class PrizeGoal : MonoBehaviour
{
    [SerializeField] string prizeTag = "Prize";

    public int Score { get; private set; }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(prizeTag)) return;

        Score++;
        Debug.Log("ゲット！ 獲得数: " + Score);

        // Collider が子オブジェクトにあっても、景品全体を消す
        GameObject prize = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;
        Destroy(prize);
    }
}