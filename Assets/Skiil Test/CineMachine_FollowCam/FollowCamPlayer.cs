using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCamPlayer : MonoBehaviour
{
    public float speed = 5f;
    public float jumpPower = 10f;

    private Rigidbody2D rigid;

    private void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        rigid.velocity = new Vector2(h * speed, rigid.velocity.y);

        if (Input.GetButtonDown("Jump"))
        {
            rigid.velocity = new Vector2(rigid.velocity.x, jumpPower);
        }
    }
}
