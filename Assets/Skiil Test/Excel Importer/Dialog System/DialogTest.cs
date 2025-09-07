using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogTest : MonoBehaviour
{
	/*
	 * 이 스크립트가 실행하는 것
	 * 
	 * 1. Dialog System 01의 대사 분기 실행
	 * 2. 5-4-3-2-1 카운트 다운
	 * 3. Dialog System 02의 대사 분기 실행
	 * 4. "The End" 출력 후 2초 뒤 유니티 에디터 종료
	 */


	[SerializeField]
	private	DialogSystem dialog_system_01;
	[SerializeField]
	private	Text text_count_down;
	[SerializeField]
	private	DialogSystem dialog_system_02;

	private IEnumerator Start()
	{
		text_count_down.gameObject.SetActive(false);

		// 첫 번째 대사 분기 시작
		yield return new WaitUntil(()=>dialog_system_01.UpdateDialog());

		// 대사 분기 사이에 원하는 행동을 추가할 수 있음
		// 캐릭터를 움직이거나 아이템을 획득하는 등 / 현재는 5-4-3-2-1 카운트 다운 실행
		text_count_down.gameObject.SetActive(true);
		int count = 5;

		while ( count > 0 )
		{
			text_count_down.text = count.ToString();
			count --;

			yield return new WaitForSeconds(1);
		}

		text_count_down.gameObject.SetActive(false);

		// 두 번째 대사 분기 시작
		yield return new WaitUntil(()=>dialog_system_02.UpdateDialog());

		text_count_down.gameObject.SetActive(true);
		text_count_down.text = "The End";

		yield return new WaitForSeconds(2);

		UnityEditor.EditorApplication.ExitPlaymode();
	}
}

