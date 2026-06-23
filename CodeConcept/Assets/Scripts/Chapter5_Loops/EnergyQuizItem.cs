using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnergyQuizItem : MonoBehaviour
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
        int startVal = Random.Range(1, 21);

        bool isAdd = Random.value > 0.5f;
        string op = isAdd ? "+=" : "-=";

        int changeVal = Random.Range(1, 11);

        int loops = Random.Range(2, 8);

        if (!isAdd)
        {
            int maxLoops = startVal / changeVal;
            if (maxLoops < 2) maxLoops = 2;
            loops = Random.Range(1, maxLoops + 1);
        }

        correctAnswer = isAdd
            ? startVal + (changeVal * loops)
            : startVal - (changeVal * loops);

        questionText.text =
            "energy = " + startVal + "\n\n" +
            "for (int i = 0; i < " + loops + "; i++)\n" +
            "    energy " + op + " " + changeVal + "\n\n" +
            "energy = ?";

        if (feedbackText != null) feedbackText.text = "";
        if (inputAnswer != null) inputAnswer.text = "";
    }
    void OnSubmit()
    {
        if (answered) return;

        string input = inputAnswer.text.Trim();
        if (string.IsNullOrEmpty(input)) return;

        if (!int.TryParse(input, out int playerAnswer))
        {
            if (feedbackText != null)
                feedbackText.text = "Please enter a number!";
            return;
        }

        answered = true;
        btnSubmit.interactable = false;
        inputAnswer.interactable = false;

        if (playerAnswer == correctAnswer)
        {

            if (feedbackText != null)
                feedbackText.text = "ถูกต้อง! energy = " + correctAnswer;

            if (inputAnswer != null)
                inputAnswer.image.color = colorCorrect;

            gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {

            if (feedbackText != null)
                feedbackText.text = "ผิด! คำตอบที่ถูกต้อง คือ " + correctAnswer;

            if (inputAnswer != null)
                inputAnswer.image.color = colorWrong;

            gameManager.LoseHeart(gameObject);
        }
    }

    public bool IsAnswered() => answered;
}