using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class ChargeQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI countText;
    public TextMeshProUGUI feedbackText;

    public Button btnCharge;

    public Image manaBG;
    public Image manaBarFill;

    [Header("Sprites")]
    public Sprite spriteNormal;
    public Sprite spriteFull;

    public Sprite spriteBurstOver;
    public Sprite spriteBurstUnder;

    [Header("Colors")]
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    [Header("Manager")]
    public GameManager gameManager;

    [System.Serializable]
    public class LoopQuestion
    {
        public string loopCode;
        public int answer;
    }

    private static readonly List<LoopQuestion> questionPool =
        new List<LoopQuestion>()
    {
        new LoopQuestion
        {
            loopCode = "for(i = 0; i < 5; i++)",
            answer = 5
        },

        new LoopQuestion
        {
            loopCode = "for(i = 1; i <= 5; i++)",
            answer = 5
        },

        new LoopQuestion
        {
            loopCode = "for(i = 2; i < 10; i += 2)",
            answer = 4
        },

        new LoopQuestion
        {
            loopCode = "for(i = 10; i > 0; i -= 2)",
            answer = 5
        },

        new LoopQuestion
        {
            loopCode = "for(i = 3; i <= 15; i += 3)",
            answer = 5
        },

        new LoopQuestion
        {
            loopCode = "for(i = 5; i < 20; i += 5)",
            answer = 3
        },

        new LoopQuestion
        {
            loopCode = "for(i = 0; i <= 10; i += 2)",
            answer = 6
        },

        new LoopQuestion
        {
            loopCode = "for(i = 8; i > 0; i--)",
            answer = 8
        },

        new LoopQuestion
        {
            loopCode = "for(i = 0; i < 7; i++)",
            answer = 7
        },

        new LoopQuestion
        {
            loopCode = "for(i = 1; i <= 4; i++)",
            answer = 4
        }
    };

    private static HashSet<int> usedIndices =
        new HashSet<int>();

    private int targetCount;
    private int currentCount;

    private bool finished = false;
    private bool scored = false;
    private bool waitingCheck = false;

    private Coroutine idleCoroutine;
    void OnDestroy()
    {
        usedIndices.Clear();
    }
    void Start()
    {
        if (gameManager == null)
            gameManager =
                FindObjectOfType<GameManager>();

        GenerateQuestion();

        btnCharge.onClick.AddListener(OnCharge);

        if (manaBG != null)
        {
            manaBG.sprite = spriteNormal;
        }

        if (manaBarFill != null)
        {
            manaBarFill.gameObject.SetActive(false);
            manaBarFill.fillAmount = 0f;
        }

        if (questionText != null)
        {
            questionText.enableWordWrapping = true;

            questionText.overflowMode =
                TextOverflowModes.Overflow;
        }

        if (countText != null)
        {
            countText.gameObject.SetActive(true);
            countText.text = "กดแล้ว 0 ครั้ง";
        }

        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(false);
        }
    }
    void GenerateQuestion()
    {
        List<int> available =
            new List<int>();

        for (int i = 0;
            i < questionPool.Count;
            i++)
        {
            if (!usedIndices.Contains(i))
            {
                available.Add(i);
            }
        }

        if (available.Count == 0)
        {
            usedIndices.Clear();

            for (int i = 0;
                i < questionPool.Count;
                i++)
            {
                available.Add(i);
            }
        }

        int chosen =
            available[
                Random.Range(
                    0,
                    available.Count)];

        usedIndices.Add(chosen);

        LoopQuestion q =
            questionPool[chosen];

        targetCount = q.answer;

        currentCount = 0;

        // ⭐ แสดงโจทย์
        if (questionText != null)
        {
            questionText.text =
                "<color=#00FFFF>" +
                q.loopCode +
                "</color>\n" +
                "How many times will the loop run?";
        }
    }
    void OnCharge()
    {
        if (finished) return;

        currentCount++;

        if (countText != null)
        {
            countText.text =
                "กดแล้ว " +
                currentCount +
                " ครั้ง";
        }

        if (idleCoroutine != null)
        {
            StopCoroutine(idleCoroutine);
        }

        idleCoroutine =
            StartCoroutine(CheckIdle());

        if (currentCount == targetCount
            && !waitingCheck)
        {
            waitingCheck = true;

            StartCoroutine(
                CheckAfterDelay());
        }

        else if (currentCount > targetCount)
        {
            WrongAnswerOver();
        }
    }
    IEnumerator CheckIdle()
    {
        yield return
            new WaitForSeconds(2f);

        if (!finished &&
            currentCount < targetCount)
        {
            WrongAnswerUnder();
        }
    }
    IEnumerator CheckAfterDelay()
    {
        yield return
            new WaitForSeconds(3f);

        if (!finished)
        {
            if (currentCount ==
                targetCount)
            {
                CorrectAnswer();
            }
            else
            {
                WrongAnswerOver();
            }
        }
    }
    void CorrectAnswer()
    {
        StopAllCoroutines();

        finished = true;

        btnCharge.interactable = false;

        if (manaBarFill != null)
        {
            manaBarFill.gameObject.SetActive(true);
            manaBarFill.fillAmount = 1f;
        }

        if (manaBG != null)
        {
            manaBG.sprite = spriteFull;
        }

        if (btnCharge.image != null)
        {
            btnCharge.image.color = colorCorrect;
        }

        if (countText != null)
        {
            countText.gameObject.SetActive(true);

            countText.text =
                currentCount +
                " / " +
                targetCount;
        }

        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(true);

            feedbackText.text =
                "<color=#00FF00><b>ถูกต้อง! </b></color>" +
                "คำตอบที่ถูกต้อง คือ " +
                targetCount;
        }

        if (!scored)
        {
            scored = true;

            gameManager.CheckAnswerCorrect(
                gameObject);
        }
    }
    void WrongAnswerOver()
    {
        StopAllCoroutines();

        finished = true;

        btnCharge.interactable = false;

        if (manaBarFill != null)
        {
            manaBarFill.gameObject.SetActive(true);
            manaBarFill.fillAmount = 1f;
        }

        if (manaBG != null)
        {
            manaBG.sprite = spriteBurstOver;
        }

        if (btnCharge.image != null)
        {
            btnCharge.image.color = colorWrong;
        }

        if (countText != null)
        {
            countText.gameObject.SetActive(true);

            countText.text =
                "OVER " +
                currentCount +
                " / " +
                targetCount;
        }

        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(true);

            feedbackText.text =
                "<color=#FF4444><b>ผิด! </b></color>" +
                "คำตอบที่ถูกต้อง คือ " +
                targetCount;
        }

        if (!scored)
        {
            scored = true;

            gameManager.LoseHeart(
                gameObject);
        }
    }
    void WrongAnswerUnder()
    {
        StopAllCoroutines();

        finished = true;

        btnCharge.interactable = false;

        if (manaBarFill != null)
        {
            manaBarFill.gameObject.SetActive(true);

            manaBarFill.fillAmount =
                (float)currentCount /
                targetCount;
        }

        if (manaBG != null)
        {
            manaBG.sprite = spriteBurstUnder;
        }

        if (btnCharge.image != null)
        {
            btnCharge.image.color = colorWrong;
        }

        if (countText != null)
        {
            countText.gameObject.SetActive(true);

            countText.text =
                "UNDER " +
                currentCount +
                " / " +
                targetCount;
        }

        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(true);

            feedbackText.text =
                "<color=#FF4444><b>ผิด! </b></color>" +
                "คำตอบที่ถูกต้อง คือ " +
                targetCount;
        }

        if (!scored)
        {
            scored = true;

            gameManager.LoseHeart(
                gameObject);
        }
    }
    public bool IsFinished()
    {
        return finished;
    }
}