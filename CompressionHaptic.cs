using UnityEngine;
using UnityEngine.XR;
using BNG;
using System.Collections;
using System.Collections.Generic;

public class CompressionHaptic : MonoBehaviour
{
    public XRNode leftHandNode = XRNode.LeftHand;
    public XRNode rightHandNode = XRNode.RightHand;
    public float vibrationIntensity = 0.5f;
    public float vibrationDuration = 0.1f;
    public Button compressionButton; // Reference to the VRIF button

    private void Start ()
    {
        if (compressionButton != null)
        {
            compressionButton.onButtonDown.AddListener(TriggerHapticFeedback);
        }
    }

    public void TriggerHapticFeedback ()
    {
        StartCoroutine(HapticPulse(leftHandNode,vibrationIntensity,vibrationDuration));
        StartCoroutine(HapticPulse(rightHandNode,vibrationIntensity,vibrationDuration));
    }

    private IEnumerator HapticPulse (XRNode node,float intensity,float duration)
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(node);
        if (device.isValid)
        {
            device.SendHapticImpulse(0,intensity,duration);
            yield return new WaitForSeconds(duration);
            device.StopHaptics();
        }
    }
}
