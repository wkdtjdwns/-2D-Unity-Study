using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExcelAsset]
public class DialogDb : ScriptableObject
{
    /*
	 * 처음 생성하면 아래와 같은 주석이 생기는 데, 첫번 째 주석을 해제하고
	 * <EntityType>을 이전에 만든 직렬화 클래스로 바꿔주면 됨.
	 * //public List<EntityType> 시트명; // Replace 'EntityType' to an actual type that is serializable.
	 */

    /* List의 변수명은 무조건 Excel 파일의 시트 이름과 동일해야 함. (생성할 때 똑같이 생성해주긴 함)
     * 
     * 만약 시트가 2개 이상일 경우
     * public List<DialogDBEntity> Entities;
     * public List<DialogDBEntity> Entities02;
     * 와 같이 선언해서 각 시트에 있는 데이터에 접근할 수 있음.
     */

    public List<DialogDBEntity> Entities; // Replace 'EntityType' to an actual type that is serializable.
}