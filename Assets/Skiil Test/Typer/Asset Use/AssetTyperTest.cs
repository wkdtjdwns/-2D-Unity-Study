using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Asset을 사용하기 위한 네임스페이스 using
using KoreanTyper;

public class AssetTyperTest : MonoBehaviour
{
    public string str; // 출력할 문자
    public Text text;  // 문자를 출력할 텍스트 변수

    private void Start()
    {
        str = "레전드 건실한 코리안타이퍼 에셋과 함께하는 전설적인 타이핑";
        text.text = "";

        StartCoroutine(TypingFunction());
    }

    IEnumerator TypingFunction()
    {
        int strLength = str.GetTypingLength();  // 출력할 문자열의 길이

        // 텍스트 출력
        for (int index = 0; index <= strLength; index++)
        {
            text.text = str.Typing(index);

            // 출력 간격 설정
            yield return new WaitForSeconds(0.05f);
        }
    }
}
