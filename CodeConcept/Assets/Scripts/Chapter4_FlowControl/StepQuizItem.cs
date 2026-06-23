using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class StepQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI progressText;

    public Button[] stepButtons;
    public TextMeshProUGUI[] stepTexts;

    [Header("Question Index")]
    public int sequenceIndex = 0;

    [Header("Colors")]
    public Color colorNormal = Color.white;
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    [Header("Manager")]
    public GameManager gameManager;

    [System.Serializable]
    public class CodeSequence
    {
        public string title;
        public string[] steps;
    }

    private static readonly CodeSequence[] codeSequences =
    {
        new CodeSequence
        {
            title = "Basic Calculator Program",
            steps = new string[]
            {
                "Start Program",
                "Input number",
                "Calculate result",
                "Display output"
            }
        },

        new CodeSequence
        {
            title = "User Login System",
            steps = new string[]
            {
                "Declare variable",
                "Receive user input",
                "Check condition",
                "Show result"
            }
        },

        new CodeSequence
        {
            title = "Game Score System",
            steps = new string[]
            {
                "Initialize score = 0",
                "Loop through enemies",
                "Add score",
                "Print final score"
            }
        },

        new CodeSequence
        {
            title = "File Processing Program",
            steps = new string[]
            {
                "Read file",
                "Process data",
                "Save new data",
                "Close file"
            }
        },

        new CodeSequence
        {
            title = "Array Sorting Program",
            steps = new string[]
            {
                "Create array",
                "Insert values",
                "Sort array",
                "Print sorted array"
            }
        }
    };

    private string[] currentSequence;

    private int[] buttonOrder;

    private int currentStep = 0;

    private bool finished = false;
    private bool scored = false;

    void Start()
    {
        if (gameManager == null)
        {
            gameManager =
                FindObjectOfType<GameManager>();
        }

        GenerateQuestion();
    }
    void GenerateQuestion()
    {
        int idx =
            Mathf.Clamp(
                sequenceIndex,
                0,
                codeSequences.Length - 1);

        CodeSequence data =
            codeSequences[idx];

        currentSequence =
            data.steps;

        if (titleText != null)
        {
            titleText.text =
                data.title;
        }

        List<int> order =
            new List<int>()
        {
            0,1,2,3
        };

        Shuffle(order);

        buttonOrder = order.ToArray();

        for (int i = 0;
            i < stepButtons.Length;
            i++)
        {
            int correctStep =
                buttonOrder[i];

            if (stepTexts[i] != null)
            {
                stepTexts[i].text =
                    currentSequence[
                        correctStep];
            }

            stepButtons[i]
                .image.color =
                    colorNormal;

            stepButtons[i]
                .interactable = true;

            int captured = i;

            stepButtons[i]
                .onClick
                .RemoveAllListeners();

            stepButtons[i]
                .onClick
                .AddListener(() =>
                    OnStepClick(captured));
        }

        UpdateProgress();
    }

    void OnStepClick(int buttonIndex)
    {
        if (finished) return;

        int clickedStep =
            buttonOrder[buttonIndex];

        if (clickedStep == currentStep)
        {
            stepButtons[buttonIndex]
                .image.color =
                    colorCorrect;

            stepButtons[buttonIndex]
                .interactable = false;

            currentStep++;

            UpdateProgress();

            if (currentStep >= 4)
            {
                finished = true;

                if (!scored)
                {
                    scored = true;

                    gameManager
                        .CheckAnswerCorrect(
                            gameObject);
                }
            }
        }
        else
        {
            stepButtons[buttonIndex]
                .image.color =
                    colorWrong;

            for (int i = 0;
                i < stepButtons.Length;
                i++)
            {
                if (buttonOrder[i]
                    == currentStep)
                {
                    stepButtons[i]
                        .image.color =
                            Color.black;

                    break;
                }
            }

            finished = true;

            foreach (Button btn
                in stepButtons)
            {
                btn.interactable = false;
            }

            if (progressText != null)
            {
                progressText.text =
                    "Wrong! Correct step: " +
                    currentSequence[
                        currentStep];
            }

            if (!scored)
            {
                scored = true;

                gameManager
                    .LoseHeart(gameObject);
            }
        }
    }
    void UpdateProgress()
    {
        if (progressText == null)
            return;

        if (currentStep < 4)
        {
            progressText.text =
                "Select step " +
                (currentStep + 1)
                + " of 4";
        }
        else
        {
            progressText.text =
                "Completed!";
        }
    }
    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1;
            i > 0;
            i--)
        {
            int r =
                Random.Range(0, i + 1);

            T tmp = list[i];

            list[i] = list[r];

            list[r] = tmp;
        }
    }
    public bool IsFinished()
    {
        return finished;
    }
}