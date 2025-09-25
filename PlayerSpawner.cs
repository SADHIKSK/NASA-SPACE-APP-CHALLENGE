using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject player2DPrefab;
    public GameObject player3DPrefab;

    private GameObject currentPlayer;

    // Call this method after selection is made and before game starts
    public void SpawnPlayer(string playerType)
    {
        if (currentPlayer != null)
            Destroy(currentPlayer);

        if (playerType == "2D" && player2DPrefab != null)
        {
            currentPlayer = Instantiate(player2DPrefab, Vector3.zero, Quaternion.identity);
        }
        else if (playerType == "3D" && player3DPrefab != null)
        {
            currentPlayer = Instantiate(player3DPrefab, Vector3.zero, Quaternion.identity);
        }
    }
}