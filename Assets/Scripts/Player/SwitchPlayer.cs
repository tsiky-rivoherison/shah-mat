using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchPlayer : MonoBehaviour
{
    public GameObject[] pieces;
    private int currentPieceIndex = 0;

    void Start()
    {
        for (int i = 0; i < pieces.Length; i++)
        {
            pieces[i].SetActive(i == currentPieceIndex);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SwitchToPiece(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            SwitchToPiece(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            SwitchToPiece(2);
        else if (Input.GetKeyDown(KeyCode.Alpha4))
            SwitchToPiece(3);
        else if (Input.GetKeyDown(KeyCode.Alpha5))
            SwitchToPiece(4);
    }

    public void SwitchToPiece(int newPieceIndex)
    {
        if (newPieceIndex < 0 || newPieceIndex >= pieces.Length || newPieceIndex == currentPieceIndex)
        {
            return;
        }

        if(pieces[newPieceIndex] != null)
        {
            pieces[currentPieceIndex].SetActive(false);

            pieces[newPieceIndex].SetActive(true);
        
            currentPieceIndex = newPieceIndex;

        }
    }

    public int GetCurrentPieceIndex()
    {
        return currentPieceIndex;
    }
}
