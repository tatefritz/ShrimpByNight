using UnityEngine;

public class WinScript : MonoBehaviour
{
    [Header("UI Reference")]
    [Tooltip("Drag your UI Image GameObject here.")]
    public GameObject victoryImage;

    [Header("Settings")]
    [Tooltip("Time in seconds the player needs to survive.")]
    public float survivalTimeRequired = 60f;

    private float timer = 0f;
    private bool hasSurvived = false;

    void Start()
    {
        // Make sure the image is hidden when the game starts
        if (victoryImage != null)
        {
            victoryImage.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Victory Image reference is not assigned in the Inspector!");
        }
    }

    public void TriggerSurvival()
    {
		if (hasSurvived == false) {
        hasSurvived = true;

        // Show the PNG image
        if (victoryImage != null)
        {
            victoryImage.SetActive(true);
        }
		}
    }
}