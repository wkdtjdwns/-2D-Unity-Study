using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogSystem : MonoBehaviour
{
	// 추가한 부분
	[SerializeField]
	private int branch;
	[SerializeField]
	private DialogDb dialogDb;
    // 추가한 부분

    [SerializeField]
	private	Speaker[] speakers; // 대화에 참여하는 캐릭터들의 UI 배열
	[SerializeField]
	private	DialogData[] dialogs; // 현재 분기의 대사 목록 배열
	[SerializeField]
	private	bool is_auto_start = true; // 자동 시작 여부
	private	bool is_first = true; // 최초 1회만 호출하기 위한 변수
	private	int	current_dialog_index = -1; // 현재 대사 순번
	private	int	current_speaker_index = 0; // 현재 말을 하는 화자(Speaker)의 speakers 배열 순번
	private	float typing_speed = 0.1f; // 텍스트 타이핑 효과의 재생 속도
	private	bool is_typing_effect = false;	// 텍스트 타이핑 효과를 재생중인지

	private void Awake()
	{
        // 추가한 부분
        int index = 0;

		// Excel 전체 데이터를 불러옴.
        for (int i = 0; i < dialogDb.Entities.Count; ++i)
        {
			// 현재 분기에 해당하는 Excel 데이터를 가져옴.
            if (dialogDb.Entities[i].branch == branch)
			{
				dialogs[index].name = dialogDb.Entities[i].name;
                dialogs[index].dialogue = dialogDb.Entities[i].dialog;
				index++;
            }
        }
        // 추가한 부분

        Setup();
	}

	private void Setup()
	{
		// 모든 대화 관련 게임오브젝트 비활성화
		for ( int i = 0; i < speakers.Length; ++ i )
		{
			SetActiveObjects(speakers[i], false);

			// 캐릭터 이미지는 보이도록 설정
			speakers[i].sprite_renderer.gameObject.SetActive(true);
		}
	}

	public bool UpdateDialog()
	{
		// 대사 분기가 시작될 때 1회만 호출
		if ( is_first == true )
		{
			// 초기화. 캐릭터 이미지는 활성화하고, 대사 관련 UI는 모두 비활성화
			Setup();

			// 자동 재생(is_auto_start=true)으로 설정되어 있으면 첫 번째 대사 재생
			if ( is_auto_start ) SetNextDialog();

			is_first = false;
		}

		if ( Input.GetMouseButtonDown(0) )
		{
			// 텍스트 타이핑 효과를 재생중일때 마우스 왼쪽 클릭하면 타이핑 효과 종료
			if ( is_typing_effect == true )
			{
				is_typing_effect = false;
				
				// 타이핑 효과를 중지하고, 현재 대사 전체를 출력함
				StopCoroutine("OnTypingText");

				speakers[current_speaker_index].dialogue_text.text = dialogs[current_dialog_index].dialogue;
				
				// 대사가 완료되었을 때 출력되는 커서 활성화
				speakers[current_speaker_index].arrow_object.SetActive(true);

				return false;
			}

			// 대사가 남아있을 경우 다음 대사 진행
			if ( dialogs.Length > current_dialog_index + 1 )
			{
				SetNextDialog();
			}
			// 대사가 더 이상 없을 경우 모든 오브젝트를 비활성화하고 true 반환
			else
			{
				// 현재 대화에 참여했던 모든 캐릭터, 대화 관련 UI를 보이지 않게 비활성화
				for ( int i = 0; i < speakers.Length; ++ i )
				{
					SetActiveObjects(speakers[i], false);

					// SetActiveObjects()에 캐릭터 이미지를 보이지 않게 하는 부분이 없기 때문에 별도로 호출
					speakers[i].sprite_renderer.gameObject.SetActive(false);
				}

				return true;
			}
		}

		return false;
	}

	private void SetNextDialog()
	{
		// 이전 화자의 대화 관련 오브젝트 비활성화
		SetActiveObjects(speakers[current_speaker_index], false);

		// 다음 대사를 진행하도록 
		current_dialog_index ++;

		// 현재 화자 순번 설정
		current_speaker_index = dialogs[current_dialog_index].speaker_index;

		// 현재 화자의 대화 관련 오브젝트 활성화
		SetActiveObjects(speakers[current_speaker_index], true);

		// 현재 화자 이름 텍스트 설정
		speakers[current_speaker_index].name_text.text = dialogs[current_dialog_index].name;
		
		// 현재 화자의 대사 텍스트 설정
		// speakers[current_speaker_index].dialogue_text.text = dialogs[current_dialog_index].dialogue;
		StartCoroutine("OnTypingText");
	}

	private void SetActiveObjects(Speaker speaker, bool visible)
	{
		speaker.image_dialog.gameObject.SetActive(visible);
		speaker.name_text.gameObject.SetActive(visible);
		speaker.dialogue_text.gameObject.SetActive(visible);

		// 화살표는 대사가 종료되었을 때만 활성화하기 때문에 항상 false
		speaker.arrow_object.SetActive(false);

		// 캐릭터 알파 값 변경
		Color color = speaker.sprite_renderer.color;
		color.a = visible == true ? 1 : 0.2f;
		speaker.sprite_renderer.color = color;
	}

	private IEnumerator OnTypingText()
	{
		int index = 0;
		
		is_typing_effect = true;

		// 텍스트를 한글자씩 타이핑치듯 재생
		while ( index < dialogs[current_dialog_index].dialogue.Length )
		{
			speakers[current_speaker_index].dialogue_text.text = dialogs[current_dialog_index].dialogue.Substring(0, index);

			index ++;
		
			yield return new WaitForSeconds(typing_speed);
		}

		is_typing_effect = false;

		// 대사가 완료되었을 때 출력되는 커서 활성화
		speakers[current_speaker_index].arrow_object.SetActive(true);
	}
}

[System.Serializable]
public struct Speaker
{
	public SpriteRenderer sprite_renderer;	// 캐릭터 이미지 (청자/화자 알파값 제어)
	public Image image_dialog; // 대화창 Image UI
	public Text name_text; // 현재 대사중인 캐릭터 이름 출력 Text UI
	public Text dialogue_text; // 현재 대사 출력 Text UI
	public GameObject arrow_object; // 대사가 완료되었을 때 출력되는 커서 오브젝트
}

[System.Serializable]
public struct DialogData
{
	public int speaker_index; // 이름과 대사를 출력할 현재 DialogSystem의 speakers 배열 순번
	public string name; // 캐릭터 이름
	
	[TextArea(3, 5)]
	public string dialogue; // 대사
}