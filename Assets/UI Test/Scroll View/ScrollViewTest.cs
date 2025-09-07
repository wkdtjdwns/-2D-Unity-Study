using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollViewTest : MonoBehaviour
{
    [SerializeField] Text text;

    public void OnScrollRectEvent(Vector2 position)
    {
        // text º¯¼öÀÇ text (±Û¾¾)¸¦ ¹Ù²Þ
        text.text = $"Scrollbar Position : {position}";
    }
}
