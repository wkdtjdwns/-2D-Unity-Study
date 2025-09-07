using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MousePositionTest : MonoBehaviour
{
    [SerializeField] private GameObject followObject;

    private void Start()
    {
        // 커서를 안 보이게 함.
        Cursor.visible = false;
        
        // Curser의 다른 속성들
        // Cursor.lockState = CursorLockMode.Locked; // 커서 위치를 고정시킴
        // Cursor.SetCursor(이미지 텍스쳐, 위치, 커서의 모드) // 파라미터의 값에 따라서 커서의 모양과 위치를 바꿔줌.
    }

    private void Update()
    {
        // Camera.main.ScreenToWorldPoint : 스크린의 좌표계를 월드 좌표계로 바꿔줌.
        // Camera.main.ScreenToWorldPoint가 없다면 굉장히 조금만 움직이는 등의 하는 문제가 생김. -> 스크린 좌표계이기 때문
        // 마우스의 x 및 y좌표를 받아오고 z 좌표는 Camera를 따라가기 때문에 Camera의 z좌표에 -해줌 -> z좌표 = 0
        Vector3 point = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x,
                Input.mousePosition.y, -(Camera.main.transform.position.z)));

        followObject.transform.position = point;
    }
}