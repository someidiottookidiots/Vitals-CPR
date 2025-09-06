using UnityEngine;
using UnityEngine.XR;
using BNG; // VRIF Namespace
using System.Collections;

public class CellphoneHapticFeedback : MonoBehaviour
{
    public XRNode leftHandNode = XRNode.LeftHand;
    public XRNode rightHandNode = XRNode.RightHand;
    public float hapticIntensity = 0.8f;
    public float vibrationDuration = 1.0f; // Longer duration for buzzer effect
    public float pauseBetweenVibrations = 0.5f; // Longer pause for realistic buzzer feel
    public int vibrationRepeats = 3; // Reduce repeats to match real phone buzz pattern

    private Grabbable grabbable;
    private bool isVibrating = false;

    private void Start ()
    {
        grabbable = GetComponent<Grabbable>();
    }

    private void Update ()
    {
        if (grabbable != null && grabbable.BeingHeld && !isVibrating)
        {
            StartCoroutine(PhoneVibrationPattern());
        }
    }

    private IEnumerator PhoneVibrationPattern ()
    {
        isVibrating = true;
        for (int i = 0; i < vibrationRepeats; i++)
        {
            // Simulate a longer buzzer-like vibration
            TriggerHapticFeedback(vibrationDuration);
            yield return new WaitForSeconds(vibrationDuration + pauseBetweenVibrations);
        }
        isVibrating = false;
    }

    private void TriggerHapticFeedback (float duration)
    {
        InputDevice leftDevice = InputDevices.GetDeviceAtXRNode(leftHandNode);
        InputDevice rightDevice = InputDevices.GetDeviceAtXRNode(rightHandNode);

        if (leftDevice.isValid)
        {
            leftDevice.SendHapticImpulse(0,hapticIntensity,duration);
        }
        if (rightDevice.isValid)
        {
            rightDevice.SendHapticImpulse(0,hapticIntensity,duration);
        }
    }
}
