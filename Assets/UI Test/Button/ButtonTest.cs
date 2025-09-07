using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 버튼을 사용하기 위한 네임 스페이스
using UnityEngine.UI;

public class ButtonTest : MonoBehaviour
{
    [SerializeField]
    private Button button;

    private void Awake()
    {
        // 상호작용 여부
        button.interactable = true;
    }

    // 할당을 해줄 수 있도록 public 메소드로 함
    public void ButtonClick()
    {
        print("버튼을 클릭했습니다!");
    }
}
