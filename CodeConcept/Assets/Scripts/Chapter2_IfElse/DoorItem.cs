using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DoorItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI conditionText;
    public Image doorImage;
    public Button btnOpen;
    public Button btnClose;

    [Header("Sprites")]
    public Sprite spriteNormal;
    public Sprite spriteOpen;
    public Sprite spriteLocked;

    [Header("Mode")]
    public bool showElse = false;

    [Header("Feedback Colors")]
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    private int varValue;
    private int threshold;
    private string op;

    private bool conditionIsTrue;
    private bool ifActionIsOpen;
    private bool correctAnswerIsOpen;

    private bool answered = false;
    private GameManager gameManager;

    public void Setup(GameManager gm)
    {
        gameManager = gm;
        GenerateCondition();
        ResetVisual();

        btnOpen.onClick.RemoveAllListeners();
        btnClose.onClick.RemoveAllListeners();
        btnOpen.onClick.AddListener(() => Answer(true));
        btnClose.onClick.AddListener(() => Answer(false));
    }

    void GenerateCondition()
    {
        varValue = Random.Range(1, 15);
        threshold = Random.Range(1, 15);

        string[] ops = { ">", ">=", "<", "<=", "==" };
        op = ops[Random.Range(0, ops.Length)];

        conditionIsTrue = Evaluate(varValue, threshold, op);

        if (showElse)
        {
            ifActionIsOpen = Random.value > 0.5f;

            correctAnswerIsOpen = conditionIsTrue ? ifActionIsOpen : !ifActionIsOpen;

            string ifResult = ifActionIsOpen ? "Open the door" : "Close the door";
            string elseResult = ifActionIsOpen ? "Close the door" : "Open the door";

            conditionText.text =
                "mana = " + varValue + "\n" +
                "if (mana " + op + " " + threshold + ")\n" +
                "  → " + ifResult + "\n" +
                "else\n" +
                "  → " + elseResult;
        }
        else
        {
            correctAnswerIsOpen = conditionIsTrue;

            conditionText.text =
                "mana = " + varValue + "\n" +
                "if (mana " + op + " " + threshold + ")" + "\n" +
                "→ Open the door" ;
        }
    }

    bool Evaluate(int a, int b, string oper)
    {
        switch (oper)
        {
            case ">": return a > b;
            case ">=": return a >= b;
            case "<": return a < b;
            case "<=": return a <= b;
            case "==": return a == b;
        }
        return false;
    }

    void Answer(bool playerSaysOpen)
    {
        if (answered) return;
        answered = true;

        btnOpen.interactable = false;
        btnClose.interactable = false;

        if (playerSaysOpen == correctAnswerIsOpen)
        {
            doorImage.sprite = playerSaysOpen ? spriteOpen : spriteLocked;

            Button correctBtn = playerSaysOpen ? btnOpen : btnClose;
            correctBtn.image.color = colorCorrect;

            gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {
            doorImage.sprite = spriteLocked;

            Button wrongBtn = playerSaysOpen ? btnOpen : btnClose;
            wrongBtn.image.color = colorWrong;

            Button correctBtn = correctAnswerIsOpen ? btnOpen : btnClose;
            correctBtn.image.color = Color.black;

            gameManager.LoseHeart(gameObject);
        }
    }

    void ResetVisual()
    {
        if (spriteNormal != null)
            doorImage.sprite = spriteNormal;

        btnOpen.interactable = true;
        btnClose.interactable = true;

        btnOpen.image.color = Color.white;
        btnClose.image.color = Color.white;

        answered = false;
    }

    public string GetHint()
    {
        string condResult = conditionIsTrue ? "จริง" : "เท็จ";
        string action = correctAnswerIsOpen ? "เปิดประตู" : "ประตูปิด";

        return "mana = " + varValue + "  →  " +
               varValue + " " + op + " " + threshold +
               " เป็น " + condResult +
               "  →  " + action;
    }

    public bool IsAnswered() => answered;
}