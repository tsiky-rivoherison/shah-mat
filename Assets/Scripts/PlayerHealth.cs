using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private int maxHealth;
    private int currentHealth;
    private float damageRecoveryTime = 1f;

    private SwitchPlayer switchPlayer;
    //private Slider hearths;
    private bool canTakeDamage = true;

    void Start()
    {
        switchPlayer = GetComponent<SwitchPlayer>();
    }

    void Update()
    {
        InitializeMaxHealth();
        currentHealth = maxHealth;
        UpdateHearths();
        //Debug.Log(currentHealth + "/" + maxHealth);
    }

    public int GetHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    private void InitializeMaxHealth()
    {
        int activePieace = switchPlayer.GetCurrentPieceIndex();
        switch (activePieace)
        {
            case 0:
                maxHealth = 1;
                break;
            case 1:
                maxHealth = 3;
                break;
            case 2:
                maxHealth = 3;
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

    public void TakeDamage(int damageAmount) {
        if (!canTakeDamage) { return;}
        canTakeDamage = false;
        currentHealth -= damageAmount;
        StartCoroutine(DamageRecoveryRoutine());
        UpdateHearths();
        CheckIfPlayerDeath();
    }

    private void CheckIfPlayerDeath ()
    {
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Debug.Log("Player death");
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
