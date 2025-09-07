using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 텍스트 변수를 사용하기 위한 네임 스페이스
using UnityEngine.UI;

public class TextTest : MonoBehaviour
{
    [SerializeField]
    private Text test_text;
    [SerializeField]
    private int input_num = 0;
    [SerializeField]
    private int mouse_num = 0;

    private void Awake()
    {
        // 텍스트의 속성들 컨트롤

        // 글자 바꾸기
        test_text.text = "텍스트";

        // 폰트 바꾸기
        // test_text.font = ~~~; 일반 폰트 뿐이라 지금은 적지 않았습니다!
        
        // 크기 바꾸기
        test_text.fontSize = 45; // int형 값만 사용 가능함

        // FontStyle 바꾸기 (굵고 기울게)
        test_text.fontStyle = FontStyle.BoldAndItalic;

        // Text 컴포넌트를 정지시킴
        // test_text.enabled = true; 텍스트를 봐야해서 지금은 적지 않았습니다!

        // 줄 간격 바꾸기
        test_text.lineSpacing = 1.5f;

        // 색상 바꾸기
        test_text.color = Color.white;

        // Rich Text 사용 여부 바꾸기
        test_text.supportRichText = true;
    }

    private void Update()
    {
        // 아무 키를 누르면 input_num이 1 증가함
        if (Input.anyKeyDown) { input_num++; }

        // 마우스 좌클릭을 누르면 mouse_num이 1 증가함
        if (Input.GetMouseButtonDown(0)) { mouse_num++; }

        // 텍스트의 내용을 변수와 연결시켜 적용함
        test_text.text = string.Format("<size=60>입력 횟수</size> : <color=#232542>{0}</color>, <size=30>좌클릭 횟수</size> : <color=red>{1}</color>", input_num, mouse_num);
    }
}
