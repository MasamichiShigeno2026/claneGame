using UnityEngine;

public class CraneController : MonoBehaviour
{
    enum State { MoveX, MoveZ, Down, Grab, Up, Return, Release }
    State state = State.MoveX;

    [SerializeField] float speed = 2f;
    [SerializeField] float minX = -1.5f, maxX = 1.5f;
    [SerializeField] float minZ = -1.5f, maxZ = 1.5f;

    bool isHolding; // ボタンを押し続けているか

    void Update()
    {
        switch (state)
        {
            case State.MoveX:
                if (MoveUntilRelease(Input.GetAxisRaw("Horizontal"), 0f))
                    state = State.MoveZ;
                break;

            case State.MoveZ:
                if (MoveUntilRelease(0f, Input.GetAxisRaw("Vertical")))
                {
                    state = State.Down;
                    Debug.Log("降下フェーズへ（まだ未実装）");
                }
                break;
        }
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

    void Move(float x, float z)
    {
        Vector3 pos = transform.position;
        pos.x += x * speed * Time.deltaTime;
        pos.z += z * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }
}