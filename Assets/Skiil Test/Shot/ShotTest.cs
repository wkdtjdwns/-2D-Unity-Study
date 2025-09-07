using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotTest : MonoBehaviour
{
    [SerializeField] private float curDelay;            // 현재 장전 시간
    [SerializeField] private float reloadDelay = 0.25f; // 재장전 시간

    // Prefab으로 만든 총알을 받아올 것임.
    [SerializeField] private GameObject bulletPrefab;

    private void Update()
    {
        // 현재 장전 시간에 시간을 더함
        curDelay += Time.deltaTime;

        // 마우스 좌클릭을 누르고 있고 재장전을 다 했으면 실행
        if (Input.GetMouseButton(0) && curDelay >= reloadDelay )
        {
            // bullet이라는 변수에 bulletPrefab을 같은 위치, 같은 회전에 생성하고 저장함.
            GameObject bullet = Instantiate(bulletPrefab, this.transform.position, this.transform.rotation);

            // bulletPrefab의 Rigidbody2D 컴포넌트를 가져옴.
            Rigidbody2D rigid = bullet.GetComponent<Rigidbody2D>();

            // bulletPrefab을 위로 이동시킴
            rigid.AddForce(Vector2.up * 10, ForceMode2D.Impulse);

            curDelay = 0; // 장전 시간 초기화
        }
    }
}
