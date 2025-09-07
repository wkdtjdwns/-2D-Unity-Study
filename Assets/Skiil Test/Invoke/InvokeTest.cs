using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvokeTest : MonoBehaviour
{
    private void Start()
    {
        InvokeRepeating("Wait3And1Sec", 3f, 1f);
        Invoke("Cancle", 10f);
    }

    private void Wait3And1Sec()
    {
        print("3초가 지났고, 1초마다 반복중입니다!");
    }

    private void Cancle()
    {
        print("반복이 끝났습니다!");
        CancelInvoke("Wait3And1Sec");
    }
}
