using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class IndexQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public AnswerSlot answerSlot;
    public SpellCard[] cards;
    public Button btnSubmit;
    public TextMeshProUGUI feedbackText;

    [Header("Spell Data")]
    public string[] spellNames = { "Fire", "Ice", "Thunder", "Wind", "Dark" };

    [Header("Manager")]
    public GameManager gameManager;

    private int askedIndex;
    private string correctSpell;
    private bool submitted = false;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        GenerateQuestion();

        btnSubmit.onClick.AddListener(OnSubmit);
        btnSubmit.interactable = false;

        if (feedbackText != null)
            feedbackText.text = "ลากการ์ดที่ถูกต้องมาวาง";
    }

    void GenerateQuestion()
    {
        List<int> order = new List<int>();
        for (int i = 0; i < spellNames.Length; i++) order.Add(i);

        for (int i = order.Count - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            int tmp = order[i]; order[i] = order[rand]; order[rand] = tmp;
        }

        askedIndex = Random.Range(0, spellNames.Length);
        correctSpell = spellNames[order[askedIndex]];

        string arrayDisplay = "spells = [";
        for (int i = 0; i < order.Count; i++)
        {
            arrayDisplay += spellNames[order[i]];
            if (i < order.Count - 1) arrayDisplay += ", ";
        }
        arrayDisplay += "]";

        questionText.text = arrayDisplay + "\nspells[" + askedIndex + "] = ?";

        for (int i = 0; i < cards.Length; i++)
            cards[order[i]].spellName = spellNames[i];
    }

    void Update()
    {
        if (submitted) return;

        btnSubmit.interactable = !answerSlot.IsEmpty();

        if (feedbackText != null && answerSlot.IsEmpty())
            feedbackText.text = "ลากการ์ดที่ถูกต้องมาวาง";
    }

    void OnSubmit()
    {
        if (submitted) return;
        submitted = true;

        btnSubmit.interactable = false;

        if (answerSlot.IsEmpty())
        {
            submitted = false;
            return;
        }

        SpellCard answer = answerSlot.placedCard;
        bool correct = (answer.spellName == correctSpell);

        answerSlot.ShowFeedback(correct);

        foreach (SpellCard card in cards)
        {
            CanvasGroup cg = card.GetComponent<CanvasGroup>();
            if (cg != null) cg.blocksRaycasts = false;
        }

        if (correct)
        {
            if (feedbackText != null) feedbackText.text = "ถูกต้อง!";
            gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "ผิด! คำตอบที่ถูกคือ " + correctSpell;
            gameManager.LoseHeart(gameObject);
        }
    }

    public bool IsAnswered() => submitted;
}