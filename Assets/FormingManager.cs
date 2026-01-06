using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Handles the forming/assembly stage with Quick Time Events
/// Shows 3 ingredients - player must press the key matching the correct ingredient
/// </summary>
public class FormingManager : MonoBehaviour
{
    public static FormingManager Instance;

    [Header("Dish Info")]
    public string DishName;
    public Sprite dishImage;

    [Header("Ingredients")]
    [Tooltip("Correct ingredients for this dish")]
    public Sprite[] correctIngredients;
    [Tooltip("Wrong ingredients that can appear as distractors")]
    public Sprite[] wrongIngredients;

    [Header("QTE Settings")]
    public int totalQTECount = 10;
    public float timePerQTE = 2f;
    [Range(0f, 1f)]
    public float requiredSuccessRate = 0.8f;

    [Header("QTE Keys")]
    public KeyCode[] possibleKeys = new KeyCode[]
    {
        KeyCode.A, KeyCode.S, KeyCode.D
    };

    [Header("UI References - Ingredient Slots")]
    [Tooltip("3 Image components to show the ingredients")]
    public Image[] ingredientSlots;
    [Tooltip("3 TextMeshPro components to show the keys above each ingredient")]
    public TextMeshProUGUI[] ingredientKeyTexts;

    [Header("UI References - General")]
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public Image timerFillImage;
  public Image dishResultImage;
    public GameObject qtePanel;
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;
    public Button startButton;
    public Button continueButton;
    public Button tryAgainButton;

    [Header("Feedback")]
    public Color successColor = Color.green;
    public Color failColor = Color.red;
    public Color normalColor = Color.white;

    // QTE State
    private int currentQTEIndex = 0;
    private int successCount = 0;
    private int failCount = 0;
    private int correctSlotIndex;
    private KeyCode correctKey;
    private float currentTimer;
    private bool qteActive = false;
    private bool waitingForInput = false;

    private string[] collectedIngredients;

    private void Awake()
    {
     Instance = this;
    }

    private void Start()
    {
        collectedIngredients = GameManager.CollectedIngredients;
     SetupUI();
        HideResults();
    }

    private void SetupUI()
    {
        if (instructionText != null)
        {
instructionText.text = $"Press the key for the correct ingredient to make {DishName}!";
        }

        if (startButton != null)
        {
            startButton.onClick.AddListener(StartQTE);
   }

    if (continueButton != null)
 {
     continueButton.onClick.AddListener(OnContinueClicked);
            continueButton.gameObject.SetActive(false);
     }

        if (tryAgainButton != null)
        {
    tryAgainButton.onClick.AddListener(OnTryAgainClicked);
            tryAgainButton.gameObject.SetActive(false);
        }

        if (qtePanel != null)
     {
            qtePanel.SetActive(false);
   }

        UpdateScoreUI();
}

    private void HideResults()
    {
     if (resultPanel != null)
     resultPanel.SetActive(false);

     if (dishResultImage != null)
       dishResultImage.gameObject.SetActive(false);

   if (continueButton != null)
            continueButton.gameObject.SetActive(false);

        if (tryAgainButton != null)
    tryAgainButton.gameObject.SetActive(false);
    }

    public void StartQTE()
    {
  if (startButton != null)
    startButton.gameObject.SetActive(false);

        if (resultPanel != null)
        resultPanel.SetActive(false);

        if (qtePanel != null)
            qtePanel.SetActive(true);

        currentQTEIndex = 0;
        successCount = 0;
      failCount = 0;

     StartCoroutine(RunQTESequence());
    }

    private IEnumerator RunQTESequence()
    {
        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < totalQTECount; i++)
        {
            currentQTEIndex = i + 1;
            yield return StartCoroutine(RunSingleQTE());
            yield return new WaitForSeconds(0.3f);
        }

        EvaluateResult();
  }

    private IEnumerator RunSingleQTE()
    {
 // Decide which slot will have the correct ingredient (0, 1, or 2)
   correctSlotIndex = Random.Range(0, 3);
        correctKey = possibleKeys[correctSlotIndex];

      // Setup the 3 ingredient slots
        SetupIngredientSlots();

        currentTimer = timePerQTE;
        waitingForInput = true;
      qteActive = true;

        UpdateScoreUI();

 // Wait for input or timeout
      while (currentTimer > 0 && waitingForInput)
        {
            currentTimer -= Time.deltaTime;
            UpdateTimerUI();
  yield return null;
        }

        // If still waiting, it's a fail (timeout)
        if (waitingForInput)
  {
   OnQTEFail();
     }

        qteActive = false;
        waitingForInput = false;
    }

    private void SetupIngredientSlots()
    {
        if (ingredientSlots == null || ingredientSlots.Length < 3) return;
    if (ingredientKeyTexts == null || ingredientKeyTexts.Length < 3) return;

    // Get a random correct ingredient
    Sprite correctSprite = null;
    if (correctIngredients != null && correctIngredients.Length > 0)
  {
        correctSprite = correctIngredients[Random.Range(0, correctIngredients.Length)];
    }

    // Get 2 random wrong ingredients
    List<Sprite> wrongList = new List<Sprite>();
    if (wrongIngredients != null && wrongIngredients.Length > 0)
  {
        List<Sprite> availableWrong = new List<Sprite>(wrongIngredients);
        for (int i = 0; i < 2 && availableWrong.Count > 0; i++)
        {
         int randomIndex = Random.Range(0, availableWrong.Count);
            wrongList.Add(availableWrong[randomIndex]);
            availableWrong.RemoveAt(randomIndex);
        }
    }

    int wrongIndex = 0;

    for (int i = 0; i < 3; i++)
    {
        // Set the key text - BIGGER and with OUTLINE
        if (ingredientKeyTexts[i] != null)
    {
            ingredientKeyTexts[i].text = possibleKeys[i].ToString();
            ingredientKeyTexts[i].fontSize = 150;
     ingredientKeyTexts[i].fontStyle = FontStyles.Bold;
         ingredientKeyTexts[i].color = Color.white;
    
       // Enable outline for better visibility
            ingredientKeyTexts[i].outlineWidth = 0.3f;
    ingredientKeyTexts[i].outlineColor = Color.black;
        }

 // Set the ingredient image
        if (ingredientSlots[i] != null)
   {
     ingredientSlots[i].color = Color.white;
      
          if (i == correctSlotIndex)
            {
 ingredientSlots[i].sprite = correctSprite;
       }
   else
   {
                if (wrongIndex < wrongList.Count)
       {
           ingredientSlots[i].sprite = wrongList[wrongIndex];
           wrongIndex++;
         }
     }
   }
    }
}

    private void Update()
    {
        if (!qteActive || !waitingForInput) return;

      // Check for any of the 3 keys
  for (int i = 0; i < possibleKeys.Length && i < 3; i++)
        {
  if (Input.GetKeyDown(possibleKeys[i]))
       {
        if (i == correctSlotIndex)
    {
OnQTESuccess();
        }
           else
            {
                OnQTEFail();
       }
  return;
 }
        }
    }

    private void OnQTESuccess()
    {
        waitingForInput = false;
        successCount++;

        // Highlight the correct slot green
        if (ingredientSlots != null && correctSlotIndex < ingredientSlots.Length)
        {
  ingredientSlots[correctSlotIndex].color = successColor;
        }
     if (ingredientKeyTexts != null && correctSlotIndex < ingredientKeyTexts.Length)
        {
     ingredientKeyTexts[correctSlotIndex].color = successColor;
 ingredientKeyTexts[correctSlotIndex].text = "?";
        }

        Debug.Log($"QTE Success! {successCount}/{currentQTEIndex}");
        UpdateScoreUI();
    }

    private void OnQTEFail()
    {
        waitingForInput = false;
        failCount++;

        // Highlight the correct slot to show what it was
        if (ingredientSlots != null && correctSlotIndex < ingredientSlots.Length)
      {
            ingredientSlots[correctSlotIndex].color = failColor;
    }
        if (ingredientKeyTexts != null && correctSlotIndex < ingredientKeyTexts.Length)
     {
            ingredientKeyTexts[correctSlotIndex].color = failColor;
         ingredientKeyTexts[correctSlotIndex].text = "?";
        }

   Debug.Log($"QTE Fail! {failCount} fails so far");
        UpdateScoreUI();
    }

    private void UpdateTimerUI()
    {
   if (timerText != null)
     {
            timerText.text = currentTimer.ToString("F1");
        }

        if (timerFillImage != null)
        {
            timerFillImage.fillAmount = currentTimer / timePerQTE;

            if (currentTimer < timePerQTE * 0.3f)
         timerFillImage.color = failColor;
    else if (currentTimer < timePerQTE * 0.6f)
   timerFillImage.color = Color.yellow;
     else
       timerFillImage.color = successColor;
   }
    }

    private void UpdateScoreUI()
    {
 if (scoreText != null)
 {
            scoreText.text = $"Progress: {currentQTEIndex}/{totalQTECount}\nSuccess: {successCount}";
        }
    }

    private void EvaluateResult()
    {
   float successRate = (float)successCount / totalQTECount;
        bool passed = successRate >= requiredSuccessRate;

        if (qtePanel != null)
      qtePanel.SetActive(false);

     if (resultPanel != null)
  resultPanel.SetActive(true);

        if (passed)
        {
         ShowSuccess(successRate);
  }
        else
        {
            ShowFailure(successRate);
 }
    }

    private void ShowSuccess(float successRate)
    {
        int percentage = Mathf.RoundToInt(successRate * 100);

   if (resultText != null)
      {
    resultText.text = $"<color=green>Congratulations!</color>\n\nYou successfully made\n<b>{DishName}</b>\n\nAccuracy: {percentage}%";
     }

   if (dishResultImage != null && dishImage != null)
    {
 dishResultImage.gameObject.SetActive(true);
 dishResultImage.sprite = dishImage;
    }

        if (continueButton != null)
      {
            continueButton.gameObject.SetActive(true);
        }

        if (tryAgainButton != null)
        {
   tryAgainButton.gameObject.SetActive(false);
        }

        Debug.Log($"Success! Made {DishName} with {percentage}% accuracy!");
    }

    private void ShowFailure(float successRate)
    {
  int percentage = Mathf.RoundToInt(successRate * 100);
    int requiredPercentage = Mathf.RoundToInt(requiredSuccessRate * 100);

        if (resultText != null)
        {
     resultText.text = $"<color=red>Oh no!</color>\n\nThe dish didn't turn out right.\n\nAccuracy: {percentage}%\nRequired: {requiredPercentage}%";
      }

        if (dishResultImage != null)
        {
            dishResultImage.gameObject.SetActive(false);
        }

  if (continueButton != null)
        {
          continueButton.gameObject.SetActive(false);
        }

  if (tryAgainButton != null)
        {
      tryAgainButton.gameObject.SetActive(true);
        }

        Debug.Log($"Failed! Only {percentage}% accuracy, needed {requiredPercentage}%");
    }

    private void OnTryAgainClicked()
    {
        HideResults();
   StartQTE();
    }

    private void OnContinueClicked()
    {
        if (GameManager.Instance != null)
        {
          GameManager.Instance.OnFormingComplete();
        }
        else
  {
          Debug.LogWarning("GameManager not found!");
  }
    }
}
