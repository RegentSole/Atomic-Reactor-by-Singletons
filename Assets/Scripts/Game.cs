using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Game.cs
public class Game : MonoBehaviour
{
    private static Game instance;
    public static Game Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<Game>();
                if (instance == null)
                {
                    GameObject go = new GameObject("Game");
                    instance = go.AddComponent<Game>();
                }
            }
            return instance;
        }
    }

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameTimer gameTimer;

    private ResourceButton[] resourceButtons;
    private bool isGameOver = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        resourceButtons = FindObjectsOfType<ResourceButton>();
    }

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // Останавливаем все кнопки
        foreach (var button in resourceButtons)
        {
            button.SetGameRunning(false);
        }

        // Останавливаем таймер
        if (gameTimer != null)
            gameTimer.StopTimer();

        // Показываем панель проигрыша
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}