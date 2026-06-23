using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VarTraceQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public TMP_InputField inputAnswer;
    public Button btnSubmit;
    public TextMeshProUGUI feedbackText;

    [Header("Colors")]
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    [Header("Manager")]
    public GameManager gameManager;

    private int correctAnswer;
    private bool answered = false;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        GenerateQuestion();

        btnSubmit.onClick.AddListener(OnSubmit);
        btnSubmit.interactable = false;

        inputAnswer.onValueChanged.AddListener(val =>
            btnSubmit.interactable = !string.IsNullOrEmpty(val));
    }
    void GenerateQuestion()
    {
        string[] ops = { "+", "-", "*", "/" };

        int startVal = Random.Range(2, 21);
        int mana = startVal;

        string op1 = ops[Random.Range(0, ops.Length)];
        int val1 = GetSafeVal(mana, op1);
        mana = Calculate(mana, val1, op1);

        string op2 = ops[Random.Range(0, ops.Length)];
        int val2 = GetSafeVal(mana, op2);
        mana = Calculate(mana, val2, op2);

        correctAnswer = mana;

        questionText.text =
            "mana = " + startVal + "\n" +
            "mana = mana " + op1 + " " + val1 + "\n" +
            "mana = mana " + op2 + " " + val2 + "\n\n" +
            "mana = ?";

        if (feedbackText != null) feedbackText.text = "";
        if (inputAnswer != null) inputAnswer.text = "";
    }

    int GetSafeVal(int currentMana, string op)
    {
        if (op == "/")
        {
            List<int> divisors = new System.Collections.Generic.List<int>();
            for (int i = 1; i <= Mathf.Abs(currentMana); i++)
                if (currentMana % i == 0) divisors.Add(i);

            if (divisors.Count > 0)
                return divisors[Random.Range(0, divisors.Count)];

            return 1;
        }

        if (op == "-")
        {
            int maxSub = Mathf.Max(currentMana - 1, 1);
            return Random.Range(1, Mathf.Min(maxSub + 1, 11));
        }

        return Random.Range(1, 11);
    }

    int Calculate(int a, int b, string op)
    {
        switch (op)
        {
            case "+": return a + b;
            case "-": return a - b;
            case "*": return a * b;
            case "/": return b != 0 ? a / b : a;
        }
        return a;
    }
    void OnSubmit()
    {
        if (answered) return;

        string input = inputAnswer.text.Trim();
        if (string.IsNullOrEmpty(input)) return;

        if (!int.TryParse(input, out int playerAnswer))
        {
            if (feedbackText != null)
                feedbackText.text = "กรุณาใส่ตัวเลข!";
            return;
        }

        answered = true;
        btnSubmit.interactable = false;
        inputAnswer.interactable = false;

        if (playerAnswer == correctAnswer)
        {
            if (feedbackText != null)
                feedbackText.text = "ถูกต้อง! mana = " + correctAnswer;

            if (inputAnswer != null)
                inputAnswer.image.color = colorCorrect;

            gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "ผิด! คำตอบคือ " + correctAnswer;

            if (inputAnswer != null)
                inputAnswer.image.color = colorWrong;

            gameManager.LoseHeart(gameObject);
        }
    }

    public bool IsAnswered() => answered;
}