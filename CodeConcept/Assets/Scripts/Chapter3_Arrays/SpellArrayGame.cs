using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SpellArrayGame : MonoBehaviour
{
    [Header("Question")]
    public TextMeshProUGUI questionText;
    public string arrayName = "spells";

    [Header("Cards — ลากตามลำดับภาพบนหน้าจอ")]
    public SpellCard[] cards;

    [Header("Slots")]
    public SpellSlot[] slots;

    [Header("Submit")]
    public Button btnSubmit;
    public TextMeshProUGUI feedbackText;

    [Header("Manager")]
    public GameManager gameManager;

    private bool submitted = false;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        AssignCorrectIndex();
        ShowQuestion();

        btnSubmit.onClick.AddListener(OnSubmit);
        btnSubmit.interactable = false;

        if (feedbackText != null)
            feedbackText.text = "วางไพ่ให้ครบทุกช่องก่อน";
    }
    void AssignCorrectIndex()
    {
        List<int> order = new List<int>();
        for (int i = 0; i < cards.Length; i++) order.Add(i);

        for (int i = order.Count - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            int tmp = order[i]; order[i] = order[rand]; order[rand] = tmp;
        }

        for (int i = 0; i < order.Count; i++)
        {
            cards[order[i]].SetCorrectIndex(i);
            Debug.Log($"Card '{cards[order[i]].spellName}' → correctIndex={i}");
        }

        _order = order;
    }

    private List<int> _order;
    void ShowQuestion()
    {
        if (questionText == null) return;

        string display = arrayName + " = [";
        for (int i = 0; i < _order.Count; i++)
        {
            display += cards[_order[i]].spellName;
            if (i < _order.Count - 1) display += ", ";
        }
        display += "]";

        questionText.text = display;
    }

    void Update()
    {
        if (submitted) return;

        bool allFilled = true;
        foreach (SpellSlot slot in slots)
        {
            if (slot.IsEmpty()) { allFilled = false; break; }
        }

        btnSubmit.interactable = allFilled;

        if (feedbackText != null)
        {
            feedbackText.text = allFilled
                ? "วางครบแล้ว! กด Submit"
                : "วางไพ่ให้ครบทุกช่องก่อน";
        }
    }
    void OnSubmit()
    {
        if (submitted) return;
        submitted = true;

        btnSubmit.interactable = false;

        bool allCorrect = true;

        for (int i = 0; i < slots.Length; i++)
        {
            SpellSlot slot = slots[i];
            if (slot.IsEmpty()) continue;

            SpellCard card = slot.placedCard;
            bool correct = (card.correctIndex == slot.slotIndex);

            Debug.Log($"Slot[{slot.slotIndex}] → Card '{card.spellName}' correctIndex={card.correctIndex} → {(correct)}");

            slot.ShowFeedback(correct);
            if (!correct) allCorrect = false;
        }

        if (allCorrect)
        {
            if (feedbackText != null) feedbackText.text = "ถูกทั้งหมด!";
            gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {
            if (feedbackText != null) feedbackText.text = "มีช่องที่ผิด";
            gameManager.LoseHeart(gameObject);
        }
    }
}