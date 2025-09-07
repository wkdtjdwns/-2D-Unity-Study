using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTest : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPositions;
    [SerializeField] private GameObject spawnObject;

    private void Update()
    {
        // 마우스 좌클릭을 눌렀을 때 실행
        if (Input.GetMouseButtonDown(0))
        {
            // 0 ~ spawnPositions의 길이 - 1 만큼의 수 중 랜덤으로 1개의 숫자를 가져옴
            int randomIndex = Random.Range(0, spawnPositions.Length);

            // 위에서 가져온 랜덤한 숫자를 반영해서 랜덤한 위치에 오브젝트를 생성함
            Instantiate(spawnObject, spawnPositions[randomIndex]);
        }
    }
}
