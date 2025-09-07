using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Text를 사용하기 위한 네임 스페이스
using UnityEngine.UI;

// IPointer를 사용하기 위한 네임 스페이스
using UnityEngine.EventSystems;

public class ClickTest : MonoBehaviour, IPointerDownHandler // IPointer를 사용하기 위해선 IPointerDownHandler 상속받아야만 합니다!
{
    // 텍스트 오브젝트 변수
    public Text test_text;

    private void Update()
    {
        // 같은 클릭 이벤트가 겹치기 때문에 비활성화 했습니다!
        /*if (Input.GetMouseButtonDown(0))
        {
            // 텍스트 변수의 텍스트를 바꿈
            test_text.text = "클릭을 시작함";
        }*/

        if (Input.GetMouseButtonUp(0)) { test_text.text = "클릭을 끝냄"; }
    }

    public void OnPointerDown(PointerEventData event_data)
    {
        test_text.text = "오브젝트 클릭을 시작함";
    }
}
