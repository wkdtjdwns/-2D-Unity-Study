using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum Language { ENGLISH, KOREAN, JAPANESE } // 언어별 enum 객체 (상황에 따라 언어 추가 가능)
public class DisplayUI : MonoBehaviour
{
    public static Language language; // 다른 클래스에서도 쉽게 사용할 수 있도록 'static'으로 선언
    private TranslationManager translationManager;

    [Header("번역할 Text 객체들")]
    public Text titleText;
    public Text subtitleText;

    private void Awake()
    {
        translationManager = FindObjectOfType<TranslationManager>(); // Game Scene 안에 있는 TranslationManager를 찾아서 할당

        // 기본 언어 설정 및 UI 업데이트
        language = Language.ENGLISH;
        DisplayTitle();
    }

    private void DisplayTitle()
    {
        // translationManager의 함수에 Key 값을 넣어서 리턴된 값을 Text 객체에 할당
        titleText.text = translationManager.GetTranslateString("Title");
        subtitleText.text = translationManager.GetTranslateString("Subtitle");
    }

    // 각 버튼에 맞는 언어로 번역하고 UI 업데이트
    public void EnglishBtn()
    {
        language = Language.ENGLISH;
        DisplayTitle();
    }

    public void KoreanBtn()
    {
        language = Language.KOREAN;
        DisplayTitle();
    }

    public void JapaneseBtn()
    {
        language = Language.JAPANESE;
        DisplayTitle();
    }
    // 각 버튼에 맞는 언어로 번역하고 UI 업데이트
}
