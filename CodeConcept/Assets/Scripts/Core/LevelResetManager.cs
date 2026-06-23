using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelResetManager : MonoBehaviour
{
    [Header("Keys ทั้งหมดที่ต้อง Reset")]

    public string[] levelKeys = new string[]
    {
        // บทที่ 1
        "Level_1_2",
        "Level_1_3",
        "Level_1_4",
        "Level_1_5",

        // บทที่ 2
        "Level_2_1",
        "Level_2_2",
        "Level_2_3",
        "Level_2_4",
        "Level_2_5",

        // บทที่ 3
        "Level_3_1",
        "Level_3_2",
        "Level_3_3",
        "Level_3_4",
        "Level_3_5",

        // บทที่ 4
        "Level_4_1",
        "Level_4_2",
        "Level_4_3",
        "Level_4_4",
        "Level_4_5",

        // บทที่ 5
        "Level_5_1",
        "Level_5_2",
        "Level_5_3",
        "Level_5_4",
        "Level_5_5",
    };

    [Header("LevelButtons ทั้งหมดในหน้า Map")]

    public LevelButton[] levelButtons;

    [Header("UI Confirm (optional)")]
    public GameObject confirmPanel;
    public TextMeshProUGUI statusText;

    public void ResetAllLevels()
    {
        foreach (string key in levelKeys)
            PlayerPrefs.DeleteKey(key);

        PlayerPrefs.Save();

        foreach (LevelButton btn in levelButtons)
            if (btn != null) btn.RefreshState();

        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        if (statusText != null)
            statusText.text = "รีเซ็ตทุกด่านแล้ว!";

        Debug.Log("[LevelResetManager] Reset all levels done!");
    }
    public void ShowConfirm()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(true);
    }

    public void HideConfirm()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
    }
}