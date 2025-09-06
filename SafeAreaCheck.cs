using UnityEngine;
using System.Collections.Generic;

public class SafeAreaCheck : MonoBehaviour
{
    public bool needsToMoveDummy = false; // Toggle to require moving the dummy
    public bool needsToRemoveHazards = false; // Toggle to require hazard removal
    public bool autoComplete = false; // Automatically complete safe area objective

    public Transform safeSpot; // The designated safe spot for the dummy
    public GameObject dummy; // The dummy that needs to be moved
    public List<Transform> hazardObjects; // List of objects considered hazards

    private Dictionary<Transform,Vector3> originalPositions = new Dictionary<Transform,Vector3>();
    private bool hazardsCleared = false;
    private bool dummyInSafeSpot = false;
    private bool safeAreaConfirmed = false;

    private ObjectivesManager objectivesManager;

    private void Start ()
    {
        objectivesManager = FindObjectOfType<ObjectivesManager>();

        if (hazardObjects != null && hazardObjects.Count > 0)
        {
            foreach (Transform hazard in hazardObjects)
            {
                originalPositions[hazard] = hazard.position;
            }
        }
        else if (!needsToRemoveHazards) // Only assume cleared if the requirement is off
        {
            hazardsCleared = true;
        }
    }

    private void Update ()
    {
        if (!safeAreaConfirmed)
        {
            CheckHazards();
            CheckDummyPosition();
            EvaluateSafeArea();
        }
    }

    private void CheckHazards ()
    {
        if (needsToRemoveHazards && hazardObjects.Count > 0)
        {
            bool allMoved = true;
            foreach (Transform hazard in hazardObjects)
            {
                if (hazard != null && Vector3.Distance(hazard.position,originalPositions[hazard]) < 0.1f)
                {
                    allMoved = false;
                    break;
                }
            }
            hazardsCleared = allMoved;
        }
        else if (!needsToRemoveHazards)
        {
            hazardsCleared = true;
        }
    }

    private void CheckDummyPosition ()
    {
        if (needsToMoveDummy && dummy != null && safeSpot != null)
        {
            dummyInSafeSpot = Vector3.Distance(dummy.transform.position,safeSpot.position) < 0.5f;
        }
        else if (!needsToMoveDummy)
        {
            dummyInSafeSpot = true;
        }
    }

    private void EvaluateSafeArea ()
    {
        if (autoComplete || (hazardsCleared && dummyInSafeSpot))
        {
            safeAreaConfirmed = true;
            if (objectivesManager != null)
            {
                objectivesManager.OnSafeAreaConfirmed();
            }
            Debug.Log("Safe area confirmed. Proceed to next step.");
        }
    }
}
