using UnityEngine;

public class NestedIfQuiz : MonoBehaviour
{
    [Header("โจทย์ทั้ง 5 ข้อ")]
    public NestedIfItem[] items;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogError("[NestedIfQuiz] ไม่พบ GameManager ใน Scene!");
            return;
        }

        foreach (NestedIfItem item in items)
        {
            item.gameObject.SetActive(true);
            item.Setup(gameManager);
        }
    }
}