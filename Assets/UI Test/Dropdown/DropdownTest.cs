using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DropdownTest : MonoBehaviour
{
    [SerializeField] private Dropdown dropdown;
    private string[] classArray = new string[5] { "Warrior", "Mage", "Berserker", "Archer", "Necromancer" };

    private void Awake()
    {
        // 현재 dropdown에 있는 모든 옵션을 제거함.
        dropdown.ClearOptions();

        // 새로운 옵션 설정을 위해서 List로 OptionData를 생성함. (OptionData라는 클래스가 따로 있음.)
        List<Dropdown.OptionData> optionList = new List<Dropdown.OptionData>();

        // classArray 배열에 있는 모든 문자열 데이터를 불러와서 저장함. (foreach 사용)
        foreach(string str in classArray)
        {
            optionList.Add(new Dropdown.OptionData(str));
        }
        
        // 위에서 생성한 optionList를 dropdown의 옵션 값에 추가함
        dropdown.AddOptions(optionList);

        // 현재 dropdwon에 선택된 옵션을 0으로 설정함. (초기화)
        dropdown.value = 0;
    }
}
