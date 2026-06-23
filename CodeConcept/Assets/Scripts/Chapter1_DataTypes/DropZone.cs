using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class DropZone : MonoBehaviour, IDropHandler
{
    public string acceptedType;
    public GameManager gameManager;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        if (dropped == null) return;

        if (eventData.pointerCurrentRaycast.gameObject != gameObject)
            return;

        RuneData rune = dropped.GetComponent<RuneData>();
        DragItem drag = dropped.GetComponent<DragItem>();
        CanvasGroup cg = dropped.GetComponent<CanvasGroup>();

        if (rune == null || drag == null || cg == null) return;

        if (rune.isLocked) return;
        rune.isLocked = true;

        cg.blocksRaycasts = false;

        if (rune.type == acceptedType)
        {
            RectTransform rt = dropped.GetComponent<RectTransform>();
            RectTransform target = GetComponent<RectTransform>();

            rt.anchoredPosition = target.anchoredPosition;

            dropped.transform.SetAsLastSibling();

            TextMeshProUGUI text = dropped.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
                text.gameObject.SetActive(false);

            rune.isPlaced = true;

            if (rune.hadWrongAnswer)
                gameManager.CheckAnswerCorrectNoScore(dropped);
            else
                gameManager.CheckAnswerCorrect(dropped);

            Debug.Log("CORRECT: " + dropped.name + (rune.hadWrongAnswer ? " (no score)" : ""));
        }

        else
        {
            drag.ResetPosition();

            rune.hadWrongAnswer = true;

            gameManager.LoseHeart(dropped);

            rune.isLocked = false;
            cg.blocksRaycasts = true;

            Debug.Log("WRONG: " + dropped.name);
        }
    }
}