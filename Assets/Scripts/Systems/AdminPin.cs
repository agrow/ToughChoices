using UnityEngine;
using UnityEngine.InputSystem;

public class AdminPin : MonoBehaviour
{
    [Header("Scenario Manager")]
    [SerializeField] private ScenarioManager scenarioManager;

    private bool shortcutTriggered = false;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        bool ctrlHeld =
            Keyboard.current.leftCtrlKey.isPressed ||
            Keyboard.current.rightCtrlKey.isPressed;

        bool shiftHeld =
            Keyboard.current.leftShiftKey.isPressed ||
            Keyboard.current.rightShiftKey.isPressed;

        bool altHeld =
            Keyboard.current.leftAltKey.isPressed ||
            Keyboard.current.rightAltKey.isPressed;

        // Trigger once when all three keys are held
        if (ctrlHeld && shiftHeld && altHeld)
        {
            if (!shortcutTriggered)
            {
                ShowPrompt();
                shortcutTriggered = true;
            }
        }
        else
        {
            // Reset after the user releases any modifier
            shortcutTriggered = false;
        }
    }

    private void ShowPrompt()
    {
        if (scenarioManager != null)
        {
            // Opens the PIN prompt the same way the Admin button does
            scenarioManager.ShowAdminPin();
        }
    }
}