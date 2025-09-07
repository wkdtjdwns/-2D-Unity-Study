using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoulettePiece : MonoBehaviour
{
    [SerializeField] private Image imageIcon;
    [SerializeField] private TextMeshProUGUI textDescriotion;

    public void Setup(RoulettePieceData pieceData)
    {
        imageIcon.sprite = pieceData.icon;
        textDescriotion.text = pieceData.description;
    }
}
