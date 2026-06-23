using UnityEngine;

public class EnergyQuiz : MonoBehaviour
{
    [Header("โจทย์ทั้ง 5 ข้อ")]
    public EnergyQuizItem[] items;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        foreach (EnergyQuizItem item in items)
            item.gameObject.SetActive(true);
    }
}