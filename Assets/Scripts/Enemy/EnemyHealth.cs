using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private int startingHealth = 9;

    private int currentHealth;

    private void Start()
    {
        currentHealth = startingHealth;
    }

    public void TakeDamage(int damage)
    {
        if (UnityEngine.Random.Range(0, 3) == 0)
        {
            currentHealth -= damage;
            Debug.Log(damage + "(" + currentHealth + "/" + startingHealth + ")");
            DetectDeath();
        }
        else {Debug.Log("Player miss"); }
        
    }

    private void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
