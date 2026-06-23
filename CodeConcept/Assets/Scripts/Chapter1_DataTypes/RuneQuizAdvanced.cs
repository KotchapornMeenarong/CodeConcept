using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RuneQuizAdvanced : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public Button btnInt;
    public Button btnFloat;
    public Outline outline;

    [Header("Manager")]
    public GameManager gameManager;
    public HintManager hintManager;

    float a, b, c;
    string op1, op2;

    string correctType;
    bool answered = false;

    void Start()
    {
        GenerateQuestion();
        ResetVisual();
    }
    void GenerateQuestion()
    {
        a = Random.Range(1, 10);
        b = Random.Range(1, 10);
        c = Random.Range(1, 10);

        string[] ops = { "+", "-", "*", "/" };

        op1 = ops[Random.Range(0, ops.Length)];
        op2 = ops[Random.Range(0, ops.Length)];

        bool wantFloat = Random.value > 0.5f;

        if (wantFloat)
        {
            if (Random.value > 0.5f) a += 0.5f;
            if (Random.value > 0.5f) b += 0.7f;
            if (Random.value > 0.5f) c += 0.3f;
        }
        else
        {
            a = Mathf.Floor(a);
            b = Mathf.Floor(b);
            c = Mathf.Floor(c);

            if (op2 == "/")
            {
                c = Random.Range(1, 5);
                b = c * Random.Range(1, 5);
            }
        }

        questionText.text =
            a.ToString("0.#") + " " + op1 + " " +
            b.ToString("0.#") + " " + op2 + " " +
            c.ToString("0.#");

        CalculateType();
    }
    void CalculateType()
    {
        bool isFloat = false;

        if (a % 1 != 0 || b % 1 != 0 || c % 1 != 0)
        {
            isFloat = true;
        }

        if (op1 == "/" || op2 == "/")
        {
            if ((op1 == "/" && a % b != 0) ||
                (op2 == "/" && b % c != 0))
            {
                isFloat = true;
            }
        }

        correctType = isFloat ? "float" : "int";
    }

    float Calculate(float x, float y, string op)
    {
        switch (op)
        {
            case "+": return x + y;
            case "-": return x - y;
            case "*": return x * y;
            case "/": return x / y;
        }
        return 0;
    }
    public void SelectInt()
    {
        SelectAnswer("int", btnInt);
    }

    public void SelectFloat()
    {
        SelectAnswer("float", btnFloat);
    }

    void SelectAnswer(string answer, Button clickedButton)
    {
        if (answered) return;

        answered = true;

        btnInt.interactable = false;
        btnFloat.interactable = false;

        if (answer == correctType)
        {
            clickedButton.image.color = Color.green;

            if (gameManager != null)
                gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {
            clickedButton.image.color = Color.red;

            if (correctType == "int")
                btnInt.image.color = Color.black;
            else
                btnFloat.image.color = Color.black;

            if (gameManager != null)
                gameManager.LoseHeart(gameObject);
        }
    }

    public string GetCorrectType()
    {
        return correctType;
    }

    public bool IsAnswered()
    {
        return answered;
    }
    public void Highlight(bool state)
    {
        if (outline != null)
            outline.enabled = state;
    }

    public void ResetRune()
    {
        answered = false;
        GenerateQuestion();
        ResetVisual();
    }

    void ResetVisual()
    {
        btnInt.interactable = true;
        btnFloat.interactable = true;

        btnInt.image.color = Color.white;
        btnFloat.image.color = Color.white;

        if (outline != null)
            outline.enabled = false;
    }
    public string GetAdvancedHint()
    {
        if (op2 == "*" || op2 == "/")
        {
            return b.ToString("0.#") + " " + op2 + " " + c.ToString("0.#") + " ควรถูกคำนวณก่อน...";
        }
        else
        {
            return a.ToString("0.#") + " " + op1 + " " + b.ToString("0.#") + " คือขั้นแรก...";
        }
    }
}