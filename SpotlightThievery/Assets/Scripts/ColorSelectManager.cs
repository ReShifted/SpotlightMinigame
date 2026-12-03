using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ColorSelectManager : MonoBehaviour
{
    [SerializeField] private TMP_Text[] slotLabels = new TMP_Text[4];
    [SerializeField] private string[] colorNames = { "Red", "Blue", "Yellow", "Green" };
    [SerializeField] private string gameScene;

    public InputActionReference StartGameButton;

    private Dictionary<InputDevice, int> cursors = new Dictionary<InputDevice, int>();
    public TextMeshProUGUI startButtonText;

    private void OnEnable()
    {
        if (StartGameButton != null)
        {
            StartGameButton.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (StartGameButton != null)
        {
            StartGameButton.action.Disable();
        }
    }

    private void Start()
    {
        PlayerSelectionData.Clear();
        Refresh();
    }

    private void Update()
    {
        if (StartGameButton != null)
        {
            if (StartGameButton.action.WasPressedThisFrame())
            {
                StartGame();
            }
        }

        foreach (Gamepad pad in Gamepad.all)
        {
            if (pad.dpad.left.wasPressedThisFrame) Move(pad, -1);
            if (pad.leftStick.left.wasPressedThisFrame) Move(pad, -1);
            if (pad.dpad.right.wasPressedThisFrame) Move(pad, 1);
            if (pad.leftStick.right.wasPressedThisFrame) Move(pad, 1);
            if (pad.buttonSouth.wasPressedThisFrame) Pick(pad);
            if (pad.buttonEast.wasPressedThisFrame) Unpick(pad);
        }

        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.wasPressedThisFrame) Move(kb, -1);
            if (kb.leftArrowKey.wasPressedThisFrame) Move(kb, -1);
            if (kb.dKey.wasPressedThisFrame) Move(kb, 1);
            if (kb.rightArrowKey.wasPressedThisFrame) Move(kb, 1);
            if (kb.spaceKey.wasPressedThisFrame) Pick(kb);
            if (kb.enterKey.wasPressedThisFrame) Pick(kb);
            if (kb.backspaceKey.wasPressedThisFrame) Unpick(kb);
        }
    }

    private int GetCursor(InputDevice device)
    {
        if (cursors.ContainsKey(device))
        {
            return cursors[device];
        }
        return 0;
    }

    private int CountPlayers()
    {
        int count = 0;
        for (int i = 0; i < PlayerSelectionData.SlotCount; i++)
        {
            if (PlayerSelectionData.IsTaken(i))
            {
                count = count + 1;
            }
        }
        return count;
    }

    private void Move(InputDevice device, int direction)
    {
        if (PlayerSelectionData.SlotOf(device) >= 0)
        {
            return;
        }

        int cursor = GetCursor(device) + direction;
        if (cursor < 0) cursor = 3;
        if (cursor > 3) cursor = 0;

        cursors[device] = cursor;
        Refresh();
    }

    private void Pick(InputDevice device)
    {
        PlayerSelectionData.TryClaim(GetCursor(device), device);
        Refresh();
    }

    private void Unpick(InputDevice device)
    {
        PlayerSelectionData.Release(device);
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < slotLabels.Length; i++)
        {
            string text = colorNames[i];
            if (PlayerSelectionData.IsTaken(i))
            {
                text = text + "(Taken)";
            }
            else if (cursors.ContainsValue(i))
            {
                text = "> " + text + " <";
            }
            slotLabels[i].text = text;
        }

        UpdateStartButtonText();
    }

    public void StartGame()
    {
        if (CountPlayers() >= 2)
        {
            SceneManager.LoadScene(gameScene);
        }
    }

    public void UpdateStartButtonText()
    {
        if (CountPlayers() < 2)
        {
            startButtonText.text = "Waiting for more players...";
        }
        else
        {
            startButtonText.text = "Start";
        }
    }
}