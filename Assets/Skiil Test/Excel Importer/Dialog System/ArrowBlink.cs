using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ArrowBlink : MonoBehaviour
{
	[SerializeField]
	private	float fade_time; // 페이드 되는 시간
	private	Image fade_image;	// 페이드 효과에 사용되는 Image UI

	private void Awake()
	{
		fade_image = GetComponent<Image>();
	}

	private void OnEnable()
	{
		// Fade 효과를 In -> Out을 무한 반복함
		StartCoroutine("FadeInOut");
	}

	private void OnDisable()
	{
		StopCoroutine("FadeInOut");
	}

	private IEnumerator FadeInOut()
	{
		while ( true )
		{
			yield return StartCoroutine(Fade(1, 0)); // Fade In

			yield return StartCoroutine(Fade(0, 1)); // Fade Out
		}
	}

	private IEnumerator Fade(float start, float end)
	{
		float current = 0;
		float percent = 0;

		while ( percent < 1 )
		{
			current += Time.deltaTime;
			percent = current / fade_time;

			// fade_image의 a(알파)값을 천천히 변경함
			Color color		= fade_image.color;
			color.a			= Mathf.Lerp(start, end, percent);
			fade_image.color	= color;

			yield return null;
		}
	}
}

