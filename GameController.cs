using UnityEngine;

public class GameController : MonoBehaviour
{
    public PlayerSpawner playerSpawner;
    public CameraSwitcher cameraSwitcher;
    public PlayerSetupUI playerSetupUI; // Reference to get playerType

    void StartGame()
    {
        string playerType = playerSetupUI.GetPlayerType(); // You can expose a method to get playerType
        playerSpawner.SpawnPlayer(playerType);
        cameraSwitcher.SwitchCamera(playerType);
    }
}