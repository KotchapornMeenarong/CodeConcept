using UnityEngine;

public class ChargeQuiz : MonoBehaviour
{
    [Header("โจทย์ทั้ง 5 ข้อ")]
    public ChargeQuizItem[] items;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        foreach (ChargeQuizItem item in items)
            item.gameObject.SetActive(true);
    }
}