using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game has quit");
    }

    public void ManageMusic(AudioSource music)
    {
        if (music.isPlaying) {music.Stop();}
        else {music.Play();}
    }
}
