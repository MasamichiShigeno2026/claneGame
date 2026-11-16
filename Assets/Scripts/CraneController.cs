using UnityEngine;

public class CraneController : MonoBehaviour
{
    enum State { MoveX, MoveZ, Down, Grab, Up, Return, Release, Close }
    State state = State.MoveX;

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

    Vector3 homePos;                          // 初期位置（親から見たローカル座標）
    float liftTopY, liftBottomY;              // 上下の最上点・最下点（ローカルY）
    Quaternion leftClosedRot, rightClosedRot; // 閉じた状態の回転
    Vector3 leftClosedPos, rightClosedPos;    // 閉じた状態の位置
    float armT;                               // 0 = 閉じた状態、1 = 開いた状態
    bool isHolding;                           // ボタンを押し続けているか
    float timer;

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
                if (MoveUntilRelease(Input.GetAxisRaw("Horizontal"), 0f))
                    ChangeState(State.MoveZ);
                break;

            case State.MoveZ:
                if (MoveUntilRelease(0f, Input.GetAxisRaw("Vertical")))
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
                        ChangeState(State.Up);
                }
                break;

            case State.Up:
                if (MoveLiftY(liftTopY, upSpeed))
                    ChangeState(State.Return);
                break;

            case State.Return:
                if (MoveToHome())
                    ChangeState(State.Release);
                break;

            case State.Release:
                // アームを開いて景品を離し、落ちるのを待つ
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

    void ChangeState(State next)
    {
        state = next;
        timer = 0f;
        Debug.Log("State: " + next);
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
        leftPivot.localPosition = Vector3.Lerp(leftClosedPos, leftOpenPosition, armT);
        rightPivot.localPosition = Vector3.Lerp(rightClosedPos, rightOpenPosition, armT);

        leftPivot.localRotation = Quaternion.Slerp(leftClosedRot, Quaternion.Euler(leftOpenRotation), armT);
        rightPivot.localRotation = Quaternion.Slerp(rightClosedRot, Quaternion.Euler(rightOpenRotation), armT);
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