using UnityEngine;

public class StepQuiz : MonoBehaviour
{
    [Header("โจทย์ทั้ง 5 ข้อ")]
    public StepQuizItem[] items;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        foreach (StepQuizItem item in items)
            item.gameObject.SetActive(true);
    }
}