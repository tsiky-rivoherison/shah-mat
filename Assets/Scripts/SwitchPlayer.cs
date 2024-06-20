using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchPlayer : MonoBehaviour
{
    public GameObject[] pieces; // Array to hold the different pieces
    private int currentPieceIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        // Ensure only the first piece is active at start
        for (int i = 0; i < pieces.Length; i++)
        {
            pieces[i].SetActive(i == currentPieceIndex);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Just for testing: cycle through pieces when pressing numbers 1 to 5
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

    void SwitchToPiece(int newPieceIndex)
    {
        if (newPieceIndex < 0 || newPieceIndex >= pieces.Length || newPieceIndex == currentPieceIndex)
        {
            return;
        }

        // Deactivate current piece
        pieces[currentPieceIndex].SetActive(false);

        // Activate new piece
        pieces[newPieceIndex].SetActive(true);

        // Update current piece index
        currentPieceIndex = newPieceIndex;
    }

    public int GetCurrentPieceIndex()
    {
        return currentPieceIndex;
    }

}
