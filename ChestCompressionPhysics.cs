using UnityEngine;
using BNG;

public class ChestCompressionPhysics : MonoBehaviour
{
    public Rigidbody chestRigidbody; // Assign the RIBS Rigidbody from the VRIF ragdoll
    public Button compressionButton; // VRIF Button for CPR input
    public float compressionForce = 500f; // Force applied during compression
    public float maxCompressionDepth = 0.05f; // Maximum depth of compression (5cm)
    public float recoilSpeed = 2f; // Speed at which the chest returns to normal
    public float compressionCooldown = 0.3f; // Minimum time between compressions

    private Vector3 initialChestPosition;
    private bool isCompressing = false;
    private float lastCompressionTime = 0f;

    private void Start ()
    {
        if (chestRigidbody == null)
        {
            Debug.LogError("Chest Rigidbody not assigned!");
        }
        else
        {
            initialChestPosition = chestRigidbody.transform.localPosition;
            chestRigidbody.freezeRotation = true; // Prevent ragdoll chest rotation
        }

        if (compressionButton != null)
        {
            compressionButton.onButtonDown.AddListener(StartCompression);
            compressionButton.onButtonUp.AddListener(EndCompression);
        }
    }

    private void FixedUpdate ()
    {
        if (!isCompressing)
        {
            RecoilChest();
        }
    }

    private void StartCompression ()
    {
        if (chestRigidbody != null && Time.time - lastCompressionTime >= compressionCooldown)
        {
            isCompressing = true;
            lastCompressionTime = Time.time; // Prevent multiple detections
            ApplyCompressionForce();
        }
    }

    private void EndCompression ()
    {
        isCompressing = false;
    }

    private void ApplyCompressionForce ()
    {
        if (chestRigidbody != null)
        {
            Vector3 compressionDirection = -chestRigidbody.transform.up; // Apply force downward
            chestRigidbody.AddForce(compressionDirection * compressionForce,ForceMode.Impulse);
            LimitCompressionDepth();
        }
    }

    private void LimitCompressionDepth ()
    {
        if (chestRigidbody != null)
        {
            Vector3 localPos = chestRigidbody.transform.localPosition;
            localPos.y = Mathf.Max(initialChestPosition.y - maxCompressionDepth,localPos.y);
            chestRigidbody.transform.localPosition = localPos;
        }
    }

    private void RecoilChest ()
    {
        if (chestRigidbody != null)
        {
            chestRigidbody.transform.localPosition = Vector3.Lerp(
                chestRigidbody.transform.localPosition,
                initialChestPosition,
                Time.fixedDeltaTime * recoilSpeed
            );
        }
    }
}
