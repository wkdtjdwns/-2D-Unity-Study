using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodyTest : MonoBehaviour
{
    // Rigidbody2D 타입의 변수 선언
    private Rigidbody2D rigid;

    // 게임이 시작하자마자 실행되는 메소드
    private void Awake()
    {
        // 변수 초기화 (변수를 선언만 했지, 값을 넣은 것이 아니기 때문에 초기화를 해야함)
        rigid = GetComponent<Rigidbody2D>();

        // Z축 고정
        rigid.freezeRotation = true;
    }

    // 프레임 마다 실행되는 메소드 (그냥 계속해서 실행된다고 생각하시면 편합니다!)
    private void Update()
    {
        // 오브젝트를 움직이게 하는 방법 (제가 사용해 보았던 방법들입니다!, 다른 방법들은 잘 몰라요 ㅠㅠ)
        // 1. rigid.AddForce() : Rigidbody에게 힘을 전달해줌
        //              사용법 : AddForce(방향 * 힘의 값, 힘의 종류)

        // 2. rigid.position : Rigidbody의 위치를 Get/Set합니다.
        //                   : 또한 다음 물리 시뮬레이션 후에 위치가 업데이트 되어서 transfrom.position 보다 10배 정도 빠르게 계산합니다.

        // 3. transform.position : transform의 위치를 Get/Set합니다.
        //                       : 또한 모든 콜라이더가 해당 RIgidbody의 위치를 재계산해주기 때문에 계산 속도가 느립니다.

        // 키 입력을 체크하는 방법
        // 1. Input.GetKeyDown() -> KeyCode를 통해서 자신이 원하는 키를 누르도록 설정할 수 있음
        if (Input.GetKey(KeyCode.W)) // W키를 눌렀을 때
        {
            rigid.AddForce(Vector2.up, ForceMode2D.Impulse); // 오른쪽으로 이동함
        }

        if (Input.GetKey(KeyCode.S)) // S키를 눌렀을 때
        {
            rigid.AddForce(Vector2.down, ForceMode2D.Impulse); // 왼쪽으로 이동함
        }

        // 2. Input.GetAxisRaw() -> 키가 정해져 있도록 함 (Horizontal : 좌우 화살표 OR A/D키, Vertical : 위아래 화살표 또는 W/S키)
        float h = Input.GetAxisRaw("Horizontal"); // 좌우 화살표를 눌렀을 때 -1, 0, 1의 값을 가지게 됨 (오른쪽 : 1, 가만히 있을 때 : 0, 왼쪽 : -1)

        // 오른쪽이라는 방향값에 위에서 정의한 h 값을 곱해서
        // - 값이면 (왼쪽 화살표를 눌렀으면) 오른쪽의 반대편인 왼쪽으로 이동하게 하고
        // + 값이면 (오른쪽 화살표를 눌렀으면) 오른쪽으로 그대로 이동하게 함
        rigid.AddForce(Vector2.right * h, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 충돌한 물체의 이름을 콘솔창에 띄우는 로직
        Debug.Log(collision.gameObject.name);
    }
}