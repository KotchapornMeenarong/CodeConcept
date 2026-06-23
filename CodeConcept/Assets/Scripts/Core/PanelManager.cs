using UnityEngine;

public class PanelManager : MonoBehaviour
{
    public GameObject[] panels;

    public void OpenPanel(int index)
    {
        CloseAll();

        if (index >= 0 && index < panels.Length)
        {
            panels[index].SetActive(true);
            panels[index].transform.SetAsLastSibling();
        }
    }

    public void CloseAll()
    {
        foreach (GameObject panel in panels)
        {
            if (panel != null)
                panel.SetActive(false);
        }
    }
}