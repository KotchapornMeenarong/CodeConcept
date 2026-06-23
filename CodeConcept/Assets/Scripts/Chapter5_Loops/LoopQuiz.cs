using UnityEngine;

public class LoopQuiz : MonoBehaviour
{
    [Header("โจทย์ทั้ง 5 ข้อ")]
    public LoopQuizItem[] items;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        foreach (LoopQuizItem item in items)
            item.gameObject.SetActive(true);
    }
}