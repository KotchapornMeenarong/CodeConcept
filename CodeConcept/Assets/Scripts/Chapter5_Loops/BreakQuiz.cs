using UnityEngine;

public class BreakQuiz : MonoBehaviour
{
    [Header("โจทย์ทั้ง 5 ข้อ")]
    public BreakQuizItem[] items;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        foreach (BreakQuizItem item in items)
            item.gameObject.SetActive(true);
    }
}