using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillCooldownTest : MonoBehaviour
{
    [SerializeField] private Text skillInfoText;
    [SerializeField] private Text skillCooldownText;
    [SerializeField] private Image skillCooldownIamge;
    [SerializeField] private string skillName;
    [SerializeField] private float maxCooldownTime;

    private float curCooldownTime;
    private bool isCooldown;

    private void Awake()
    {
        SetCooldownIs(false);
    }

    public void StartCooldownTime()
    {
        // 이미 스킬을 사용해서 쿨타임이 남아있으면 실행 X
        if (isCooldown)
        {
            skillInfoText.text = string.Format("{0} CooldownTime : {1}", skillName, curCooldownTime.ToString("F1"));
            return;
        }

        skillInfoText.text = $"Use Skill : {skillName}";

        StartCoroutine(OnCooldownTime(maxCooldownTime));
    }

    private IEnumerator OnCooldownTime(float maxCooldownTime)
    {
        // 현재 쿨타임을 초기화 해주고
        curCooldownTime = maxCooldownTime;

        SetCooldownIs(true);

        // 현재 쿨타임이 0이 될 때까지 반복
        while (curCooldownTime > 0)
        {
            // 쿨타임 감소
            curCooldownTime -= Time.deltaTime;

            // Image UI의 fillAmount를 조절해서 채워지는 모양으로 설정함.
            skillCooldownIamge.fillAmount = curCooldownTime / maxCooldownTime;

            // 쿨타임 Text의 text를 바꿔줌.
            skillCooldownText.text = curCooldownTime.ToString("F1");

            yield return null;
        }

        SetCooldownIs(false);
    }

    private void SetCooldownIs(bool boolean)
    {
        // 현재 쿨다운 상태인지, 쿨타임 텍스트를 보이게 할지, 쿨타임 이미지를 보이게 할지 설정함.
        isCooldown = boolean;
        skillCooldownText.enabled = boolean;
        skillCooldownIamge.enabled = boolean;
    }
}
