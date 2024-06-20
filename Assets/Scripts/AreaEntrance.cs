using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaEntrance : MonoBehaviour
{
    // Start is called before the first frame update
    public string transitionName;

    private void Start()
    {
        if (transitionName == SceneManagement.Instance.SceneTransitionName) {
            Player.Instance.transform.position = this.transform.position;
        }
    }
}
