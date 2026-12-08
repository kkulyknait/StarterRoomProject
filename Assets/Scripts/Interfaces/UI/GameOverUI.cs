using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private FloatVariable clearTime;
    [SerializeField] private FloatVariable bestTime;
    [SerializeField] private GameObject firstSelected;

    private void Start()
    {
        panel.SetActive(false);
    }

    public void Show()
    {
        resultText.text = $"Cleared in {clearTime.Value:F1} s\nBest {bestTime.Value:F1}s";
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(firstSelected);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void Quit() 
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
#endif
    }

}
