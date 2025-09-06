using UnityEngine;
using TMPro;
using UnityEngine.Events;
using System.Collections.Generic;
using System.Collections;

namespace BNG
{
    public class VRIFOverlapDetector : MonoBehaviour
    {
        public HandController leftHand; // Reference to the left hand controller
        public HandController rightHand; // Reference to the right hand controller
        public TextMeshProUGUI debugText; // TextMeshPro UI element for debugging
        public TextMeshProUGUI bpmText; // TextMeshPro UI element for BPM display
        public TextMeshProUGUI timerText; // TextMeshPro UI element for countdown timer
        public TextMeshProUGUI overlapDebugText; // TextMeshPro UI element for overlap debugging
        public GameObject gameOverCanvas; // Canvas for game over screen
        public GameObject successCanvas; // Canvas for successful CPR outcome
        public GameObject mainCanvas; // Canvas for main gameplay UI
        public TextMeshProUGUI failureReasonText; // Text element for failure reason
        public TextMeshProUGUI successText; // Text element for success message


        public float overlapDistance = 0.1f; // Maximum distance to consider as overlapping
        public bool showRuntimeVisuals = true; // Toggle runtime visuals
        public Button compressionButton; // Reference to the button for CPR compression

        public int requiredCompressions = 30; // Number of successful compressions needed
        public float targetBPM = 110f; // Target BPM for effective CPR
        public float bpmTolerance = 10f; // Allowable BPM deviation
        private List<float> compressionTimestamps = new List<float>();

        public float countdownTime = 60f; // Countdown timer duration in seconds
        private bool timerRunning = false;
        private bool countdownStarted = false;
        private bool failedDueToDisjoint = false;
        private bool cprSuccessful = false;


        public bool isOverlapping = false;
        private GameObject leftHandSphere;
        private GameObject rightHandSphere;
        private GameObject overlapSphere;
        private int successfulCompressions = 0;

        public delegate void CompressionEvent ();
        public static event CompressionEvent OnCompressionPerformed;

        public ObjectivesManager objectivesManager; // Reference to track objective completion
        private bool cprCleared = false;
        private string lastDebugMessage = ""; // Store last displayed debug message



        private void Start ()
        {
            if (showRuntimeVisuals)
            {
                leftHandSphere = CreateDebugSphere(Color.green,0.02f);
                rightHandSphere = CreateDebugSphere(Color.green,0.02f);
                overlapSphere = CreateDebugSphere(Color.red,overlapDistance);
            }

            if (compressionButton != null)
            {
                compressionButton.onButtonDown.AddListener(HandleCompression);
            }

            if (gameOverCanvas != null)
            {
                gameOverCanvas.SetActive(false);
            }
            if (mainCanvas != null)
            {
                mainCanvas.SetActive(true);
            }

            objectivesManager = FindObjectOfType<ObjectivesManager>();
            debugText.text = objectivesManager.objectiveText.text;
        }


        private void HandleCompression ()
        {
            if (!cprCleared && objectivesManager != null && objectivesManager.AreObjectivesComplete())
            {
                cprCleared = true;
                UpdateDebugText("CPR Cleared - Begin Chest Compressions!");
            }

            if (!cprCleared)
            {
                UpdateDebugText("CPR Not Cleared - Complete All Steps First!");
                StartCoroutine(RestorePreviousObjectiveText());
                return;
            }

            if (!countdownStarted)
            {
                countdownStarted = true;
                StartCoroutine(StartCountdown());
            }

            float currentTime = Time.time;
            compressionTimestamps.Add(currentTime);

            if (compressionTimestamps.Count > 1)
            {
                float interval = (compressionTimestamps[compressionTimestamps.Count - 1] - compressionTimestamps[0]) / (compressionTimestamps.Count - 1);
                float bpm = 60f / interval;
                UpdateBPMText(bpm);
            }

            if (isOverlapping && timerRunning)
            {
                successfulCompressions++;
                UpdateDebugText($"Good job! {successfulCompressions}/{requiredCompressions} compressions.");

                if (successfulCompressions >= requiredCompressions)
                {
                    timerRunning = false;
                    cprSuccessful = true;
                    StopCoroutine(StartCountdown());
                    UpdateDebugText("CPR Successful - Patient is responding!");
                    ShowSuccessScreen();
                }
            }
            else
            {
                UpdateDebugText("CPR Compression Failed - Hands not overlapping");
            }
        }

        private IEnumerator RestorePreviousObjectiveText ()
        {
            yield return new WaitForSeconds(2f);
            UpdateDebugText(lastDebugMessage);
        }

        private void Update ()
        {
            if (leftHand != null && rightHand != null)
            {
                float distance = Vector3.Distance(leftHand.transform.position,rightHand.transform.position);
                isOverlapping = distance <= overlapDistance;
                UpdateOverlapDebugText(isOverlapping ? "Hands Overlapping" : "Hands Not Overlapping");

                if (!cprSuccessful && countdownStarted && !isOverlapping && !failedDueToDisjoint)
                {
                    FailDueToDisjoint();
                }
            }
        }

        private IEnumerator StartCountdown ()
        {
            timerRunning = true;
            float timeRemaining = countdownTime;

            while (timeRemaining > 0)
            {
                UpdateTimerText(timeRemaining);
                yield return new WaitForSeconds(1f);
                timeRemaining--;
            }

            timerRunning = false;
            ShowGameOverScreen("Time's up! CPR attempt failed.");
        }

        private void FailDueToDisjoint ()
        {
            failedDueToDisjoint = true;
            timerRunning = false;
            countdownStarted = false;
            StopAllCoroutines();
            ShowGameOverScreen("CPR Failed - Hands disjointed during session.");
        }

        private void ShowGameOverScreen (string reason)
        {
            if (gameOverCanvas != null)
            {
                gameOverCanvas.SetActive(true);
            }
            if (mainCanvas != null)
            {
                mainCanvas.SetActive(false);
            }
            if (failureReasonText != null)
            {
                failureReasonText.text = reason;
            }
        }



        private GameObject CreateDebugSphere (Color color,float size)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.GetComponent<Collider>().enabled = false;
            sphere.transform.localScale = new Vector3(size,size,size);
            Renderer renderer = sphere.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Standard")) { color = color };
            return sphere;
        }

        private void UpdateBPMText (float bpm)
        {
            if (bpmText != null)
            {
                bpmText.text = $"BPM: {bpm:F1}";
            }
        }

        private void ShowSuccessScreen ()
        {
            if (successCanvas != null)
            {
                successCanvas.SetActive(true);
            }
            if (mainCanvas != null)
            {
                mainCanvas.SetActive(false);
            }
            if (successText != null)
            {
                successText.text = "CPR Successful - Patient is responding!";
            }
        }

        private void UpdateDebugText (string message)
        {
            if (debugText != null)
            {
                lastDebugMessage = debugText.text;
                debugText.text = message;
            }
        }

        private void UpdateOverlapDebugText (string message)
        {
            if (overlapDebugText != null)
            {
                overlapDebugText.text = message;
            }
        }

        private void UpdateTimerText (float timeRemaining)
        {
            if (timerText != null)
            {
                timerText.text = $"Time Left: {timeRemaining:F0} sec";
            }
        }
    }
}
