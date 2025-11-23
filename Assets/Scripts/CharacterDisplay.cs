using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterDisplay : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Speed of rotation in degrees per second")]
    public float rotationSpeed = 30f;

    [Header("Bob Settings")]
    [Tooltip("Enable bobbing up and down animation")]
    public bool enableBobbing = true;

    [Tooltip("Height of the bobbing motion")]
    public float bobHeight = 0.2f;

    [Tooltip("Speed of the bobbing motion")]
    public float bobSpeed = 2f;

    [Header("Control")]
    [Tooltip("Is the animation currently playing?")]
    public bool isAnimating = true;

    [Tooltip("Button to toggle animation on/off (optional)")]
    public Button toggleButton;

    [Tooltip("Text component to show Play/Pause state (optional)")]
    public TMP_Text buttonText;

    // Private variables
    private Vector3 startPosition;
    private float bobTimer = 0f;

    void Start()
    {
        // Store the initial position for bobbing calculation
        startPosition = transform.position;

        // Setup button listener if button is assigned
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(ToggleAnimation);
        }

        // Update button text initially
        UpdateButtonText();
    }

    void Update()
    {
        // Only animate if enabled
        if (isAnimating)
        {
            // Rotate the character around Y axis
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

            // Bob up and down if enabled
            if (enableBobbing)
            {
                bobTimer += Time.deltaTime * bobSpeed;

                // Calculate new Y position using sine wave for smooth motion
                float newY = startPosition.y + Mathf.Sin(bobTimer) * bobHeight;

                // Apply the new position
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            }
        }

        // Optional: Keyboard shortcut to toggle (Spacebar)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToggleAnimation();
        }
    }

    // Toggle animation on/off
    public void ToggleAnimation()
    {
        isAnimating = !isAnimating;

        // Reset bobbing position when stopping
        if (!isAnimating && enableBobbing)
        {
            transform.position = startPosition;
            bobTimer = 0f;
        }

        // Update bobbing start position when resuming
        if (isAnimating && enableBobbing)
        {
            startPosition = new Vector3(transform.position.x, startPosition.y, transform.position.z);
        }

        // Update button text
        UpdateButtonText();
    }

    // Update button text to show current state
    private void UpdateButtonText()
    {
        if (buttonText != null)
        {
            buttonText.text = isAnimating ? "Pause" : "Play";
        }
    }

    // Public methods to control from other scripts
    public void StartAnimation()
    {
        isAnimating = true;
        UpdateButtonText();
    }

    public void StopAnimation()
    {
        isAnimating = false;
        if (enableBobbing)
        {
            transform.position = startPosition;
            bobTimer = 0f;
        }
        UpdateButtonText();
    }

    public void SetRotationSpeed(float speed)
    {
        rotationSpeed = speed;
    }

    public void SetBobHeight(float height)
    {
        bobHeight = height;
    }

    public void SetBobSpeed(float speed)
    {
        bobSpeed = speed;
    }
}