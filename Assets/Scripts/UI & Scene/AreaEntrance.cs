using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaEntrance : MonoBehaviour
{
    // Start is called before the first frame update
    public string transitionName;
    public Player player;

    private void Start()
    {
        if (transitionName == SceneManagement.Instance.SceneTransitionName) {
            player.transform.position = this.transform.position;
            UIFade.Instance.FadeToWhite();            
        }
    }
}
