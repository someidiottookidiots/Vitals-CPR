using UnityEngine;
using TMPro;
using UnityEngine.XR;

public class ObjectivesManager : MonoBehaviour
{
    public XRNode leftHandNode = XRNode.LeftHand;
    public XRNode rightHandNode = XRNode.RightHand;
    public float hapticIntensity = 0.5f;
    public float hapticDuration = 0.1f;

    public TextMeshProUGUI objectiveText;
    private bool called911 = false;
    private bool checkedPulse = false;
    private bool checkedAlertness = false;
    private bool safeAreaConfirmed = false;

    private SafeAreaCheck safeAreaCheck;

    private void Start ()
    {
        safeAreaCheck = FindObjectOfType<SafeAreaCheck>();
        UpdateObjectiveText("Assess the environment for safety.");
    }

    public void OnSafeAreaConfirmed ()
    {
        if (!safeAreaConfirmed)
        {
            safeAreaConfirmed = true;
            UpdateNextObjective();
        }
    }

    public void OnCall911 ()
    {
        if (safeAreaConfirmed && !called911)
        {
            called911 = true;
            UpdateNextObjective();
        }
    }

    public void OnCheckAlertness ()
    {
        if (called911 && !checkedAlertness)
        {
            checkedAlertness = true;
            UpdateNextObjective();
        }
    }

    public void OnCheckPulse ()
    {
        if (checkedAlertness && !checkedPulse)
        {
            checkedPulse = true;
            UpdateObjectiveText("Objective Complete: Pulse Checked.");
        }
    }

    private void UpdateNextObjective ()
    {
        if (!safeAreaConfirmed)
        {
            UpdateObjectiveText("Assess the environment for safety.");
        }
        else if (safeAreaConfirmed && !called911)
        {
            UpdateObjectiveText("Objective Complete: Safe Area Confirmed. Next: Call 911.");
        }
        else if (called911 && !checkedAlertness)
        {
            UpdateObjectiveText("Objective Complete: 911 Called. Next: Check for alertness.");
        }
        else if (checkedAlertness && !checkedPulse)
        {
            UpdateObjectiveText("Objective Complete: Alertness Checked. Next: Check for a pulse.");
        }
    }

    private void UpdateObjectiveText (string message)
    {
        if (objectiveText != null)
        {
            objectiveText.text = message;
        }
    }

    public bool AreObjectivesComplete ()
    {
        return safeAreaConfirmed && called911 && checkedAlertness && checkedPulse;
    }
}
