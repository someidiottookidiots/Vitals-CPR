using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionTrigger : MonoBehaviour
{
    public string nextSceneName; // Name of the scene to load
    private Image fadeImage;
    private Canvas fadeCanvas;
    private bool isFading = false;
    private float fadeDuration = 1.0f; // Duration of the fade effect
    private float blackScreenDuration = 2.0f; // Duration the screen stays black

    private void Start ()
    {
        // Setup WorldSpace fade image
        GameObject fadeObject = new GameObject("FadeEffect");
        fadeCanvas = fadeObject.AddComponent<Canvas>();
        fadeCanvas.renderMode = RenderMode.WorldSpace;

        // Place the canvas in front of the VR camera
        Transform vrCamera = Camera.main.transform;
        fadeCanvas.transform.SetParent(vrCamera,false);
        fadeCanvas.transform.localPosition = new Vector3(0,0,0.5f); // Slightly in front of the camera
        fadeCanvas.transform.localRotation = Quaternion.identity;

        // Adjust the size of the canvas
        RectTransform canvasRect = fadeCanvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(2,2); // Adjust based on your field of view

        // Add the fade image
        fadeImage = fadeObject.AddComponent<Image>();
        fadeImage.color = new Color(0,0,0,0); // Start transparent
    }

    private void OnTriggerEnter (Collider other)
    {
        if (!isFading && other.CompareTag("Player")) // Ensure only the player triggers it
        {
            StartCoroutine(FadeSequence());
        }
    }

    private IEnumerator FadeSequence ()
    {
        isFading = true;

        // Fade to black
        yield return StartCoroutine(FadeToBlack());

        // Wait for a moment before changing scenes
        yield return new WaitForSeconds(blackScreenDuration);

        // Load the next scene
        Debug.Log("Quitting game");
        Application.Quit();
        
    }

    private IEnumerator FadeToBlack ()
    {
        float elapsedTime = 0;

        while (elapsedTime < fadeDuration)
        {
            fadeImage.color = new Color(0,0,0,Mathf.Lerp(0,1,elapsedTime / fadeDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        fadeImage.color = Color.black; // Ensure it's fully black at the end
    }
}
