using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AttackUI : MonoBehaviour
{
    private SwitchPlayer switchPlayer;
    private int damageFromPlayer;

    void Start() {
        switchPlayer = GameObject.FindWithTag("Player").GetComponent<Player>().GetComponent<SwitchPlayer>();
    }

    void Update()
    {
        int activePiece = switchPlayer.GetCurrentPieceIndex();

        switch (activePiece)
        {
            case 0: // Pawn
                damageFromPlayer = 1;
                break;
            case 1: // Bishop
                damageFromPlayer = 3;
                break;
            case 2: // Knight
                damageFromPlayer = 3;
                break;
            case 3: // Rook
                damageFromPlayer = 2;
                break;
            case 4: // Queen
                damageFromPlayer = 4;
                break;
            default:
                damageFromPlayer = 1;
                break;
        }

        Transform childTransform = transform.GetChild(1);
        TextMeshProUGUI textMeshPro = childTransform.GetComponent<TextMeshProUGUI>();
        textMeshPro.text = damageFromPlayer.ToString();
    }
}
