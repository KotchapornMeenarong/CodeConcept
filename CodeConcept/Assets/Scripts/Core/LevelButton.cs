using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [Header("Key ของด่านนี้")]
    public string unlockKey;

    [Header("ปลดล็อกตั้งแต่ต้น (ด่านแรกของแต่ละบท)")]
    public bool unlockedByDefault = false;

    [Header("UI")]
    public Button button;
    public GameObject lockIcon;
    public GameObject glowEffect;

    void Start()
    {
        RefreshState();
    }

    public void RefreshState()
    {
        bool isUnlocked = unlockedByDefault || PlayerPrefs.GetInt(unlockKey, 0) == 1;

        if (button != null)
            button.interactable = isUnlocked;

        if (lockIcon != null)
            lockIcon.SetActive(!isUnlocked);

        if (glowEffect != null)
            glowEffect.SetActive(isUnlocked);
    }
}