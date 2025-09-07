using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public string type; // 지금은 사용하지 않지만 나중에 아이템의 종류가 많아졌을 때 아이템을 구별할 수 있게 해주는 변수입니다!

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Player 태그를 가진 오브젝트에 닿으면 자기 자신을 파괴함
        if (collision.gameObject.tag == "Player") { Destroy(this.gameObject); }
    }
}
