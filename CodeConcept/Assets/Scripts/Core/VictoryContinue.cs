using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryContinue : MonoBehaviour
{
    [Header("Key ของด่านที่จะปลดล็อก")]

    public string nextLevelKey;

    [Header("Scene ของ Main Map")]

    public string mainMapScene = "Main_C1";

    public void Continue()
    {
        Debug.Log("Continue clicked! Key = " + nextLevelKey);

        if (!string.IsNullOrEmpty(nextLevelKey))
        {
            PlayerPrefs.SetInt(nextLevelKey, 1);
            PlayerPrefs.Save();
            Debug.Log("[VictoryContinue] Unlocked: " + nextLevelKey);
        }

        SceneManager.LoadScene(mainMapScene);
    }

}