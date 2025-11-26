using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Move : MonoBehaviour
{
    public int direction_x
    {
        get { return x_; }
        set
        {
            if (value != x_)
            {
                x_ = value;
                StateUpdate(value, direction_y);
            }
        }
    }
    int x_;
    public int direction_y
    {
        get { return y_; }
        set
        {
            if (value != y_)
            {
                y_ = value;
                StateUpdate(direction_x, value);
            }
        }
    }
    int y_;
    Player_Animation player_Animation;
    Collider2D col2d;
    Rigidbody2D rb2d;
    private void Start()
    {
        SceneSaver.SaveSceneNumber();
        player_Animation = GetComponent<Player_Animation>();
        rb2d = GetComponent<Rigidbody2D>();
        col2d = GetComponent<Collider2D>();
        col_size = (col2d as BoxCollider2D).size;
        col_offset = (col2d as BoxCollider2D).offset;
    }
    void StateUpdate(int x, int y)
    {
        player_Animation.UpdateState(x, y);
    }
    bool inJump = false;
    float jumpForce = 7;

    public bool superJump = false;
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            direction_x = -1;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            direction_x = 1;
        }
        else
        {
            direction_x = 0;
        }
        Vector3 bottomCenter = new Vector3(
        col2d.bounds.center.x,
        col2d.bounds.min.y,
        col2d.bounds.center.z
        );
        bool isGround = Physics2D.Raycast(bottomCenter + Vector3.down * 0.1f, new Vector2(0, -1), 0.1f);
        if (isGround)
        {
            if (Input.GetKeyDown(KeyCode.W) && !inJump)
            {
                inJump = true;
                direction_y = 1;
                rb2d.AddForce(Vector2.up * jumpForce * ((superJump) ? 1.5f : 1), ForceMode2D.Impulse);
                if (superJump) superJump = false;
            }
            else if (Input.GetKey(KeyCode.S) && !inJump) direction_y = -1;
            else if (!inJump) direction_y = 0;
        }
        else
        {
            if (!inJump) direction_y = 0;
        }

        if (rb2d.linearVelocityY <= 0) inJump = false;
        rb2d.gravityScale = (inJump) ? 1f : 2;

        transform.Translate(new Vector3(direction_x * (direction_y != -1 ? 1 : 0), 0, 0) * Time.deltaTime * 6);

        if (direction_y == -1)
        {
            (col2d as BoxCollider2D).size = col_size - Vector2.up * shrinkAmount;
            (col2d as BoxCollider2D).offset = col_offset - Vector2.up * shrinkAmount / 2;
        }
        else
        {
            (col2d as BoxCollider2D).size = col_size;
            (col2d as BoxCollider2D).offset = col_offset;
        }
    }

    float shrinkAmount = 0.5f;
    Vector2 col_size, col_offset;
    public void Jump(float jumpForce)
    {
        inJump = true;
        rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
    public void BounceBack(Vector2 collisionNormal, float force) // 튕겨나가는 코드
    {
        // 현재 속도 초기화
        rb2d.linearVelocity = Vector2.zero;

        // 충돌면의 반대 방향으로 튕김
        Vector2 bounceDir = (-collisionNormal).normalized + new Vector2(0, 1); // 위쪽으로 튕겨나가도록 보정
        rb2d.AddForce(bounceDir * force, ForceMode2D.Impulse);
    }
}
