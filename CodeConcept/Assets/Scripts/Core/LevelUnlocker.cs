using UnityEngine;

public class LevelUnlocker : MonoBehaviour
{
    public void Unlock(string key)
    {
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();

        Debug.Log("[LevelUnlocker] Unlocked: " + key);
    }

    public void UnlockMultiple(string[] keys)
    {
        foreach (string key in keys)
        {
            PlayerPrefs.SetInt(key, 1);
            Debug.Log("[LevelUnlocker] Unlocked: " + key);
        }
        PlayerPrefs.Save();
    }
}