using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ListCard : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerClickHandler
{
    [Header("Data")]
    public string spellName;

    [Header("UI")]
    public TextMeshProUGUI nameText;
    public Image cardImage;

    [Header("State")]
    public bool isInList = false;

    [Header("Colors")]
    public Color colorNormal = Color.white;
    public Color colorSelected = Color.yellow;

    [HideInInspector] public bool isSelected = false;
    [HideInInspector] public ListSlot currentSlot = null;
    [HideInInspector] public ListQuizItem quizItem = null;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector2 startPosition;
    private Transform originalParent;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        originalParent = transform.parent;
        startPosition = rectTransform.anchoredPosition;
    }

    public void Init(string name)
    {
        spellName = name;
        if (nameText != null) nameText.text = name;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isInList) return;

        isSelected = !isSelected;
        if (cardImage != null)
            cardImage.color = isSelected ? colorSelected : colorNormal;

        if (quizItem != null)
            quizItem.OnCardSelected(this);
    }

    public void Deselect()
    {
        isSelected = false;
        if (cardImage != null)
            cardImage.color = colorNormal;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isInList) return;

        canvasGroup.blocksRaycasts = false;
        transform.SetParent(originalParent.root);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isInList) return;
        rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isInList) return;

        canvasGroup.blocksRaycasts = true;

        if (currentSlot == null)
            ResetPosition();
    }

    public void ResetPosition()
    {
        transform.SetParent(originalParent);
        rectTransform.anchoredPosition = startPosition;
    }

    public void PlaceInSlot(ListSlot slot)
    {
        currentSlot = slot;
        isInList = true;
        transform.SetParent(slot.transform);
        rectTransform.anchoredPosition = Vector2.zero;
    }
}