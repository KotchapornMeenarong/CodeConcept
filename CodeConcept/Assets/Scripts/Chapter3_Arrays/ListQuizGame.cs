using UnityEngine;

public class ListQuizGame : MonoBehaviour
{
    [Header("โจทย์ทั้ง 5 ข้อ")]
    public ListQuizItem[] items;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        foreach (ListQuizItem item in items)
            item.gameObject.SetActive(true);
    }
}