using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class SpellSlot : MonoBehaviour, IDropHandler, ICardSlot
{
    [Header("Data")]
    public int slotIndex;

    [Header("UI")]
    public TextMeshProUGUI indexLabel;
    public Image slotBackground;

    [HideInInspector] public SpellCard placedCard = null;

    [Header("Colors")]
    public Color colorEmpty = Color.white;
    public Color colorFilled = new Color(0.8f, 0.9f, 1f);
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    void Start()
    {
        if (indexLabel != null)
            indexLabel.text = "[" + slotIndex + "]";

        ResetVisual();
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        if (dropped == null) return;

        SpellCard card = dropped.GetComponent<SpellCard>();
        if (card == null) return;

        if (placedCard != null)
        {
            placedCard.currentSlot = null;
            placedCard.ResetPosition();
            placedCard = null;
        }

        placedCard = card;
        card.PlaceInSlot(this);

        if (slotBackground != null)
            slotBackground.color = colorFilled;
    }

    public void RemoveCard()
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
            slotBackground.color = colorEmpty;
    }

    public bool IsEmpty() => placedCard == null;
}