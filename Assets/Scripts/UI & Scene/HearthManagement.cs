using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HearthManagement : Singleton<HearthManagement>
{
    public PlayerHealth playerHealth;
    private int hearth;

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
