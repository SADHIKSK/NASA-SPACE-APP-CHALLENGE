using UnityEngine;
using UnityEngine.UI;

public class ScreenAndBackgroundManager : MonoBehaviour
{
    [Header("Screen Panels")]
    public GameObject mainMenuPanel;
    public GameObject playerSelectionPanel;
    public GameObject gamePanel;

    [Header("Background")]
    public Image backgroundImage; // Assign a UI Image that fills the screen, or use Camera for camera background
    public Sprite mainMenuBg;
    public Sprite selectionBg;
    public Sprite gameBg;

    [Header("Camera (for color changes)")]
    public Camera mainCamera;

    // Call this to show a specific panel and change background
    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        playerSelectionPanel.SetActive(false);
        gamePanel.SetActive(false);

        if (backgroundImage != null && mainMenuBg != null)
            backgroundImage.sprite = mainMenuBg;

        if (mainCamera != null)
            mainCamera.backgroundColor = Color.blue;
    }

    public void ShowPlayerSelection()
    {
        mainMenuPanel.SetActive(false);
        playerSelectionPanel.SetActive(true);
        gamePanel.SetActive(false);

        if (backgroundImage != null && selectionBg != null)
            backgroundImage.sprite = selectionBg;

        if (mainCamera != null)
            mainCamera.backgroundColor = Color.green;
    }

    public void ShowGameScreen()
    {
        mainMenuPanel.SetActive(false);
        playerSelectionPanel.SetActive(false);
        gamePanel.SetActive(true);

        if (backgroundImage != null && gameBg != null)
            backgroundImage.sprite = gameBg;

        if (mainCamera != null)
            mainCamera.backgroundColor = Color.black;
    }
}