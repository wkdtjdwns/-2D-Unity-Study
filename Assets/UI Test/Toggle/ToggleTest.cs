using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleTest : MonoBehaviour
{
    [SerializeField] private GameObject toggleObject;
    // [SerializeField] private Toggle toggle;

    private void Awake()
    {
        // toggle.onValueChanged.AddListener(OnToggleValueChangedEvent01);
        // 토글의 OnValueChanged() 이벤트를 스크립트로 등록할 때는 bool 타입 매개변수 1개가 필요함.
    }

    // bool 타입 매개변수가 1개 있음 -> Dynamic bool
    public void OnToggleValueChangedEvent01(bool boolean)
    {
        toggleObject.SetActive(boolean);
        Debug.Log($"Toggle Key {boolean}");
    }

    // bool 타입 매개변수가 없음 -> Static Parameters
    public void OnToggleValueChangedEvent02()
    {
        Debug.Log($"Toggle Key");
    }

    // float 타입 매개변수가 1개 있음 -> Dynamic float
    public void DynamicSlider(float value)
    {

    }
}
