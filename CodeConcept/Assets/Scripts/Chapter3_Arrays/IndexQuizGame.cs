using UnityEngine;

public class IndexQuizGame : MonoBehaviour
{
    [Header("โจทย์ทั้ง 5 ข้อ")]
    public IndexQuizItem[] items;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        foreach (IndexQuizItem item in items)
        {
            item.gameObject.SetActive(true);
        }
    }
}