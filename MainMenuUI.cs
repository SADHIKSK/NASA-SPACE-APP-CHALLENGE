using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public Button startButton;
    public ScreenAndBackgroundManager screenManager;

    void Start()
    {
        startButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        if (screenManager != null)
            screenManager.ShowPlayerSelection();
    }
}