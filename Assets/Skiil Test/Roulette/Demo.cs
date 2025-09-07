using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Demo : MonoBehaviour
{
    [SerializeField] private Roulette roulette;
    [SerializeField] private Button buttonSpin;

    private void Awake()
    {
        buttonSpin.onClick.AddListener(() =>
        {
            buttonSpin.interactable = false;

            // Roulette의 OnSpin() 함수에 있는 action을 EndOfSpin() 함수로 할당함.
            // -> 룰렛의 회전이 종료되었을 때 매개변수인 EndOfSpin() 함수가 실행 됨.
            roulette.Spin(EndOfSpin);
        });
    }

    private void EndOfSpin(RoulettePieceData selecedData)
    {
        buttonSpin.interactable = true;

        Debug.Log($"{selecedData.index}: {selecedData.description}");
    }
}
