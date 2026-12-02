using UnityEngine;

public class CraneController : MonoBehaviour
{
    public enum State { MoveX, MoveZ, Down, Grab, Up, Return, Release, Close }
    State state = State.MoveX;

    // ゲーム管理側が、プレイの開始・終了を知るためのイベント
    public event System.Action PlayStarted; // 降下が始まったとき（1プレイを消費する）
    public event System.Action PlayEnded;   // 1プレイが終わり、操作できる状態に戻ったとき

    // 効果音など、演出側が使うイベント
    public event System.Action<State> StateChanged; // 状態が変わったとき
    public event System.Action PrizeGrabbed;        // 景品をつかんだとき
    public event System.Action PrizeMissed;         // 何もつかめなかったとき
    public event System.Action PrizeSlipped;        // 運んでいる途中で、景品を落としたとき
    public event System.Action<Rigidbody> PrizeReleased; // 出口に落とすために、景品を離したとき

    // クレーンが動いている間は true（移動の効果音に使う）
    public bool IsMoving => isHolding || state == State.Down || state == State.Up || state == State.Return;

    [Header("移動（初期位置からの距離・親から見たローカル座標）")]
    [SerializeField] float speed = 2f;
    [SerializeField] float rangeX = 6f;
    [SerializeField] float rangeZ = 6f;
    [SerializeField] float returnSpeed = 2f;

    [Header("上下（頭とアームごと）")]
    [SerializeField] Transform lift;
    [SerializeField] float downDistance = 3f;
    [SerializeField] float downSpeed = 1.5f;
    [SerializeField] float upSpeed = 1.5f;

    [Header("アームのPivot（閉じた状態 = Sceneで置いた姿勢）")]
    [SerializeField] Transform leftPivot;
    [SerializeField] Transform rightPivot;

    [Header("開いた状態の値（Pivotの Position と Rotation をそのまま入力）")]
    [SerializeField] Vector3 leftOpenPosition;
    [SerializeField] Vector3 leftOpenRotation;
    [SerializeField] Vector3 rightOpenPosition;
    [SerializeField] Vector3 rightOpenRotation;

    [Header("アームの動き")]
    [SerializeField] float armTime = 0.6f;      // 開く・閉じるのにかかる時間（秒）
    [SerializeField] float grabWait = 0.3f;     // つかんだ後の間（秒）
    [SerializeField] float releaseWait = 0.5f;  // 離した後、景品が落ちるのを待つ間（秒）

    [Header("景品をつかむ")]
    [SerializeField] Transform grabPoint;       // 2本のアームの間に置いた空のオブジェクト
    [SerializeField] float grabRadius = 0.5f;   // つかめる範囲（半径）
    [SerializeField] string prizeTag = "Prize"; // 景品に付けるタグ

    [Header("アームのパワー")]
    [SerializeField] float armPower = 5f;             // アームのパワー（景品の質量と比べる）
    [Range(0f, 1f)]
    [SerializeField] float offCenterPenalty = 0.5f;   // 中心から外れたとき、握力が下がる割合（0 = 影響なし）
    [Range(0f, 0.5f)]
    [SerializeField] float gripRandomness = 0.15f;    // 握力のばらつき（0.15 = ±15%）
    [SerializeField] bool logGripInfo = true;         // 握力比を Console に表示する

    Vector3 homePos;                          // 初期位置（親から見たローカル座標）
    float liftTopY, liftBottomY;              // 上下の最上点・最下点（ローカルY）
    Quaternion leftClosedRot, rightClosedRot; // 閉じた状態の回転
    Vector3 leftClosedPos, rightClosedPos;    // 閉じた状態の位置
    float armT;                               // 0 = 閉じた状態、1 = 開いた状態
    bool isHolding;                           // ボタンを押し続けているか
    float timer;
    Rigidbody heldPrize;                      // つかんでいる景品
    float slipProgress = -1f;                 // 上昇のどこで落とすか（0〜1、-1 = 落とさない）

    void Start()
    {
        homePos = transform.localPosition;
        CaptureStartPose();
    }

    // 今の Lift と Pivot の状態を「降下を始める前の姿勢（閉じた状態）」として記録する
    void CaptureStartPose()
    {
        liftTopY = lift.localPosition.y;
        liftBottomY = liftTopY - downDistance;

        leftClosedRot = leftPivot.localRotation;
        rightClosedRot = rightPivot.localRotation;
        leftClosedPos = leftPivot.localPosition;
        rightClosedPos = rightPivot.localPosition;
        armT = 0f;
    }

    void Update()
    {
        switch (state)
        {
            case State.MoveX:
                if (MoveUntilRelease(ReadHorizontal(), 0f))
                    ChangeState(State.MoveZ);
                break;

            case State.MoveZ:
                if (MoveUntilRelease(0f, ReadVertical()))
                {
                    CaptureStartPose(); // 降下を始める直前の、今の姿勢を基準にする
                    ChangeState(State.Down);
                }
                break;

            case State.Down:
            {
                // 下がりながらアームを開く（両方終わったら次へ）
                bool liftDone = MoveLiftY(liftBottomY, downSpeed);
                bool armDone = MoveArms(1f);
                if (liftDone && armDone)
                    ChangeState(State.Grab);
                break;
            }

            case State.Grab:
                // アームを閉じてつかむ
                if (MoveArms(0f))
                {
                    timer += Time.deltaTime;
                    if (timer >= grabWait)
                    {
                        TryGrab();
                        ChangeState(State.Up);
                    }
                }
                break;

            case State.Up:
                if (heldPrize != null && slipProgress >= 0f)
                {
                    // 0 = 一番下、1 = 一番上
                    float progress = Mathf.InverseLerp(liftBottomY, liftTopY, lift.localPosition.y);
                    if (progress >= slipProgress)
                    {
                        PrizeSlipped?.Invoke();
                        DropPrize(); // つかみが弱くて落ちる
                    }
                }
                if (MoveLiftY(liftTopY, upSpeed))
                    ChangeState(State.Return);
                break;

            case State.Return:
                if (MoveToHome())
                    ChangeState(State.Release);
                break;

            case State.Release:
                // アームを開いて景品を離し、落ちるのを待つ
                if (armT > 0.3f && heldPrize != null)
                {
                    PrizeReleased?.Invoke(heldPrize); // 出口に落とす景品を通知する
                    DropPrize(); // 少し開いたら景品を離す
                }
                if (MoveArms(1f))
                {
                    timer += Time.deltaTime;
                    if (timer >= releaseWait)
                        ChangeState(State.Close);
                }
                break;

            case State.Close:
                // アームを閉じて最初の状態に戻す
                if (MoveArms(0f))
                    ChangeState(State.MoveX);
                break;
        }
    }

    // キーボードの入力と、画面のボタン（タッチ操作）の入力を、合わせて読む
    float ReadHorizontal()
    {
        float h = Input.GetAxisRaw("Horizontal");
        return h != 0f ? h : VirtualInput.Horizontal;
    }

    float ReadVertical()
    {
        float v = Input.GetAxisRaw("Vertical");
        return v != 0f ? v : VirtualInput.Vertical;
    }

    void ChangeState(State next)
    {
        state = next;
        timer = 0f;
        Debug.Log("State: " + next);

        if (next == State.Down) PlayStarted?.Invoke();
        if (next == State.MoveX) PlayEnded?.Invoke();
        StateChanged?.Invoke(next);
    }

    // 押している間は移動し、離した瞬間に true を返す
    bool MoveUntilRelease(float x, float z)
    {
        bool pressing = x != 0f || z != 0f;

        if (pressing)
        {
            Move(x, z);
            isHolding = true;
            return false;
        }

        if (isHolding)
        {
            isHolding = false;
            return true; // 離した瞬間
        }

        return false;
    }

    // 初期位置を基準に範囲を制限して移動する
    void Move(float x, float z)
    {
        Vector3 pos = transform.localPosition;
        pos.x += x * speed * Time.deltaTime;
        pos.z += z * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, homePos.x, homePos.x + rangeX);
        pos.z = Mathf.Clamp(pos.z, homePos.z, homePos.z + rangeZ);
        transform.localPosition = pos;
    }

    // 頭とアームごと上下に動かす。到着したら true
    bool MoveLiftY(float targetY, float moveSpeed)
    {
        Vector3 lp = lift.localPosition;
        lp.y = Mathf.MoveTowards(lp.y, targetY, moveSpeed * Time.deltaTime);
        lift.localPosition = lp;
        return Mathf.Approximately(lp.y, targetY);
    }

    // アームを開閉する（0 = 閉じた状態、1 = 開いた状態）。目標に着いたら true
    bool MoveArms(float targetT)
    {
        float step = Time.deltaTime / Mathf.Max(armTime, 0.01f);
        armT = Mathf.MoveTowards(armT, targetT, step);
        ApplyArms();
        return Mathf.Approximately(armT, targetT);
    }

    // 閉じた状態と、保存した開いた状態の間を armT で補間する
    void ApplyArms()
    {
        leftPivot.localPosition  = Vector3.Lerp(leftClosedPos,  leftOpenPosition,  armT);
        rightPivot.localPosition = Vector3.Lerp(rightClosedPos, rightOpenPosition, armT);

        leftPivot.localRotation  = Quaternion.Slerp(leftClosedRot,  Quaternion.Euler(leftOpenRotation),  armT);
        rightPivot.localRotation = Quaternion.Slerp(rightClosedRot, Quaternion.Euler(rightOpenRotation), armT);
    }

    // つかめる範囲にある一番近い景品をつかむ
    void TryGrab()
    {
        Collider[] hits = Physics.OverlapSphere(grabPoint.position, grabRadius);
        Rigidbody nearest = null;
        float best = float.MaxValue;

        foreach (Collider c in hits)
        {
            if (!c.CompareTag(prizeTag) || c.attachedRigidbody == null) continue;

            Prize prize = c.attachedRigidbody.GetComponent<Prize>();
            if (prize != null && prize.Collected) continue; // 出口に入った景品は、つかめない

            float d = (c.transform.position - grabPoint.position).sqrMagnitude;
            if (d < best)
            {
                best = d;
                nearest = c.attachedRigidbody;
            }
        }

        if (nearest == null)
        {
            PrizeMissed?.Invoke(); // 何もつかめなかった
            return;
        }

        heldPrize = nearest;
        PrizeGrabbed?.Invoke();
        heldPrize.isKinematic = true;                       // 物理を止めて、アームに固定する
        heldPrize.transform.SetParent(grabPoint, true);     // アームと一緒に動く

        // 握力比 = アームのパワー ÷ 景品の質量
        //   景品が GrabPoint の中心から外れているほど、握力は弱くなる
        float mass = Mathf.Max(heldPrize.mass, 0.0001f);
        float offset = Mathf.Clamp01(Mathf.Sqrt(best) / grabRadius); // 0 = 中心、1 = 範囲の端
        float gripRatio = armPower / mass;
        gripRatio *= 1f - offCenterPenalty * offset;
        gripRatio *= 1f + Random.Range(-gripRandomness, gripRandomness);

        // 1 以上なら最後まで運べる。1 未満なら、比が小さいほど早く落ちる
        slipProgress = gripRatio >= 1f ? -1f : Mathf.Clamp01(gripRatio);

        if (logGripInfo)
        {
            Debug.Log($"握力比: {gripRatio:F2}（パワー {armPower} / 質量 {mass}、中心からのずれ {offset:F2}）"
                + (slipProgress < 0f ? " → 最後まで運べる" : $" → 上昇 {slipProgress * 100f:F0}% で落ちる"));
        }
    }

    // アームのパワーを変更する（他のスクリプトから、プレイごとに強さを変えたいときに使う）
    public void SetArmPower(float power)
    {
        armPower = power;
    }

    // つかんでいる景品を離す
    void DropPrize()
    {
        if (heldPrize == null) return;

        heldPrize.transform.SetParent(null, true);
        heldPrize.isKinematic = false;                      // 物理を戻して落とす
        heldPrize = null;
        slipProgress = -1f;
    }

    // つかめる範囲を Scene ビューに表示する（選択中のみ）
    void OnDrawGizmosSelected()
    {
        if (grabPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(grabPoint.position, grabRadius);
    }

    // 初期位置（X/Z）へ戻る。着いたら true
    bool MoveToHome()
    {
        Vector3 pos = transform.localPosition;
        Vector3 target = new Vector3(homePos.x, pos.y, homePos.z);
        transform.localPosition = Vector3.MoveTowards(pos, target, returnSpeed * Time.deltaTime);
        return (transform.localPosition - target).sqrMagnitude < 0.0001f;
    }
}
