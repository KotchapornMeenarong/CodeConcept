using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ListQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI phaseText;
    public TextMeshProUGUI feedbackText;
    public Button btnTrash;
    public Button btnSubmit;

    [Header("Slots — 5 ช่อง")]
    public ListSlot[] slots;

    [Header("InitCards — 5 ใบ (ลากตามลำดับ Fire,Ice,Thunder,Wind,Dark)")]
    public ListCard[] initialCards;

    [Header("NewCards — 3 ใบ")]
    public ListCard[] newCards;

    [Header("Spell Data")]
    public string[] baseSpells = { "Fire", "Ice", "Thunder", "Wind", "Dark" };
    public string[] extraSpells = { "Storm", "Shadow", "Holy", "Poison", "Blaze" };

    [Header("Manager")]
    public GameManager gameManager;

    private enum Phase { Remove, Add, Done }
    private Phase phase = Phase.Remove;

    private ListCard selectedCard = null;
    private string removeTarget;
    private string addTarget;
    private int addTargetIndex;

    private ListCard[] slotCards;

    private bool submitted = false;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        slotCards = new ListCard[slots.Length];

        for (int i = 0; i < slots.Length; i++)
            slots[i].quizItem = this;

        for (int i = 0; i < initialCards.Length && i < baseSpells.Length; i++)
        {
            initialCards[i].Init(baseSpells[i]);
            initialCards[i].isInList = true;
            initialCards[i].quizItem = this;

            slotCards[i] = initialCards[i];
            slots[i].placedCard = initialCards[i];
            slots[i].ResetVisual();
        }

        GenerateQuestion();
        SetupNewCards();

        btnTrash.onClick.AddListener(OnTrashClick);
        btnSubmit.onClick.AddListener(OnSubmit);
        btnTrash.interactable = false;
        btnSubmit.interactable = false;

        UpdatePhaseText();
    }

    void GenerateQuestion()
    {
        int ri = Random.Range(0, baseSpells.Length);
        removeTarget = baseSpells[ri];

        addTarget = extraSpells[Random.Range(0, extraSpells.Length)];

        addTargetIndex = Random.Range(0, baseSpells.Length);

        if (questionText != null)
            questionText.text =
                "1. Remove \"" + removeTarget + "\"\n" +
                "2. Add \"" + addTarget + "\" at index " + addTargetIndex;
    }

    void SetupNewCards()
    {
        newCards[0].Init(addTarget);
        newCards[0].isInList = false;
        newCards[0].quizItem = this;

        List<string> extra = new List<string>(extraSpells);
        extra.Remove(addTarget);
        Shuffle(extra);

        for (int i = 0; i < newCards.Length; i++)
        {
            newCards[i].Init(extraSpells[i]);
            newCards[i].isInList = false;
            newCards[i].quizItem = this;
        }
    }
    public void OnCardSelected(ListCard card)
    {
        if (phase != Phase.Remove) return;

        if (selectedCard != null && selectedCard != card)
            selectedCard.Deselect();

        selectedCard = card.isSelected ? card : null;
        btnTrash.interactable = (selectedCard != null);
    }

    void OnTrashClick()
    {

        if (selectedCard == null || phase != Phase.Remove) return;

        int removeIdx = -1;
        for (int i = 0; i < slotCards.Length; i++)
        {
            if (slotCards[i] == selectedCard)
            {
                removeIdx = i;
                break;
            }
        }

        if (removeIdx < 0)
        {
            Debug.LogWarning("ไม่พบการ์ดใน slotCards!");
            return;
        }

        selectedCard.gameObject.SetActive(false);
        slotCards[removeIdx] = null;
        slots[removeIdx].placedCard = null;
        selectedCard = null;

        ShiftLeft(removeIdx);

        phase = Phase.Add;
        btnTrash.interactable = false;
        UpdatePhaseText();

        Debug.Log("removeIdx = " + removeIdx);
        for (int i = 0; i < slotCards.Length; i++)
            Debug.Log("slotCards[" + i + "] = " + (slotCards[i] != null ? slotCards[i].spellName : "null"));
    }
    void ShiftLeft(int fromIndex)
    {
        for (int i = fromIndex; i < slots.Length - 1; i++)
        {
            ListCard cardToMove = slotCards[i + 1];

            slotCards[i] = cardToMove;
            slots[i].placedCard = cardToMove;

            if (cardToMove != null)
            {
                cardToMove.transform.SetParent(slots[i].transform);
                cardToMove.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slots[i].ResetVisual();
            }
            else
            {
                slots[i].ResetVisual();
            }

            slots[i].UpdateLabel();
        }

        int last = slots.Length - 1;
        slotCards[last] = null;
        slots[last].placedCard = null;
        slots[last].ResetVisual();
        slots[last].UpdateLabel();
    }

    public void InsertCardAtSlot(ListCard card, int insertIndex)
    {
        if (phase != Phase.Add) return;
        if (insertIndex < 0 || insertIndex >= slots.Length) return;

        ShiftRight(insertIndex);

        slotCards[insertIndex] = card;
        slots[insertIndex].placedCard = card;
        card.isInList = true;
        card.transform.SetParent(slots[insertIndex].transform);
        card.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        slots[insertIndex].ResetVisual();
        slots[insertIndex].UpdateLabel();

        foreach (ListCard c in newCards)
        {
            if (c != card)
            {
                CanvasGroup cg = c.GetComponent<CanvasGroup>();
                if (cg != null) cg.blocksRaycasts = false;
            }
        }

        phase = Phase.Done;
        btnSubmit.interactable = true;
        UpdatePhaseText();
    }

    void ShiftRight(int fromIndex)
    {
        for (int i = slots.Length - 1; i > fromIndex; i--)
        {
            ListCard cardToMove = slotCards[i - 1];

            slotCards[i] = cardToMove;
            slots[i].placedCard = cardToMove;

            if (cardToMove != null)
            {
                cardToMove.transform.SetParent(slots[i].transform);
                cardToMove.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slots[i].ResetVisual();
            }
            else
            {
                slots[i].ResetVisual();
            }

            slots[i].UpdateLabel();
        }

        slotCards[fromIndex] = null;
        slots[fromIndex].placedCard = null;
        slots[fromIndex].ResetVisual();
    }

    void OnSubmit()
    {
        if (submitted) return;
        submitted = true;
        btnSubmit.interactable = false;

        List<string> result = new List<string>();
        foreach (ListCard c in slotCards)
            if (c != null) result.Add(c.spellName);

        Debug.Log("Result: [" + string.Join(", ", result) + "]");
        Debug.Log("removeTarget=" + removeTarget + " addTarget=" + addTarget + " addTargetIndex=" + addTargetIndex);
        Debug.Log("removeOK=" + !result.Contains(removeTarget) + " addOK index " + addTargetIndex + " = " + (result.Count > addTargetIndex ? result[addTargetIndex] : "out of range"));

        bool removeOK = !result.Contains(removeTarget);
        bool addOK = result.Count > addTargetIndex &&
                        result[addTargetIndex] == addTarget;
        bool allOK = removeOK && addOK;

        for (int i = 0; i < slots.Length; i++)
            if (slotCards[i] != null) slots[i].ShowFeedback(allOK);

        if (feedbackText != null)
        {
            if (allOK)
                feedbackText.text = "Correct!";
            else
            {
                string msg = "Wrong! ";
                if (!removeOK) msg += "Removed wrong card. ";
                if (!addOK) msg += "Added at wrong index.";
                feedbackText.text = msg;
            }
        }

        if (allOK) gameManager.CheckAnswerCorrect(gameObject);
        else gameManager.LoseHeart(gameObject);
    }

    void UpdatePhaseText()
    {
        if (phaseText == null) return;
        switch (phase)
        {
            case Phase.Remove:
                phaseText.text = "Step 1: Select card to Remove then press trash";
                break;
            case Phase.Add:
                phaseText.text = "Step 2: Drag new card to correct position";
                break;
            case Phase.Done:
                phaseText.text = "Press Submit to check";
                break;
        }
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);
            T tmp = list[i]; list[i] = list[r]; list[r] = tmp;
        }
    }
}