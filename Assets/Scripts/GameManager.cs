using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Text timerText;       // текст таймера
    public GameObject winPanel;  // панель победы
    public GameObject losePanel; // панель поражения

    [Header("Game Settings")]
    public float levelTime = 30f;  // время на уровень (сек)

    private float currentTime;
    private int totalObjects;
    private int eatenObjects;

    void Start()
    {
        currentTime = levelTime;

        // считаем сколько всего объектов в сцене с тегом "Eatable"
        totalObjects = GameObject.FindGameObjectsWithTag("Eatable").Length;

        // выключаем панели
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    void Update()
    {
        // уменьшаем время
        currentTime -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.Ceil(currentTime);

        // проверяем конец времени
        if (currentTime <= 0f)
        {
            Lose();
        }

        // проверяем победу
        if (eatenObjects >= totalObjects)
        {
            Win();
        }
    }

    // метод для вызова из HoleController
    public void ObjectEaten()
    {
        eatenObjects++;
    }

    void Win()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f; // ставим паузу
    }

    void Lose()
    {
        losePanel.SetActive(true);
        Time.timeScale = 0f; // ставим паузу
    }

    // кнопка "Рестарт"
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
