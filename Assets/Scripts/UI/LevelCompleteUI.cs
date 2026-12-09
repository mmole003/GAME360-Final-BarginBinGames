
using UnityEngine;

public class LevelCompleteUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject levelCompletePanel;

    public void ShowMenu()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
    }

    public void HideMenu()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }
}
