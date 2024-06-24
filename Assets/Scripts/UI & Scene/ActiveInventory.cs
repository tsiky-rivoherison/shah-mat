using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveInventory : MonoBehaviour
{
    private SwitchPlayer switchPlayer;
    private int currentPieceIndex = 0;

    void Start() {
        switchPlayer = GameObject.FindWithTag("Player").GetComponent<Player>().GetComponent<SwitchPlayer>();
        if(switchPlayer == null)
        {
            Debug.LogWarning("Missing switch");
        }
    }

    void Update()
    {
        currentPieceIndex = switchPlayer.GetCurrentPieceIndex();
        foreach (Transform inventorySlot in this.transform)
        {
            inventorySlot.GetChild(0).gameObject.SetActive(false);
        }

        this.transform.GetChild(currentPieceIndex).GetChild(0).gameObject.SetActive(true);

        foreach (Transform inventorySlot in this.transform)
        {
            inventorySlot.GetChild(1).gameObject.SetActive(false);
        }

        int i = 0;
        foreach (GameObject piece in switchPlayer.pieces)
        {
            if (piece != null)
            {
                this.transform.GetChild(i).GetChild(1).gameObject.SetActive(true);
            }
            i++;
        }
    }
}
