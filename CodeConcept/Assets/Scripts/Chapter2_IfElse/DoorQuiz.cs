using UnityEngine;

public class DoorQuiz : MonoBehaviour
{
    [Header("ประตูทั้ง 5 บาน")]
    public DoorItem[] doors;

    [Header("Manager")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogError("[DoorQuiz] ไม่พบ GameManager ใน Scene!");
            return;
        }

        foreach (DoorItem door in doors)
        {
            door.gameObject.SetActive(true);
            door.Setup(gameManager);
        }
    }
}