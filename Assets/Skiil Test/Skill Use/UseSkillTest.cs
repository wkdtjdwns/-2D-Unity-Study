using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UseSkillTest : MonoBehaviour
{
    [SerializeField] private GraphicRaycaster graphicRaycaster;
    [SerializeField] private SkillCooldownTest[] skillCooldownTests;

    private List<RaycastResult> raycastResults;
    private PointerEventData pointerEventData;

    private void Awake()
    {
        raycastResults = new List<RaycastResult>();
        pointerEventData = new PointerEventData(null);
    }

    private void Update()
    {
        // 1 ~ 스킬 개수까지의 숫자 키를 눌러 스킬을 사용함.
        for (int i = 0; i < skillCooldownTests.Length; i++)
        {
            if (Input.GetKeyDown( (i + 1).ToString() ))
            {
                print("숫자 키 사용");

                // 누른 숫자 키에 따른 스킬 사용
                skillCooldownTests[i].StartCooldownTime();
            }
        }

        // 스킬 아이콘을 마우스로 클릭해서 스킬을 사용함.
        if (Input.GetMouseButtonDown(0))
        {
            // 원래 있던 RaycastResult들을 초기화하고
            raycastResults.Clear();

            // 클릭 이벤트의 데이터의 위치를 마우스 위치로 바꾸고
            pointerEventData.position = Input.mousePosition;
            graphicRaycaster.Raycast(pointerEventData, raycastResults); // 이벤트 데이터의 위치와 RaycastResult들을 저장함.

            // RaycastResult가 있을 때
            if (raycastResults.Count > 0)
            {
                // as SkillCooldownTest으로 형 변환을 시도해서 만약 스킬이 아닌 다른 UI를 눌렀다면 null이 저장되도록 함.
                SkillCooldownTest cool = raycastResults[0].gameObject.GetComponent<SkillCooldownTest>() as SkillCooldownTest;

                if (cool != null)
                {
                    print("마우스 사용");

                    cool.StartCooldownTime();
                }
            }
        }
    }
}
