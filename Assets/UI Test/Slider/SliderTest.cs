using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Slider를 사용하기 위한 네임 스페이스
using UnityEngine.UI;

public class SliderTest : MonoBehaviour
{
    [SerializeField]
    private Slider canMouseSlider;

    [SerializeField]
    private Slider cantMouseSlider;

    private void Awake()
    {
        SetCanMouseSlider();
        SetCantMouseSlider();
    }

    // 슬라이더의 값이 계속 바뀔 것이라 출력을 하지 않게 함 (콘솔창이 잘 안 보여요 ㅠㅠ)
    /*public void IfValueChanging()
    {
        print("슬라이더의 값이 변하고 있습니다!");
    }*/

    private void SetCanMouseSlider()
    {
        // 슬라이더의 상호작용 여부
        canMouseSlider.interactable = true;

        // 슬라이더의 최솟값
        canMouseSlider.minValue = 0;

        // 슬라이더의 최댓값
        canMouseSlider.maxValue = 10;

        // 슬라이더의 값을 정수로 고정할지 말지 결정함
        canMouseSlider.wholeNumbers = false;

        // 타이머이기 때문에 시작하자마자 슬라이더의 값을 모두 채워줌
        // 현재 값을 최댓값으로 함
        canMouseSlider.value = canMouseSlider.maxValue;
    }

    private void SetCantMouseSlider()
    {
        // 슬라이더의 상호작용 여부
        cantMouseSlider.interactable = true;

        // 슬라이더의 최솟값
        cantMouseSlider.minValue = 0;

        // 슬라이더의 최댓값
        cantMouseSlider.maxValue = 10;

        // 슬라이더의 값을 정수로 고정할지 말지 결정함
        cantMouseSlider.wholeNumbers = false;

        // 타이머이기 때문에 시작하자마자 슬라이더의 값을 모두 채워줌
        // 현재 값을 최댓값으로 함
        cantMouseSlider.value = cantMouseSlider.maxValue;

        // 타이머의 값이 터치로 변하지 않게 함.
        cantMouseSlider.interactable = false;
    }

    private void Update()
    {
        CanMouseTimer();
        CantMouseTimer();
    }

    private void CanMouseTimer()
    {
        // 슬라이더의 값이 0과 같거나 작으면 (타이머가 끝나면) 실행함
        if (canMouseSlider.value <= 0) { print("타이머 끝!"); }

        // 그게 아니라면 계속 슬라이더의 값을 시간에 맞춰서 줄임
        // Time.deltaTime : 지금은 대충 시간이라고 생각하셔도 좋습니다.
        else { canMouseSlider.value -= Time.deltaTime; }
    }

    private void CantMouseTimer()
    {
        // 슬라이더의 값이 0과 같거나 작으면 (타이머가 끝나면) 실행함
        if (cantMouseSlider.value <= 0) { print("타이머 끝!"); }

        // 그게 아니라면 계속 슬라이더의 값을 시간에 맞춰서 줄임
        // Time.deltaTime : 지금은 대충 시간이라고 생각하셔도 좋습니다.
        else { cantMouseSlider.value -= Time.deltaTime; }
    }
}
