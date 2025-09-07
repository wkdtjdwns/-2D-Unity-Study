using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] // 변수를 직렬화 해줍니다. (이 내용은 나중에 알아보겠습니다!)
    private float speed;
    [SerializeField]
    private float jump_power;
    [SerializeField]
    private int item_num;
    [SerializeField]
    private bool is_jump;

    private Rigidbody2D rigid;

    private void Awake()
    {
        // 변수 초기화
        speed = 5f;
        jump_power = 5f;
        item_num = 0;

        rigid = GetComponent<Rigidbody2D>();

        // Z축 고정
        rigid.freezeRotation = true;
    }

    private void Update()
    {
        // 메소드를 만들었다면 호출하는 것을 잊지 마세요!
        Move();
        Jump();

        // E 키를 누르면 아이템 사용
        if (Input.GetKeyDown(KeyCode.E)) { ItemUse(); }
    }

    // 이동을 담당하는 Move라는 메소드를 만들어서 이동에 관련한 코드를 모두 몰아넣어줌
    private void Move()
    {
        // 입력을 받은 뒤에
        float h = Input.GetAxisRaw("Horizontal");

        // 이동하게 함
        rigid.AddForce(Vector2.right * h, ForceMode2D.Impulse);

        // 이동 속도를 제한함 (velocity -> rigid의 현재 속도)
        if (rigid.velocity.x > speed) { rigid.velocity = new Vector2(speed, rigid.velocity.y); }
        else if (rigid.velocity.x < speed * (-1)) { rigid.velocity = new Vector2(speed * (-1), rigid.velocity.y); }

        // 이동을 멈췄을 시 플레이어도 멈추게 해줌
        if (Input.GetButtonUp("Horizontal")) // 좌우 이동 버튼을 때었을 때
        {
            // normalized -> 벡터 크기를 1로 만든 상태 (단위벡터 / 방향에 따른 이동 속도가 같아지게 하기 위함)
            rigid.velocity = new Vector2(rigid.velocity.normalized.x * 0.5f, rigid.velocity.y); // 속도를 줄임 (현재 속도에 계속 0.5를 곱해줌)
        }
    }

    // 점프를 담당하는 코드를 모아둠
    private void Jump()
    {
        // 스페이스 바를 눌렀을 때 && is_jump의 값이 false일 때
        if (Input.GetKeyDown(KeyCode.Space) && !is_jump)
        {
            // 점프했다고 알려줌
            is_jump = true;

            // 플레이어가 위로 이동함
            rigid.AddForce(Vector2.up * jump_power, ForceMode2D.Impulse);
        }
    }

    // 일정한 간격마다 호출됨
    private void FixedUpdate()
    {
        // Debug -> 게임을 개발하는 동안 쉽게 디버깅하기 위해 목적의 클래스  
        // DrawRay() -> 색상과 함께  시작 지점부터 (시작 지점 + 방향과 길이) 까지 선을 그림
        Debug.DrawRay(rigid.position, Vector3.down, new Color(0, 1, 0)); // 없어도 실행에는 문제 없음

        // RaycastHit -> Raycast에서 정보를 다시 얻는데 사용함  /  Raycast -> 원점에서 Ray를 날려 거리 이내에 물체가 있는지 없는지 "충돌감지"를 해줌
        RaycastHit2D ray_hit = Physics2D.Raycast(rigid.position, Vector3.down, 1, LayerMask.GetMask("Platform")); // 매개변수 : Raycast(광선의 시작점, 광선의 방향, RaycastHit 변수, 최대 거리);

        if (rigid.velocity.y < 0) // 현재 떨어지고 있을 때 (무한 점프를 막기 위한 조건)
        {
            if (ray_hit.collider != null) // Ray에 충돌한 물체가 있을 때
            {
                if (ray_hit.distance < 0.5f) // Ray에 충돌한 물체와의 거리가 0.5 이하일 때 (착지했을 때)
                {
                    // 점프가 멈췄다고 알려줌
                    is_jump = false;
                }
            }
        }
    }

    // 아이템 사용을 위한 코드를 모아둠
    private void ItemUse()
    {
        // 아이템 개수가 0개면 실행하지 않음
        if (item_num <= 0) { print("아이템이 없어요 ㅠㅠ"); return; }

        // 이 아래의 코드부턴 아이템을 실질적으로 사용하는 코드입니다.
        item_num--;

        // 이 아래에는 아이템의 효과를 넣으면 되는데요.
        // 아직은 이렇다할 효과랄게 없어서 그냥 print() 뿐인 점 양해 부탁드립니다.
        print("아이템을 사용했다!!!");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 닿은 오브젝트의 태그가 "Item"일 때 실행
        if (collision.gameObject.tag == "Item")
        {
            item_num++;
            
            // 코드의 실행이 잘 되는지 보기 위한 출력문 없어도 실행에는 관계가 없음
            print("아이템을 먹었습니다! 아이템 개수 :" +  item_num);
        }
    }
}
