using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxScrollType01 : MonoBehaviour
{
    [SerializeField] private Transform target;          // 현재 배경과 이어지는 배경
    [SerializeField] private float scrollAmount;        // 이어지는 두 배경 사이의 거리
    [SerializeField] private float scrollSpeed;         // 이동 속도
    [SerializeField] private Vector3 scrollDirection;   // 이동 속도

    private void Update()
    {
        // 배경이 scrollDirection 방향으로 scrollSpeed의 속도로 이동함.
        this.transform.position += scrollDirection * scrollSpeed * Time.deltaTime;

        // 배경이 설절된 범위를 벗어났다면 위치 재설정
        if (this.transform.position.x <= -scrollAmount)
        {
            this.transform.position = target.position - scrollDirection * scrollAmount;
        }
    }
}