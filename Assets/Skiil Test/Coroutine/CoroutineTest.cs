using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineTest : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(WaitSec(1));
    }

    // 시간을 받아옴.
    private IEnumerator WaitSec(float time)
    {
        // time의 값이 5보다 크면
        if (time > 5)
        {
            // 텍스트를 출력하고
            print("time의 값이 5를 넘었습니다!");
            
            // 해당 코루틴 함수를 멈춤.
            StopCoroutine("WaitSec");
            // StopCoroutine(WaitSec(time)); -> 이렇게도 사용 가능
            // StopAllCoroutines(); -> 모든 코루틴 함수를 멈춤.
        }

        // 그게 아니면
        else
        {
            // 텍스트를 출력하고
            print($"{time}초 만큼 기다리겠습니다!");

            // 그 시간만큼 기다린 다음에
            yield return new WaitForSeconds(time);

            // 받아온 시간에 + 1해서 다시 실행함. -> 무한 반복
            StartCoroutine(WaitSec(++time));
        }
    }
}
