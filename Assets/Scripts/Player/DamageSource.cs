using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSource : MonoBehaviour
{
    private int damageFromPlayer;
    private int damageToPlayer = 1;
    private SwitchPlayer switchPlayer;

    private void Start()
    {
        switchPlayer = GetComponent<SwitchPlayer>();
        if (switchPlayer == null)
        {
            Debug.LogError("SwitchPlayer script is missing on the object Player!");
        }
    }
    private void Update()
    {
        InitializeDamagePlayer();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<EnemyHealth>())
        {
            EnemyHealth enemyHealth = other.gameObject.GetComponent<EnemyHealth>();
            enemyHealth.TakeDamage(damageFromPlayer);
            Debug.Log("Attack " + damageFromPlayer);
            PlayerHealth playerHealth = GetComponent<PlayerHealth>();
            playerHealth.GetHit(damageToPlayer);
        }
    }

    private void InitializeDamagePlayer()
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
    }

    public int GetDamage()
    { 
        InitializeDamagePlayer();
        return damageFromPlayer;
    }
}
