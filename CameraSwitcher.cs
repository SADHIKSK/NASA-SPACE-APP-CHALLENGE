using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera camera2D;
    public Camera camera3D;

    public void SwitchCamera(string playerType)
    {
        if (camera2D != null && camera3D != null)
        {
            camera2D.gameObject.SetActive(playerType == "2D");
            camera3D.gameObject.SetActive(playerType == "3D");
        }
    }
}