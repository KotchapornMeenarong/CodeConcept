using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ListSlot : MonoBehaviour, IDropHandler
{
    [Header("Data")]

    [SerializeField] public int slotIndex = 0;

    [Header("UI")]
    public TextMeshProUGUI indexLabel;
    public Image slotBackground;

    [Header("Colors")]
    public Color colorEmpty = new Color(0.3f, 0.3f, 0.3f, 0.5f);
    public Color colorFilled = Color.white;
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    [HideInInspector] public ListCard placedCard = null;
    [HideInInspector] public ListQuizItem quizItem = null;

    public void Setup(int index, ListQuizItem item)
    {
        quizItem = item;
        UpdateLabel();
        ResetVisual();
    }

    public void UpdateLabel()
    {
        if (indexLabel != null)
            indexLabel.text = "[" + slotIndex + "]";
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        if (dropped == null) return;

        ListCard card = dropped.GetComponent<ListCard>();
        if (card == null || card.isInList) return;

        if (quizItem != null)
            quizItem.InsertCardAtSlot(card, slotIndex);
    }

    public void SetCard(ListCard card)
    {
        placedCard = card;
        if (slotBackground != null)
            slotBackground.color = colorFilled;
    }

    public void Clear()
    {
        placedCard = null;
        ResetVisual();
    }

    public void ShowFeedback(bool correct)
    {
        if (slotBackground != null)
            slotBackground.color = correct ? colorCorrect : colorWrong;
    }

    public void ResetVisual()
    {
        if (slotBackground != null)
            slotBackground.color = placedCard != null ? colorFilled : colorEmpty;
    }

    public bool IsEmpty() => placedCard == null;
}