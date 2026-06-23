using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SortFixQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI titleText;

    public TextMeshProUGUI feedbackText;

    public Button btnSubmit;

    [Header("Step Rows")]
    public TextMeshProUGUI[] rowNumbers;

    public TextMeshProUGUI[] rowTexts;

    public Button[] btnUp;

    public Button[] btnDown;

    [Header("Question Index")]
    public int sequenceIndex = 0;

    [Header("Colors")]
    public Color colorNormal = Color.white;

    public Color colorCorrect = Color.green;

    public Color colorWrong = Color.red;

    public Color colorMoved =
        new Color(1f, 0.9f, 0.5f);

    [Header("Manager")]
    public GameManager gameManager;

    [System.Serializable]
    public class CodeQuestion
    {
        public string title;

        public string[] steps;
    }

    private static readonly CodeQuestion[] codeQuestions =
    {
        // IF ELSE
        new CodeQuestion
        {
            title =
                "Create PASS / FAIL checker",

            steps = new string[]
            {
                "Input score",
                "if(score >= 50)",
                "Print PASS",
                "else Print FAIL"
            }
        },

        // ARRAY
        new CodeQuestion
        {
            title =
                "Print values in array",

            steps = new string[]
            {
                "Create int[] arr",
                "Insert values",
                "Loop through array",
                "Print arr[i]"
            }
        },

        // LOOP
        new CodeQuestion
        {
            title =
                "Print numbers 0 to 4",

            steps = new string[]
            {
                "Initialize i = 0",
                "Check i < 5",
                "Print i",
                "Increase i"
            }
        },

        // LOGIN
        new CodeQuestion
        {
            title =
                "Create login system",

            steps = new string[]
            {
                "Input username",
                "Input password",
                "Check login data",
                "Show login result"
            }
        },

        // FIND MAX
        new CodeQuestion
        {
            title =
                "Find maximum value",

            steps = new string[]
            {
                "Create max = arr[0]",
                "Loop through array",
                "Compare arr[i] with max",
                "Print max"
            }
        }
    };

    private List<string> currentOrder =
        new List<string>();

    private string[] correctSequence;

    private bool answered = false;

    void Start()
    {
        if (gameManager == null)
        {
            gameManager =
                FindObjectOfType<GameManager>();
        }

        GenerateQuestion();

        btnSubmit.onClick
            .AddListener(OnSubmit);
    }
    void GenerateQuestion()
    {
        int idx =
            Mathf.Clamp(
                sequenceIndex,
                0,
                codeQuestions.Length - 1);

        CodeQuestion q =
            codeQuestions[idx];

        correctSequence =
            q.steps;

        currentOrder =
            new List<string>(
                correctSequence);

        int moveFrom;

        int moveTo;

        do
        {
            moveFrom =
                Random.Range(0, 4);

            moveTo =
                Random.Range(0, 4);

        }
        while (moveFrom == moveTo);

        string item =
            currentOrder[moveFrom];

        currentOrder.RemoveAt(moveFrom);

        currentOrder.Insert(moveTo, item);

        if (titleText != null)
        {
            titleText.text =
                q.title;
        }

        RefreshUI();

        SetupButtons();
    }

    void RefreshUI()
    {
        for (int i = 0;
            i < 4;
            i++)
        {
            if (rowNumbers[i] != null)
            {
                rowNumbers[i].text =
                    (i + 1) + ".";
            }

            if (rowTexts[i] != null)
            {
                rowTexts[i].text =
                    currentOrder[i];
            }

            bool isWrong =
                currentOrder[i]
                != correctSequence[i];

            if (rowTexts[i] != null)
            {
                rowTexts[i].color =
                    isWrong
                    ? colorMoved
                    : colorNormal;
            }
        }

        for (int i = 0;
            i < 4;
            i++)
        {
            if (btnUp[i] != null)
            {
                btnUp[i].interactable =
                    (i > 0);
            }

            if (btnDown[i] != null)
            {
                btnDown[i].interactable =
                    (i < 3);
            }
        }
    }
    void SetupButtons()
    {
        for (int i = 0;
            i < 4;
            i++)
        {
            int captured = i;

            if (btnUp[i] != null)
            {
                btnUp[i]
                    .onClick
                    .RemoveAllListeners();

                btnUp[i]
                    .onClick
                    .AddListener(() =>
                        MoveStep(
                            captured,
                            -1));
            }

            if (btnDown[i] != null)
            {
                btnDown[i]
                    .onClick
                    .RemoveAllListeners();

                btnDown[i]
                    .onClick
                    .AddListener(() =>
                        MoveStep(
                            captured,
                            +1));
            }
        }
    }
    void MoveStep(
        int index,
        int direction)
    {
        if (answered) return;

        int newIndex =
            index + direction;

        if (newIndex < 0
            || newIndex >= 4)
        {
            return;
        }

        string temp =
            currentOrder[index];

        currentOrder[index] =
            currentOrder[newIndex];

        currentOrder[newIndex] =
            temp;

        RefreshUI();
    }
    void OnSubmit()
    {
        if (answered) return;

        answered = true;

        btnSubmit.interactable =
            false;

        for (int i = 0;
            i < 4;
            i++)
        {
            if (btnUp[i] != null)
            {
                btnUp[i].interactable =
                    false;
            }

            if (btnDown[i] != null)
            {
                btnDown[i].interactable =
                    false;
            }
        }

        bool allCorrect = true;

        for (int i = 0;
            i < 4;
            i++)
        {
            bool correct =
                currentOrder[i]
                == correctSequence[i];

            if (rowTexts[i] != null)
            {
                rowTexts[i].color =
                    correct
                    ? colorCorrect
                    : colorWrong;
            }

            if (!correct)
            {
                allCorrect = false;
            }
        }

        if (allCorrect)
        {
            if (feedbackText != null)
            {
                feedbackText.text =
                    "Correct!";
            }

            gameManager
                .CheckAnswerCorrect(
                    gameObject);
        }

        else
        {
            if (feedbackText != null)
            {
                feedbackText.text =
                    "Wrong!";
            }

            gameManager
                .LoseHeart(gameObject);
        }
    }
    public bool IsAnswered()
    {
        return answered;
    }
}