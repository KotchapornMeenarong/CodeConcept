using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class BugStepQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI feedbackText;

    public Button[] stepButtons;
    public TextMeshProUGUI[] stepTexts;

    public Button btnSubmit;

    [Header("Colors")]
    public Color colorNormal = Color.white;
    public Color colorSelected = Color.yellow;
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    [Header("Manager")]
    public GameManager gameManager;

    [System.Serializable]
    public class BugQuestion
    {
        public string title;
        public string[] codeLines;

        public int[] swappedLines;
    }

    private static readonly BugQuestion[] questions =
{
    new BugQuestion
    {
        title = "If Else Bug",
        codeLines = new string[]
        {
            "Input score",
            "if(score >= 50)",
            "else Print FAIL",
            "Print PASS"
        },
        swappedLines = new int[] { 2, 3 }
    },

    new BugQuestion
    {
        title = "Variable Bug",
        codeLines = new string[]
        {
            "Print age",
            "int age = 20",
            "Print Done",
            "End"
        },
        swappedLines = new int[] { 0, 1 }
    },

    new BugQuestion
    {
        title = "Array Bug",
        codeLines = new string[]
        {
            "arr[0] = 10",
            "int[] arr = new int[3]",
            "Print arr[0]",
            "Print Done"
        },
        swappedLines = new int[] { 0, 1 }
    },

    new BugQuestion
    {
        title = "Login Bug",
        codeLines = new string[]
        {
            "Input username",
            "if(password == \"1234\")",
            "Input password",
            "Print Login Complete"
        },
        swappedLines = new int[] { 1, 2 }
    },

    new BugQuestion
    {
        title = "Input Bug",
        codeLines = new string[]
        {
            "if(name == \"Admin\")",
            "Input name",
            "Print Welcome",
            "End"
        },
        swappedLines = new int[] { 0, 1 }
    },

    new BugQuestion
    {
        title = "Assignment Bug",
        codeLines = new string[]
        {
            "Print total",
            "int total = 100",
            "Print End",
            "End"
        },
        swappedLines = new int[] { 0, 1 }
    },

    new BugQuestion
    {
        title = "Discount Bug",
        codeLines = new string[]
        {
            "if(price > 100)",
            "Input price",
            "Print Discount",
            "End"
        },
        swappedLines = new int[] { 0, 1 }
    },

    new BugQuestion
    {
        title = "Average Bug",
        codeLines = new string[]
        {
            "Print avg",
            "float avg = (80 + 90) / 2",
            "Print Finish",
            "End"
        },
        swappedLines = new int[] { 0, 1 }
    },

    new BugQuestion
    {
        title = "Array Length Bug",
        codeLines = new string[]
        {
            "Print arr.Length",
            "int[] arr = new int[5]",
            "Print Done",
            "End"
        },
        swappedLines = new int[] { 0, 1 }
    },

    new BugQuestion
    {
        title = "Password Check Bug",
        codeLines = new string[]
        {
            "if(password == \"1234\")",
            "Input password",
            "Print Access Granted",
            "End"
        },
        swappedLines = new int[] { 0, 1 }
    }
};

    private BugQuestion currentQuestion;

    private static HashSet<int> usedQuestions =
    new HashSet<int>();

    private List<int> selected = new List<int>();

    private bool answered = false;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (btnSubmit != null)
        {
            btnSubmit.onClick.RemoveAllListeners();
            btnSubmit.onClick.AddListener(OnSubmit);
        }

        GenerateQuestion();
    }

    void GenerateQuestion()
    {
        // กัน null
        if (questions == null || questions.Length == 0)
            return;

        List<int> available =
    new List<int>();

        for (int i = 0; i < questions.Length; i++)
        {
            if (!usedQuestions.Contains(i))
            {
                available.Add(i);
            }
        }

        if (available.Count == 0)
        {
            usedQuestions.Clear();

            for (int i = 0; i < questions.Length; i++)
            {
                available.Add(i);
            }
        }

        int chosen =
            available[
                Random.Range(
                    0,
                    available.Count)];

        usedQuestions.Add(chosen);

        currentQuestion =
            questions[chosen];

        selected.Clear();
        answered = false;

        if (titleText != null)
            titleText.text = currentQuestion.title;

        if (instructionText != null)
            instructionText.text = "Find 2 swapped lines";

        if (feedbackText != null)
            feedbackText.text = "";

        if (stepButtons == null || stepTexts == null)
        {
            Debug.LogError("stepButtons หรือ stepTexts ยังไม่ได้ใส่ใน Inspector");
            return;
        }

        int max =
            Mathf.Min(stepButtons.Length, stepTexts.Length);

        for (int i = 0; i < max; i++)
        {
            if (stepButtons[i] == null || stepTexts[i] == null)
                continue;

            bool hasData =
                i < currentQuestion.codeLines.Length;

            stepButtons[i].gameObject.SetActive(hasData);

            if (!hasData)
                continue;

            stepTexts[i].text =
                (i + 1) + ". " +
                currentQuestion.codeLines[i];

            if (stepButtons[i].image != null)
                stepButtons[i].image.color = colorNormal;

            stepButtons[i].interactable = true;

            int captured = i;

            stepButtons[i].onClick.RemoveAllListeners();

            stepButtons[i].onClick.AddListener(() =>
            {
                OnStepClick(captured);
            });
        }

        if (btnSubmit != null)
            btnSubmit.interactable = false;
    }

    void OnStepClick(int index)
    {
        if (answered)
            return;

        if (index < 0 || index >= stepButtons.Length)
            return;

        if (selected.Contains(index))
        {
            selected.Remove(index);

            if (stepButtons[index].image != null)
                stepButtons[index].image.color = colorNormal;
        }
        else
        {
            if (selected.Count >= 2)
                return;

            selected.Add(index);

            if (stepButtons[index].image != null)
                stepButtons[index].image.color = colorSelected;
        }

        if (instructionText != null)
        {
            instructionText.text =
                "Selected " + selected.Count + " / 2";
        }

        if (btnSubmit != null)
            btnSubmit.interactable =
                (selected.Count == 2);
    }

    void OnSubmit()
    {
        if (answered)
            return;

        answered = true;

        if (btnSubmit != null)
            btnSubmit.interactable = false;

        foreach (Button b in stepButtons)
        {
            if (b != null)
                b.interactable = false;
        }

        bool correct =
            selected.Contains(currentQuestion.swappedLines[0]) &&
            selected.Contains(currentQuestion.swappedLines[1]);

        if (correct)
        {
            foreach (int i in selected)
            {
                if (stepButtons[i] != null &&
                    stepButtons[i].image != null)
                {
                    stepButtons[i].image.color =
                        colorCorrect;
                }
            }

            if (feedbackText != null)
            {
                feedbackText.text =
                    "Correct! These lines are swapped.";
            }

            gameManager?.CheckAnswerCorrect(gameObject);
        }
        else
        {
            foreach (int i in selected)
            {
                if (stepButtons[i] != null &&
                    stepButtons[i].image != null)
                {
                    stepButtons[i].image.color =
                        colorWrong;
                }
            }

            foreach (int i in currentQuestion.swappedLines)
            {
                if (stepButtons[i] != null &&
                    stepButtons[i].image != null)
                {
                    stepButtons[i].image.color =
                        colorCorrect;
                }
            }

            if (feedbackText != null)
            {
                feedbackText.text =
                    "Wrong! Green lines are swapped.";
            }

            gameManager?.LoseHeart(gameObject);
        }

        void OnDestroy()
        {
            usedQuestions.Clear();
        }

    }
        public bool IsAnswered() => answered;
}
