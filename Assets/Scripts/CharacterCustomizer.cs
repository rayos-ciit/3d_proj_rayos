using UnityEngine;
using UnityEngine.UI;

public class CharacterCustomizer : MonoBehaviour
{
    [Header("Character Parts")]
    [Tooltip("Assign all helmet model GameObjects here")]
    public GameObject[] helmetStyles;

    [Tooltip("Assign all chest/torso model GameObjects here")]
    public GameObject[] chestStyles;

    [Tooltip("Assign all arm model GameObjects here")]
    public GameObject[] armStyles;

    [Tooltip("Assign all belt model GameObjects here")]
    public GameObject[] beltStyles;

    [Tooltip("Assign all leg/pants model GameObjects here")]
    public GameObject[] legStyles;

    [Tooltip("Assign all feet/shoe model GameObjects here")]
    public GameObject[] feetStyles;

    [Header("Body Settings")]
    [Tooltip("Assign the male body GameObject")]
    public GameObject maleBody;

    [Tooltip("Assign the female body GameObject")]
    public GameObject femaleBody;

    [Tooltip("Assign the Renderer component for the body (for skin color)")]
    public Renderer bodyRenderer;

    [Header("Skin Tone Colors")]
    [Tooltip("Add different skin tone colors here")]
    public Color[] skinTones;

    [Header("UI Buttons (Optional - for testing)")]
    public Button nextHelmetButton;
    public Button prevHelmetButton;
    public Button nextChestButton;
    public Button prevChestButton;
    public Button nextArmButton;
    public Button prevArmButton;
    public Button nextBeltButton;
    public Button prevBeltButton;
    public Button nextLegButton;
    public Button prevLegButton;
    public Button nextFeetButton;
    public Button prevFeetButton;
    public Button genderToggleButton;
    public Button nextSkinToneButton;
    public Button prevSkinToneButton;

    // Current indices
    private int currentHelmetIndex = 0;
    private int currentChestIndex = 0;
    private int currentArmIndex = 0;
    private int currentBeltIndex = 0;
    private int currentLegIndex = 0;
    private int currentFeetIndex = 0;
    private int currentSkinToneIndex = 0;
    private bool isMale = true;

    void Start()
    {
        // Initialize - show first option for each category
        UpdateHelmet();
        UpdateChest();
        UpdateArms();
        UpdateBelt();
        UpdateLegs();
        UpdateFeet();
        UpdateGender();
        UpdateSkinTone();

        // Setup button listeners if buttons are assigned
        if (nextHelmetButton) nextHelmetButton.onClick.AddListener(NextHelmet);
        if (prevHelmetButton) prevHelmetButton.onClick.AddListener(PreviousHelmet);
        if (nextChestButton) nextChestButton.onClick.AddListener(NextChest);
        if (prevChestButton) prevChestButton.onClick.AddListener(PreviousChest);
        if (nextArmButton) nextArmButton.onClick.AddListener(NextArm);
        if (prevArmButton) prevArmButton.onClick.AddListener(PreviousArm);
        if (nextBeltButton) nextBeltButton.onClick.AddListener(NextBelt);
        if (prevBeltButton) prevBeltButton.onClick.AddListener(PreviousBelt);
        if (nextLegButton) nextLegButton.onClick.AddListener(NextLeg);
        if (prevLegButton) prevLegButton.onClick.AddListener(PreviousLeg);
        if (nextFeetButton) nextFeetButton.onClick.AddListener(NextFeet);
        if (prevFeetButton) prevFeetButton.onClick.AddListener(PreviousFeet);
        if (genderToggleButton) genderToggleButton.onClick.AddListener(ToggleGender);
        if (nextSkinToneButton) nextSkinToneButton.onClick.AddListener(NextSkinTone);
        if (prevSkinToneButton) prevSkinToneButton.onClick.AddListener(PreviousSkinTone);
    }

    // Helmet Methods
    public void NextHelmet()
    {
        if (helmetStyles.Length == 0) return;
        currentHelmetIndex = (currentHelmetIndex + 1) % helmetStyles.Length;
        UpdateHelmet();
    }

    public void PreviousHelmet()
    {
        if (helmetStyles.Length == 0) return;
        currentHelmetIndex--;
        if (currentHelmetIndex < 0) currentHelmetIndex = helmetStyles.Length - 1;
        UpdateHelmet();
    }

    private void UpdateHelmet()
    {
        // Disable all helmets
        foreach (GameObject helmet in helmetStyles)
        {
            if (helmet != null) helmet.SetActive(false);
        }

        // Enable current helmet
        if (helmetStyles.Length > 0 && helmetStyles[currentHelmetIndex] != null)
        {
            helmetStyles[currentHelmetIndex].SetActive(true);
        }
    }

    // Chest Methods
    public void NextChest()
    {
        if (chestStyles.Length == 0) return;
        currentChestIndex = (currentChestIndex + 1) % chestStyles.Length;
        UpdateChest();
    }

    public void PreviousChest()
    {
        if (chestStyles.Length == 0) return;
        currentChestIndex--;
        if (currentChestIndex < 0) currentChestIndex = chestStyles.Length - 1;
        UpdateChest();
    }

    private void UpdateChest()
    {
        foreach (GameObject chest in chestStyles)
        {
            if (chest != null) chest.SetActive(false);
        }

        if (chestStyles.Length > 0 && chestStyles[currentChestIndex] != null)
        {
            chestStyles[currentChestIndex].SetActive(true);
        }
    }

    // Arm Methods
    public void NextArm()
    {
        if (armStyles.Length == 0) return;
        currentArmIndex = (currentArmIndex + 1) % armStyles.Length;
        UpdateArms();
    }

    public void PreviousArm()
    {
        if (armStyles.Length == 0) return;
        currentArmIndex--;
        if (currentArmIndex < 0) currentArmIndex = armStyles.Length - 1;
        UpdateArms();
    }

    private void UpdateArms()
    {
        foreach (GameObject arm in armStyles)
        {
            if (arm != null) arm.SetActive(false);
        }

        if (armStyles.Length > 0 && armStyles[currentArmIndex] != null)
        {
            armStyles[currentArmIndex].SetActive(true);
        }
    }

    // Belt Methods
    public void NextBelt()
    {
        if (beltStyles.Length == 0) return;
        currentBeltIndex = (currentBeltIndex + 1) % beltStyles.Length;
        UpdateBelt();
    }

    public void PreviousBelt()
    {
        if (beltStyles.Length == 0) return;
        currentBeltIndex--;
        if (currentBeltIndex < 0) currentBeltIndex = beltStyles.Length - 1;
        UpdateBelt();
    }

    private void UpdateBelt()
    {
        foreach (GameObject belt in beltStyles)
        {
            if (belt != null) belt.SetActive(false);
        }

        if (beltStyles.Length > 0 && beltStyles[currentBeltIndex] != null)
        {
            beltStyles[currentBeltIndex].SetActive(true);
        }
    }

    // Leg Methods
    public void NextLeg()
    {
        if (legStyles.Length == 0) return;
        currentLegIndex = (currentLegIndex + 1) % legStyles.Length;
        UpdateLegs();
    }

    public void PreviousLeg()
    {
        if (legStyles.Length == 0) return;
        currentLegIndex--;
        if (currentLegIndex < 0) currentLegIndex = legStyles.Length - 1;
        UpdateLegs();
    }

    private void UpdateLegs()
    {
        foreach (GameObject leg in legStyles)
        {
            if (leg != null) leg.SetActive(false);
        }

        if (legStyles.Length > 0 && legStyles[currentLegIndex] != null)
        {
            legStyles[currentLegIndex].SetActive(true);
        }
    }

    // Feet Methods
    public void NextFeet()
    {
        if (feetStyles.Length == 0) return;
        currentFeetIndex = (currentFeetIndex + 1) % feetStyles.Length;
        UpdateFeet();
    }

    public void PreviousFeet()
    {
        if (feetStyles.Length == 0) return;
        currentFeetIndex--;
        if (currentFeetIndex < 0) currentFeetIndex = feetStyles.Length - 1;
        UpdateFeet();
    }

    private void UpdateFeet()
    {
        foreach (GameObject feet in feetStyles)
        {
            if (feet != null) feet.SetActive(false);
        }

        if (feetStyles.Length > 0 && feetStyles[currentFeetIndex] != null)
        {
            feetStyles[currentFeetIndex].SetActive(true);
        }
    }

    // Gender Methods
    public void ToggleGender()
    {
        isMale = !isMale;
        UpdateGender();
    }

    private void UpdateGender()
    {
        if (maleBody != null) maleBody.SetActive(isMale);
        if (femaleBody != null) femaleBody.SetActive(!isMale);
    }

    // Skin Tone Methods
    public void NextSkinTone()
    {
        if (skinTones.Length == 0) return;
        currentSkinToneIndex = (currentSkinToneIndex + 1) % skinTones.Length;
        UpdateSkinTone();
    }

    public void PreviousSkinTone()
    {
        if (skinTones.Length == 0) return;
        currentSkinToneIndex--;
        if (currentSkinToneIndex < 0) currentSkinToneIndex = skinTones.Length - 1;
        UpdateSkinTone();
    }

    private void UpdateSkinTone()
    {
        if (bodyRenderer != null && skinTones.Length > 0)
        {
            // Apply skin tone color to the body material
            bodyRenderer.material.color = skinTones[currentSkinToneIndex];
        }
    }

    // Optional: Keyboard shortcuts for testing
    void Update()
    {
        // Helmet - Q/W keys
        if (Input.GetKeyDown(KeyCode.Q)) PreviousHelmet();
        if (Input.GetKeyDown(KeyCode.W)) NextHelmet();

        // Chest - A/S keys
        if (Input.GetKeyDown(KeyCode.A)) PreviousChest();
        if (Input.GetKeyDown(KeyCode.S)) NextChest();

        // Arms - Z/X keys
        if (Input.GetKeyDown(KeyCode.Z)) PreviousArm();
        if (Input.GetKeyDown(KeyCode.X)) NextArm();

        // Belt - E/R keys
        if (Input.GetKeyDown(KeyCode.E)) PreviousBelt();
        if (Input.GetKeyDown(KeyCode.R)) NextBelt();

        // Legs - D/F keys
        if (Input.GetKeyDown(KeyCode.D)) PreviousLeg();
        if (Input.GetKeyDown(KeyCode.F)) NextLeg();

        // Feet - T/Y keys
        if (Input.GetKeyDown(KeyCode.T)) PreviousFeet();
        if (Input.GetKeyDown(KeyCode.Y)) NextFeet();

        // Gender - G key
        if (Input.GetKeyDown(KeyCode.G)) ToggleGender();

        // Skin Tone - C/V keys
        if (Input.GetKeyDown(KeyCode.C)) PreviousSkinTone();
        if (Input.GetKeyDown(KeyCode.V)) NextSkinTone();
    }
}