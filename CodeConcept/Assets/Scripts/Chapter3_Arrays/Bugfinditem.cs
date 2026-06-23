using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;


public class BugFindItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public Button[] choiceButtons;
    public TextMeshProUGUI[] choiceTexts;

    [Header("Colors")]
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    [Header("Manager")]
    public GameManager gameManager;

    [System.Serializable]
    public class ArrayQuestion
    {
        public string description;

        public string correctAnswer;

        public string[] wrongAnswers;
    }

    [Header("Questions")]
    public List<ArrayQuestion> questions = new List<ArrayQuestion>();

    private static List<int> usedQuestionIndices = new List<int>();

    private int correctIndex = -1;
    private bool answered = false;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        SetupQuestions();
        GenerateQuestion();
    }

    void SetupQuestions()
    {
        questions.Clear();

        // STRING
        questions.Add(new ArrayQuestion
        {
            description =
            "Arcane Library\n" +
            "เก็บชื่อคาถาต้องห้ามได้สูงสุด 40 บท\n" +
            "เลือก Array ที่เหมาะสมที่สุด",

            correctAnswer = "string [40]",

            wrongAnswers = new string[]
            {
                "int [40]",
                "float [40]",
                "string [50]"
            }
        });

        // FLOAT
        questions.Add(new ArrayQuestion
        {
            description =
            "Alchemy Laboratory\n" +
            "เก็บอุณหภูมิน้ำยาเวทย์ 15 ขวด\n" +
            "เลือก Array ที่เหมาะสมที่สุด",

            correctAnswer = "float [15]",

            wrongAnswers = new string[]
            {
                "int [15]",
                "string [15]",
                "bool [15]"
            }
        });

        // BOOL
        questions.Add(new ArrayQuestion
        {
            description =
            "Portal Control Room\n" +
            "เก็บสถานะเปิด/ปิดของประตูมิติ 8 บาน\n" +
            "เลือก Array ที่เหมาะสมที่สุด",

            correctAnswer = "bool [8]",

            wrongAnswers = new string[]
            {
                "string [8]",
                "float [8]",
                "int [9]"
            }
        });

        // DRAGON NAMES
        questions.Add(new ArrayQuestion
        {
            description =
            "Dragon Sanctuary\n" +
            "เก็บชื่อมังกรได้สูงสุด 12 ตัว\n" +
            "เลือก Array ที่เหมาะสมที่สุด",

            correctAnswer = "string [12]",

            wrongAnswers = new string[]
            {
                "int [12]",
                "float [12]",
                "string [20]"
            }
        });

        // PLAYER HP
        questions.Add(new ArrayQuestion
        {
            description =
            "Knight Status Board\n" +
            "เก็บค่า HP ของอัศวิน 25 คน\n" +
            "เลือก Array ที่เหมาะสมที่สุด",

            correctAnswer = "int [25]",

            wrongAnswers = new string[]
            {
                "string [25]",
                "bool [25]",
                "float [5]"
            }
        });

        // MAGIC BOOKS
        questions.Add(new ArrayQuestion
        {
            description =
            "Magic Academy\n" +
            "เก็บจำนวนหนังสือเวทย์ 30 เล่ม\n" +
            "เลือก Array ที่เหมาะสมที่สุด",

            correctAnswer = "int [30]",

            wrongAnswers = new string[]
            {
                "string [30]",
                "float [30]",
                "bool [30]"
            }
        });

        // POTION NAMES
        questions.Add(new ArrayQuestion
        {
            description =
            "Potion Warehouse\n" +
            "เก็บชื่อน้ำยาเวทย์ 18 ขวด\n" +
            "เลือก Array ที่เหมาะสมที่สุด",

            correctAnswer = "string [18]",

            wrongAnswers = new string[]
            {
                "int [18]",
                "bool [18]",
                "float [50]"
            }
        });

        // SWITCH STATUS
        questions.Add(new ArrayQuestion
        {
            description =
            "Dungeon Control\n" +
            "เก็บสถานะคันโยก 16 อัน\n" +
            "เลือก Array ที่เหมาะสมที่สุด",

            correctAnswer = "bool [16]",

            wrongAnswers = new string[]
            {
                "string [16]",
                "float [16]",
                "int [50]"
            }
        });
    }
    void GenerateQuestion()
    {
        answered = false;

        foreach (Button btn in choiceButtons)
        {
            btn.interactable = true;
        }

        if (usedQuestionIndices.Count >= questions.Count)
        {
            usedQuestionIndices.Clear();
        }

        List<int> available = new List<int>();

        for (int i = 0; i < questions.Count; i++)
        {
            if (!usedQuestionIndices.Contains(i))
            {
                available.Add(i);
            }
        }

        int randomPick = available[Random.Range(0, available.Count)];

        usedQuestionIndices.Add(randomPick);

        ArrayQuestion current = questions[randomPick];

        if (questionText != null)
            questionText.text = current.description;

        List<string> allChoices = new List<string>();

        allChoices.Add(current.correctAnswer);

        foreach (string wrong in current.wrongAnswers)
        {
            allChoices.Add(wrong);
        }

        Shuffle(allChoices);

        correctIndex = allChoices.IndexOf(current.correctAnswer);

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (choiceTexts[i] != null)
            {
                choiceTexts[i].text = allChoices[i];
            }

            int captured = i;

            choiceButtons[i].onClick.RemoveAllListeners();
            choiceButtons[i].onClick.AddListener(() => OnChoiceClick(captured));
        }
    }
    void OnChoiceClick(int clickedIndex)
    {
        if (answered) return;

        answered = true;

        foreach (Button btn in choiceButtons)
        {
            btn.interactable = false;
        }

        if (clickedIndex == correctIndex)
        {
            choiceButtons[clickedIndex].image.color = colorCorrect;

            if (gameManager != null)
            {
                gameManager.CheckAnswerCorrect(gameObject);
            }
        }

        else
        {
            choiceButtons[clickedIndex].image.color = colorWrong;

            choiceButtons[correctIndex].image.color = colorCorrect;

            if (gameManager != null)
            {
                gameManager.LoseHeart(gameObject);
            }
        }
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);

            T temp = list[i];
            list[i] = list[r];
            list[r] = temp;
        }
    }

    public bool IsAnswered()
    {
        return answered;
    }
}