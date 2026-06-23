using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RuneQuiz : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    public Button btnInt;
    public Button btnFloat;

    public GameManager gameManager;
    public HintManager hintManager;

    public Outline outline;

    private float numA;
    private float numB;
    private string op;

    private string correctType;
    private bool answered = false;

    void Start()
    {
        GenerateQuestion();
        ResetVisual();
    }
    void GenerateQuestion()
    {
        numA = Random.Range(1, 10);
        numB = Random.Range(1, 10);

        if (gameObject.name.Contains("1")) op = "+";
        else if (gameObject.name.Contains("2")) op = "-";
        else if (gameObject.name.Contains("3")) op = "*";
        else if (gameObject.name.Contains("4")) op = "/";
        else op = "%";

        if (op != "%")
        {
            if (Random.value > 0.5f) numA += 0.5f;
            if (Random.value > 0.5f) numB += 0.7f;
        }

        if (op == "%")
        {
            numA = Mathf.Floor(numA);
            numB = Mathf.Floor(numB);

            if (numB == 0) numB = 1;
        }

        questionText.text = numA.ToString("0.#") + " " + op + " " + numB.ToString("0.#");

        CalculateType();
    }
    void CalculateType()
    {
        if (op == "%")
        {
            correctType = "int";
            return;
        }

        if (op == "/")
        {
            float result = numA / numB;

            if (result % 1 == 0)
                correctType = "int";
            else
                correctType = "float";

            return;
        }

        // + - *
        if (numA % 1 != 0 || numB % 1 != 0)
            correctType = "float";
        else
            correctType = "int";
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
}