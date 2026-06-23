using UnityEngine;
using UnityEngine.UI;

public class BossManager : MonoBehaviour
{
    public GameObject[] phases;
    public GameManager gameManager;

    public GameManager.GameMode[] phaseTypes;

    public int runesPerPhase = 5;

    private int currentPhase = 0;
    private int answeredInPhase = 0;

    [Header("Background")]
    public Image backgroundImage;
    public Sprite[] backgroundSprites;


    void Start()
    {
        ShowPhase(0);
    }

    void ShowPhase(int index)
    {
        for (int i = 0; i < phases.Length; i++)
            phases[i].SetActive(i == index);

        answeredInPhase = 0;

        if (backgroundImage != null &&
            backgroundSprites != null &&
            index < backgroundSprites.Length &&
            backgroundSprites[index] != null)
        {
            backgroundImage.sprite = backgroundSprites[index];
        }

        Debug.Log("=== Start Phase: " + index + " | Type: " + GetCurrentPhaseType() + " ===");
    }

    GameManager.GameMode GetCurrentPhaseType()
    {
        if (phaseTypes != null && currentPhase < phaseTypes.Length)
            return phaseTypes[currentPhase];

        return GameManager.GameMode.Quiz;
    }

    public void OnCorrectAnswer(GameObject rune)
    {
        answeredInPhase++;
        Debug.Log("[Boss] ถูก | phase answered: " + answeredInPhase + " / " + runesPerPhase);

        if (answeredInPhase >= runesPerPhase)
            NextPhase();
    }

    public void OnWrongAnswer()
    {
        GameManager.GameMode type = GetCurrentPhaseType();

        if (type == GameManager.GameMode.DragDrop)
        {
            Debug.Log("[Boss] ผิด (DragDrop) → ไม่นับ");
            return;
        }

        answeredInPhase++;
        Debug.Log("[Boss] ผิด (Quiz) | phase answered: " + answeredInPhase + " / " + runesPerPhase);

        if (answeredInPhase >= runesPerPhase)
            NextPhase();
    }

    void NextPhase()
    {
        currentPhase++;
        Debug.Log("[Boss] → Next Phase: " + currentPhase);

        if (currentPhase >= phases.Length)
            gameManager.Victory();
        else
            ShowPhase(currentPhase);
    }
}