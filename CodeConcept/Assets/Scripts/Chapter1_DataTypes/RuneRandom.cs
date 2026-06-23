using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RuneRandom : MonoBehaviour
{
    public TextMeshProUGUI textUI;

    private RuneData runeData;

    private static List<string> typePool;

    void Awake()
    {
        typePool = new List<string>
        {
            "int", "float", "char", "string", "bool"
        };

        Shuffle(typePool);
    }

    void Start()
    {
        runeData = GetComponent<RuneData>();

        if (typePool.Count == 0)
        {
            Debug.LogError("typePool หมด!");
            return;
        }

        string type = typePool[0];
        typePool.RemoveAt(0);

        runeData.type = type;

        SetText(type);
    }

    void SetText(string type)
    {
        switch (type)
        {
            case "int":
                textUI.text = Random.Range(0, 20).ToString();
                break;

            case "float":
                textUI.text = Random.Range(0f, 20f).ToString("0.0");
                break;

            case "char":
                char c = (char)Random.Range(65, 91);
                textUI.text = "'" + c + "'";
                break;

            case "string":
                string[] words = { "cat", "dog", "code" };
                textUI.text = "\"" + words[Random.Range(0, words.Length)] + "\"";
                break;

            case "bool":
                textUI.text = (Random.value > 0.5f) ? "true" : "false";
                break;
        }
    }

    void Shuffle(List<string> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            string temp = list[i];
            list[i] = list[rand];
            list[rand] = temp;
        }
    }
}