using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HearthManagement : MonoBehaviour
{
    public PlayerHealth playerHealth;
    private int hearth;

    void Start() {
        playerHealth = GameObject.FindWithTag("Player").GetComponent<Player>().GetComponent<PlayerHealth>();
    }
    
    void Update()
    {
        hearth = playerHealth.GetHealth();
        
        for (int i = 0 ; i < 5 ; i++)
        {
            if (i < hearth) { this.transform.GetChild(i).gameObject.SetActive(true); }
            else { this.transform.GetChild(i).gameObject.SetActive(false); }
            
        }
    }
}
