using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Dish Info")]
    public string DishName;

    [Header("Required Ingredients")]
    [Tooltip("Add ingredient names and their required amounts")]
    public List<IngredientRequirement> requiredIngredients = new List<IngredientRequirement>();

    [Header("UI References")]
    [Tooltip("Parent panel with Vertical Layout Group component")]
    public Transform ingredientListPanel;
    public GameObject levelCompletePanel;

    [Header("Punishment Settings")]
    public int maxLives = 3;
    public TextMeshProUGUI livesText;

    [Header("Scene Transition")]
    public float delayBeforeTransition = 2f;

    private int currentLives;

    // Dictionary to track collected amounts
    private Dictionary<string, int> collectedIngredients = new Dictionary<string, int>();
    private Dictionary<string, int> requiredAmounts = new Dictionary<string, int>();
    private Dictionary<string, TextMeshProUGUI> ingredientUITexts = new Dictionary<string, TextMeshProUGUI>();
    private Dictionary<string, Image> ingredientUIIcons = new Dictionary<string, Image>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentLives = maxLives;
        UpdateLivesUI();
        InitializeIngredients();
        CreateUI();
    }

    private void InitializeIngredients()
    {
        foreach (var ingredient in requiredIngredients)
        {
            requiredAmounts[ingredient.ingredientName] = ingredient.amount;
            collectedIngredients[ingredient.ingredientName] = 0;
        }
    }

    private void CreateUI()
    {
        if (ingredientListPanel == null)
        {
            Debug.LogWarning("ingredientListPanel not set in LevelManager!");
            return;
        }

        // Clear any existing UI items first
        foreach (Transform child in ingredientListPanel)
        {
            Destroy(child.gameObject);
        }
        ingredientUITexts.Clear();
        ingredientUIIcons.Clear();

        // Create a row for each ingredient with icon and text
        foreach (var ingredient in requiredIngredients)
        {
            // Create row container with Horizontal Layout Group
            GameObject rowObj = new GameObject(ingredient.ingredientName + "_Row");
            rowObj.transform.SetParent(ingredientListPanel, false);
            
            RectTransform rowRect = rowObj.AddComponent<RectTransform>();
            rowRect.sizeDelta = new Vector2(300, 50);
            
            HorizontalLayoutGroup rowLayout = rowObj.AddComponent<HorizontalLayoutGroup>();
            rowLayout.spacing = 10;
            rowLayout.childAlignment = TextAnchor.MiddleLeft;
            rowLayout.childControlWidth = false;
            rowLayout.childControlHeight = false;
            rowLayout.childForceExpandWidth = false;
            rowLayout.childForceExpandHeight = false;

            // Create icon
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(rowObj.transform, false);
            
            Image icon = iconObj.AddComponent<Image>();
            if (ingredient.icon != null)
            {
                icon.sprite = ingredient.icon;
            }
            icon.preserveAspect = true;
            
            RectTransform iconRect = iconObj.GetComponent<RectTransform>();
            iconRect.sizeDelta = new Vector2(40, 40);
            
            ingredientUIIcons[ingredient.ingredientName] = icon;

            // Create text using TextMeshPro
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(rowObj.transform, false);

            TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = $"{ingredient.ingredientName}: 0/{ingredient.amount}";
            text.fontSize = 24;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.MidlineLeft;

            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.sizeDelta = new Vector2(250, 40);

            ingredientUITexts[ingredient.ingredientName] = text;
        }
    }

    public void CollectIngredient(string ingredientName)
    {
        // Check if this ingredient is needed
        if (!requiredAmounts.ContainsKey(ingredientName))
        {
            // Wrong ingredient - punish player
            WrongIngredientCollected(ingredientName);
            return;
        }

        // Check if we already have enough
        if (collectedIngredients[ingredientName] >= requiredAmounts[ingredientName])
        {
            // Already have enough - punish player
            WrongIngredientCollected(ingredientName);
            return;
        }

        // Collect the ingredient
        collectedIngredients[ingredientName]++;
        UpdateUI(ingredientName);

        // Check if level is complete
        if (CheckLevelComplete())
        {
            LevelComplete();
        }
    }

    private void WrongIngredientCollected(string ingredientName)
    {
        currentLives--;
        Debug.Log($"Wrong ingredient collected: {ingredientName}! Lives remaining: {currentLives}");
        UpdateLivesUI();

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = $"Lives: {currentLives}";
        }
    }

    private void GameOver()
    {
        Debug.Log("Game Over! You collected too many wrong ingredients!");
        
        // Restart the current scene after a delay
        if (GameManager.Instance != null)
        {
            Invoke(nameof(RestartScene), 2f);
        }
    }

    private void RestartScene()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartCurrentScene();
        }
    }

    private void UpdateUI(string ingredientName)
    {
        if (ingredientUITexts.ContainsKey(ingredientName))
        {
            TextMeshProUGUI text = ingredientUITexts[ingredientName];
            int collected = collectedIngredients[ingredientName];
            int required = requiredAmounts[ingredientName];

            // Mark as complete if collected enough
            if (collected >= required)
            {
                text.text = $"<s>{ingredientName}: {collected}/{required}</s> ?";
                text.fontStyle = FontStyles.Italic;
                text.color = Color.green;
                
                // Dim the icon when complete
                if (ingredientUIIcons.ContainsKey(ingredientName))
                {
                    ingredientUIIcons[ingredientName].color = new Color(0.5f, 1f, 0.5f, 0.7f);
                }
            }
            else
            {
                text.text = $"{ingredientName}: {collected}/{required}";
            }
        }
    }

    private bool CheckLevelComplete()
    {
        foreach (var ingredient in requiredIngredients)
        {
            if (collectedIngredients[ingredient.ingredientName] < requiredAmounts[ingredient.ingredientName])
            {
                return false;
            }
        }
        return true;
    }

    private void LevelComplete()
    {
        Debug.Log($"Level Complete! You made {DishName}!");

        // Show level complete UI if available
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }

        // Prepare collected ingredients list for forming stage
        List<string> collected = new List<string>();
        foreach (var ingredient in requiredIngredients)
        {
            for (int i = 0; i < collectedIngredients[ingredient.ingredientName]; i++)
            {
                collected.Add(ingredient.ingredientName);
            }
        }

        // Transition to forming stage
        if (GameManager.Instance != null)
        {
            Invoke(nameof(TransitionToFormingStage), delayBeforeTransition);
        }
    }

    private void TransitionToFormingStage()
    {
        // Prepare collected ingredients list
        List<string> collected = new List<string>();
        foreach (var ingredient in requiredIngredients)
        {
            for (int i = 0; i < collectedIngredients[ingredient.ingredientName]; i++)
            {
                collected.Add(ingredient.ingredientName);
            }
        }

        GameManager.Instance.OnCollectionComplete(collected.ToArray());
    }

    public bool IsIngredientNeeded(string ingredientName)
    {
        // Return true for ANY ingredient so Girl can collect it
        // The punishment logic is handled in CollectIngredient
        return true;
    }
}

[System.Serializable]
public class IngredientRequirement
{
    public string ingredientName;
    public int amount;
    public Sprite icon;
}
