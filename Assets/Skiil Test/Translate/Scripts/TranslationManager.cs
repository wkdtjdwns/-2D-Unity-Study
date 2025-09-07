using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TranslationManager : MonoBehaviour
{
    // 직렬화한 스크립트 배열에 에디터에서 데이터 입력 가능하게 함
    public TranslationData[] translationDatas;

    public string GetTranslateString(string key)
    {
        for (int i = 0; i < translationDatas.Length; i++)
        {
            // languageDatas[0] = Key 이기 때문에 [0]번째와 파라미터로 받아온 key 값 비교
            if (translationDatas[i].languageDatas[0] == key)
            {
                // 언어설정 enum을 int로 형변환하고 "+1"을 해서 [0]번째의 key 값을 제외해서 정확한 텍스트를 가져옴
                return translationDatas[i].languageDatas[(int)DisplayUI.language + 1]; // DisplayUI.language -> language를 static으로 선언했기에 가능함
            }
        }

        return key;
    }
}
