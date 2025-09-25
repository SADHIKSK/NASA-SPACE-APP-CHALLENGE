using UnityEngine;
using UnityEngine.UI;

public class PlayerSetupUI : MonoBehaviour
{
    public Button startButton;
    public Toggle toggle2D;
    public Toggle toggle3D;
    public Dropdown genderDropdown;
    public InputField nameInputField;

    private string playerType = "2D";
    private string gender = "Male";
    private string playerName = "";

    void Start()
    {
        // Setup dropdown options
        genderDropdown.ClearOptions();
        genderDropdown.AddOptions(new System.Collections.Generic.List<string> { "Male", "Female", "Other" });

        // Set up listeners
        startButton.onClick.AddListener(OnStartPressed);
        toggle2D.onValueChanged.AddListener(On2DToggled);
        toggle3D.onValueChanged.AddListener(On3DToggled);
        genderDropdown.onValueChanged.AddListener(OnGenderChanged);
        nameInputField.onEndEdit.AddListener(OnNameEntered);
    }

    void OnStartPressed()
    {
        Debug.Log($"Game Started with Player: {playerName}, Type: {playerType}, Gender: {gender}");
        // Proceed to start the game or confirm the selection
    }

    void On2DToggled(bool isOn)
    {
        if (isOn) playerType = "2D";
    }

    void On3DToggled(bool isOn)
    {
        if (isOn) playerType = "3D";
    }

    void OnGenderChanged(int index)
    {
        gender = genderDropdown.options[index].text;
    }

    void OnNameEntered(string input)
    {
        playerName = input;
    }
}