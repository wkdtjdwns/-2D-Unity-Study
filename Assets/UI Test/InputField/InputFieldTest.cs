using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// InputField를 사용하기 위한 네임 스페이스
using UnityEngine.UI;

public class InputFieldTest : MonoBehaviour
{
    [SerializeField]
    private InputField field;

    [SerializeField]
    private Text text;

    private void Awake()
    {
        // 상호작용 여부
        field.interactable = true;

        // 문자 갯수 한계 변경
        field.characterLimit = 0;

        // 입력 타입 변경
        field.contentType = InputField.ContentType.Standard;
    }
    public void IpLugJung()
    {
        print("입력 중입니다!");  
    }

    public void IpLugEnd()
    {
        text.text = "입력한 텍스트: " + field.text;
        print("입력을 끝냈습니다!");
    }
}
