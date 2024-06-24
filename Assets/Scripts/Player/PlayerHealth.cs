using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : Singleton<PlayerHealth>
{
    private int maxHealth;
    private int currentHealth;
    private float damageRecoveryTime = 1f;

    private SwitchPlayer switchPlayer;
    private Dictionary<int, int> pieceHealths = new Dictionary<int, int>(); // Dictionnaire pour stocker la vie de chaque pièce
    private bool canTakeDamage = true;

    void Start()
    {
        switchPlayer = GetComponent<SwitchPlayer>();

        // Initialisation de la santé maximale et courante pour chaque pièce
        for (int i = 0; i < switchPlayer.pieces.Length; i++)
        {
            InitializeMaxHealth(i);
            pieceHealths[i] = maxHealth;
        }

        UpdateHealthForCurrentPiece();
    }

    void Update()
    {
        UpdateHealthForCurrentPiece();
        UpdateHearths();
    }

    private void UpdateHealthForCurrentPiece()
    {
        int activePiece = switchPlayer.GetCurrentPieceIndex();
        InitializeMaxHealth(activePiece);
        currentHealth = pieceHealths[activePiece];
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    private void InitializeMaxHealth(int pieceIndex)
    {
        switch (pieceIndex)
        {
            case 0:
                maxHealth = 1;
                break;
            case 1:
                maxHealth = 2;
                break;
            case 2:
                maxHealth = 2;
                break;
            case 3:
                maxHealth = 5;
                break;
            case 4:
                maxHealth = 3;
                break;
            default:
                maxHealth = 1;
                break;
        }
    }

    public void GetHit(int damageAmount)
    {
        if (!canTakeDamage) { return; }

        if (UnityEngine.Random.Range(0, 2) == 0)
        {
            TakeDamage(damageAmount);
        }
        else { Debug.Log("Enemy miss"); }
    }

    private void TakeDamage(int damageAmount)
    {
        canTakeDamage = false;
        currentHealth -= damageAmount;
        Debug.Log(currentHealth + "/" + maxHealth);
        pieceHealths[switchPlayer.GetCurrentPieceIndex()] = currentHealth;

        StartCoroutine(DamageRecoveryRoutine());
        UpdateHearths();
        CheckIfPlayerDeath();
    }

    public bool Sinking() {
        TakeDamage(1);
        return currentHealth < 1;
    }

    private void CheckIfPlayerDeath()
    {
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Debug.Log("Player death");
            int activePieceIndex = switchPlayer.GetCurrentPieceIndex();

            if (activePieceIndex >= 0 && activePieceIndex < switchPlayer.pieces.Length)
            {
                GameObject activePieceObject = switchPlayer.pieces[activePieceIndex];

                if (activePieceObject != null)
                {
                    bool pieceSwitched = false;
                    for (int i = 0; i < switchPlayer.pieces.Length; i++)
                    {
                        if (i != activePieceIndex && switchPlayer.pieces[i] != null)
                        {
                            switchPlayer.SwitchToPiece(i);
                            pieceSwitched = true;
                            break;
                        }
                    }

                    if (!pieceSwitched)
                    {
                        SceneManager.LoadScene("Defeat");
                    }
                    else
                    {
                        Destroy(activePieceObject);
                    }
                }
            }
        }
    }

    private IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(damageRecoveryTime);
        canTakeDamage = true;
    }

    private void UpdateHearths()
    {
        /*if (hearths == null)
        {
            hearths = GameObject.Find("Hearths").GetComponent<Slider>();
        }

        hearths.maxValue = maxHealth;
        hearths.value = currentHealth;
        */
    }
}
