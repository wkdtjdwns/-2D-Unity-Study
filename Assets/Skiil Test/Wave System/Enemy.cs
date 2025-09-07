using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(Move());
    }

    // 코루틴 함수를 사용해서 0.5초에 1번 움직이게 함.
    private IEnumerator Move()
    {
        transform.position += Vector3.up * 0.5f;

        yield return new WaitForSeconds(0.5f);

        StartCoroutine(Move());
    }
}