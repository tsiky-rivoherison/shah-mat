using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyKing : MonoBehaviour
{
    // Nom de la scène à charger
    public string sceneToLoad;
    public string SceneTransitionName;

    // Cette méthode est appelée lorsqu'un autre collider entre dans le trigger collider attaché à ce GameObject
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Vérifie si l'objet en collision a le tag "Player"
        if (collision.gameObject.CompareTag("Player"))
        {
            // Charge la nouvelle scène
            SceneManager.LoadScene(sceneToLoad);
            SceneManagement.Instance.SetTransitionName(SceneTransitionName);
        }
    }
}
