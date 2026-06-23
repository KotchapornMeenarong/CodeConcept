using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RuneQuizCodeTF : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    public Button btnTrue;
    public Button btnFalse;

    public GameManager gameManager;

    [Header("Hint")]
    public HintManager hintManager;

    private bool isCorrect;
    private bool answered = false;

    private int realAnswerValue;

    void Start()
    {
        GenerateQuestion();
    }

    void GenerateQuestion()
    {
        int mode = Random.Range(0, 2);

        if (mode == 0)
            GenerateSingleVar();
        else
            GenerateDoubleVar();
    }

    void GenerateSingleVar()
    {
        int a = Random.Range(1, 10);
        int b = Random.Range(1, 10);

        string[] ops = { "+", "-", "*", "/" };
        string op = ops[Random.Range(0, ops.Length)];

        int x = CalculateInt(a, b, op);
        realAnswerValue = x;

        bool makeCorrect = Random.value > 0.5f;
        int shown = x;

        if (!makeCorrect)
            shown += Random.Range(1, 4);

        isCorrect = (x == shown);

        questionText.text =
            "int x = " + a + " " + op + " " + b + ";\n" +
            "x == " + shown;
    }

    void GenerateDoubleVar()
    {
        int x = Random.Range(1, 6);
        int y = Random.Range(1, 6);

        string[] ops = { "+", "-", "*", "/" };
        string op = ops[Random.Range(0, ops.Length)];

        int real = CalculateInt(x, y, op);
        realAnswerValue = real;

        bool makeCorrect = Random.value > 0.5f;
        int shown = real;

        if (!makeCorrect)
            shown += Random.Range(1, 4);

        isCorrect = (real == shown);

        questionText.text =
            "int x = " + x + ", y = " + y + ";\n" +
            "x " + op + " y == " + shown;
    }

    int CalculateInt(int a, int b, string op)
    {
        switch (op)
        {
            case "+": return a + b;
            case "-": return a - b;
            case "*": return a * b;
            case "/":
                if (b == 0) b = 1;
                return a / b;
        }
        return 0;
    }
    public void SelectTrue()
    {
        Answer(true, btnTrue);
    }

    public void SelectFalse()
    {
        Answer(false, btnFalse);
    }

    void Answer(bool choice, Button btn)
    {
        if (answered) return;

        answered = true;

        btnTrue.interactable = false;
        btnFalse.interactable = false;

        if (choice == isCorrect)
        {
            btn.image.color = Color.green;
            gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {
            btn.image.color = Color.red;
            gameManager.LoseHeart(gameObject);
        }
    }
    public string GetHint()
    {
        return "จงหาค่าของตัวแปรก่อน แล้วค่อยตรวจสอบว่า == ถูกหรือไม่...";
    }

    public string GetSmartHint()
    {
        return "ค่าที่แท้จริงคือ " + realAnswerValue + "...";
    }

    public bool IsAnswered()
    {
        return answered;
    }
}