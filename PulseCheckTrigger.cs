using UnityEngine;
using System.Collections;
using UnityEngine.XR;

public class PulseCheckTrigger : MonoBehaviour
{
    public float requiredHoldTime = 3.0f; // Time required to hold hand in place
    private bool isHolding = false;
    private float holdTimer = 0f;
    private bool pulseChecked = false;

    public XRNode leftHandNode = XRNode.LeftHand;
    public XRNode rightHandNode = XRNode.RightHand;
    public float hapticIntensity = 0.5f;
    public float hapticDuration = 0.1f;
    public float heartbeatInterval = 0.5f; // Time between heartbeat pulses

    private void OnTriggerEnter (Collider other)
    {
        if (!pulseChecked && other.CompareTag("PlayerHand")) // Ensure only the player's hand triggers it
        {
            isHolding = true;
            StartCoroutine(HoldForPulseCheck());
            StartCoroutine(TriggerHeartbeatHaptics());
        }
    }

    private void OnTriggerExit (Collider other)
    {
        if (!pulseChecked && other.CompareTag("PlayerHand"))
        {
            isHolding = false;
            holdTimer = 0f; // Reset timer if hand is removed early
            StopAllCoroutines(); // Stop heartbeat haptic feedback when hand is removed
        }
    }

    private IEnumerator HoldForPulseCheck ()
    {
        while (isHolding && holdTimer < requiredHoldTime)
        {
            holdTimer += Time.deltaTime;
            yield return null;
        }

        if (holdTimer >= requiredHoldTime)
        {
            CompletePulseCheck();
        }
    }

    private void CompletePulseCheck ()
    {
        ObjectivesManager objectivesManager = FindObjectOfType<ObjectivesManager>();
        if (objectivesManager != null)
        {
            objectivesManager.OnCheckPulse();
        }
        pulseChecked = true;
        StopAllCoroutines(); // Stop heartbeat effect when check is completed
        Destroy(gameObject); // Remove trigger after successful check
    }

    private IEnumerator TriggerHeartbeatHaptics ()
    {
        InputDevice leftDevice = InputDevices.GetDeviceAtXRNode(leftHandNode);
        InputDevice rightDevice = InputDevices.GetDeviceAtXRNode(rightHandNode);

        while (isHolding)
        {
            // Simulate a heartbeat pattern (double pulse)
            if (leftDevice.isValid)
            {
                leftDevice.SendHapticImpulse(0,hapticIntensity,hapticDuration);
            }
            if (rightDevice.isValid)
            {
                rightDevice.SendHapticImpulse(0,hapticIntensity,hapticDuration);
            }
            yield return new WaitForSeconds(hapticDuration * 1.5f);

            if (leftDevice.isValid)
            {
                leftDevice.SendHapticImpulse(0,hapticIntensity,hapticDuration);
            }
            if (rightDevice.isValid)
            {
                rightDevice.SendHapticImpulse(0,hapticIntensity,hapticDuration);
            }

            yield return new WaitForSeconds(heartbeatInterval); // Wait before the next heartbeat
        }
    }
}
