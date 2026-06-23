using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoopQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public Button[] btnChoices;
    public TextMeshProUGUI[] choiceTexts;

    [Header("Monster")]
    public RawImage monsterImage;

    public Texture spriteIdle;
    public Texture spriteDead;
    public Texture spriteStrong;

    [Header("Colors")]
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    [Header("Manager")]
    public GameManager gameManager;

    private int correctAnswer;
    private int[] choices;
    private bool answered = false;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        if (monsterImage != null && spriteIdle != null)
            monsterImage.texture = spriteIdle;

        GenerateQuestion();
    }

    void GenerateQuestion()
    {
        int damage = Random.Range(2, 7);
        correctAnswer = Random.Range(2, 9);
        int hp = damage * correctAnswer;

        questionText.text =
            "Monster HP: " + hp + "\n" +
            "Damage per cast: " + damage + "\n\n" +
            "for (int i = 0; i < ?; i++)";

        choices = GenerateChoices(correctAnswer);

        for (int i = 0; i < btnChoices.Length; i++)
        {
            if (choiceTexts[i] != null)
                choiceTexts[i].text = choices[i].ToString();

            btnChoices[i].interactable = true;

            int captured = i;
            btnChoices[i].onClick.RemoveAllListeners();
            btnChoices[i].onClick.AddListener(() => OnAnswer(captured));
        }
    }

    int[] GenerateChoices(int correct)
    {
        System.Collections.Generic.List<int> pool =
            new System.Collections.Generic.List<int>();

        pool.Add(correct);

        int wrong1 = correct + (Random.value > 0.5f ? 1 : -1);
        if (wrong1 < 1) wrong1 = correct + 2;
        pool.Add(wrong1);

        int wrong2 = correct + (wrong1 > correct ? -2 : 2);
        if (wrong2 < 1) wrong2 = correct + 3;
        if (wrong2 == wrong1) wrong2++;
        pool.Add(wrong2);

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);
            int tmp = pool[i];
            pool[i] = pool[r];
            pool[r] = tmp;
        }

        return pool.ToArray();
    }

    void OnAnswer(int index)
    {
        if (answered) return;
        answered = true;

        foreach (Button btn in btnChoices)
            btn.interactable = false;

        bool correct = (choices[index] == correctAnswer);

        if (correct)
        {
            btnChoices[index].image.color = colorCorrect;

            if (monsterImage != null && spriteDead != null)
                monsterImage.texture = spriteDead;

            gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {
            btnChoices[index].image.color = colorWrong;

            for (int i = 0; i < choices.Length; i++)
            {
                if (choices[i] == correctAnswer)
                {
                    btnChoices[i].image.color = colorCorrect;
                    break;
                }
            }

            if (monsterImage != null && spriteStrong != null)
                monsterImage.texture = spriteStrong;

            gameManager.LoseHeart(gameObject);
        }
    }

    public bool IsAnswered() => answered;
}