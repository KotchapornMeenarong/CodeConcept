using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public enum GameMode { DragDrop, Quiz, Boss }

    [Header("Mode")]
    public GameMode gameMode = GameMode.Quiz;

    [Header("UI")]
    public GameObject victoryPanel;
    public GameObject defeatPanel;
    public Image[] hearts;

    [Header("Boss")]
    public BossManager bossManager;

    [Header("Score")]
    public TextMeshProUGUI scoreText;
    public int totalQuestions = 20;

    [Header("Normal Level")]
    public int totalRunes = 5;

    [Header("Level Unlock")]
    public string nextLevelKey;
    public string mainMapScene = "Main_C1";

    private int currentHealth = 3;
    private int correctCount = 0;
    private int answeredCount = 0;

    private bool gameEnded = false;
    private bool canClick = false;

    private HashSet<GameObject> countedRunes = new HashSet<GameObject>();

    void Update()
    {
        if (gameEnded && canClick)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                GoToMainMenu();
            }
        }
    }

    public void CheckAnswerCorrect(GameObject rune)
    {
        if (gameEnded) return;

        if (rune != null && countedRunes.Contains(rune)) return;
        if (rune != null) countedRunes.Add(rune);

        correctCount++;

        if (gameMode == GameMode.Boss && bossManager != null)
        {
            bossManager.OnCorrectAnswer(rune);
        }
        else
        {
            answeredCount++;
            if (answeredCount >= totalRunes)
                Victory();
        }
    }
    public void CheckAnswerCorrectNoScore(GameObject rune)
    {
        if (gameEnded) return;

        if (rune != null && countedRunes.Contains(rune)) return;
        if (rune != null) countedRunes.Add(rune);

        if (gameMode == GameMode.Boss && bossManager != null)
        {
            bossManager.OnCorrectAnswer(rune);
        }
        else
        {
            answeredCount++;
            if (answeredCount >= totalRunes)
                Victory();
        }
    }
    public void LoseHeart(GameObject rune)
    {
        if (gameEnded) return;

        currentHealth--;

        if (currentHealth >= 0 && currentHealth < hearts.Length)
            hearts[currentHealth].enabled = false;

        if (gameMode == GameMode.Quiz)
        {
            answeredCount++;
            if (answeredCount >= totalRunes)
                Victory();
        }
        else if (gameMode == GameMode.Boss && bossManager != null)
        {
            bossManager.OnWrongAnswer();
        }

        if (currentHealth <= 0)
            Defeat();
    }
    public void Victory()
    {
        if (gameEnded) return;

        if (scoreText != null)
        {
            if (gameMode == GameMode.Boss)
                scoreText.text = "Score: " + correctCount + " / " + totalQuestions;
            else
                scoreText.text = "Score: " + correctCount + " / " + totalRunes;
        }

        if (!string.IsNullOrEmpty(nextLevelKey))
        {
            PlayerPrefs.SetInt(nextLevelKey, 1);
            PlayerPrefs.Save();
            Debug.Log("[GameManager] Unlocked: " + nextLevelKey);
        }

        victoryPanel.SetActive(true);
        victoryPanel.transform.SetAsLastSibling();

        gameEnded = true;
        Invoke(nameof(EnableClick), 0.3f);
    }
    void Defeat()
    {
        if (gameEnded) return;

        defeatPanel.SetActive(true);
        defeatPanel.transform.SetAsLastSibling();

        gameEnded = true;
        Invoke(nameof(EnableClick), 0.3f);
    }

    void EnableClick() => canClick = true;
    void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMapScene);
    }

    public void NewGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    [Header("Pause")]
    public GameObject panelStop;

    public void ContinueGame()
    {
        if (panelStop != null)
            panelStop.SetActive(false);

        Time.timeScale = 1f;
    }
}