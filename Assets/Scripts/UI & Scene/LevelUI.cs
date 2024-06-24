using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private float shrinkDuration = 1.0f;
    [SerializeField] private Vector3 targetPosition = new Vector3(0, 100, 0);
    [SerializeField] private float targetFontSize = 10;

    private Vector3 initialPosition;
    private float initialFontSize;
    private string sceneName;

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        InitializeUI();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeUI();
    }

    void InitializeUI()
    {
        sceneName = SceneManager.GetActiveScene().name;
        levelText.text = sceneName;

        initialPosition = levelText.rectTransform.anchoredPosition;
        initialFontSize = levelText.fontSize;

        StartCoroutine(ShrinkAndMoveText());
    }

    IEnumerator ShrinkAndMoveText()
    {
        yield return new WaitForSeconds(2f);

        float elapsedTime = 0;

        while (elapsedTime < shrinkDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / shrinkDuration);

            levelText.rectTransform.anchoredPosition = Vector3.Lerp(initialPosition, targetPosition, t);
            levelText.fontSize = Mathf.Lerp(initialFontSize, targetFontSize, t);

            yield return null;
        }

        levelText.rectTransform.anchoredPosition = targetPosition;
        levelText.fontSize = targetFontSize;
    }
}
