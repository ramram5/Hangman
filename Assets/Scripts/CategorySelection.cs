
using UnityEngine;
using TMPro;

public class CategorySelection : MonoBehaviour
{
    public GameManager gameManager;
    public PlayerProgress playerProgress;

    public GameObject homePanel;
    public GameObject categoryPanel;
    public GameObject gamePanel;

    public TMP_Text technologyStatusText;
    public TMP_Text foodStatusText;
    public TMP_Text natureStatusText;
    public TMP_Text categoryMessageText;
    
    void Start()
{
    homePanel.SetActive(true);
    categoryPanel.SetActive(false);
    gamePanel.SetActive(false);

    UpdateCategoryStatus();
}

public void OpenCategorySelection()
{
    homePanel.SetActive(false);
    categoryPanel.SetActive(true);
    gamePanel.SetActive(false);

    UpdateCategoryStatus();
}

public void BackToHome()
{
    categoryPanel.SetActive(false);
    gamePanel.SetActive(false);
    homePanel.SetActive(true);
}

    void UpdateCategoryStatus()
    {
        technologyStatusText.text = playerProgress.IsCategoryUnlocked("Technology")
            ? "Technology - Unlocked"
            : "Technology - 100 Coins";

        foodStatusText.text = playerProgress.IsCategoryUnlocked("Food")
            ? "Food - Unlocked"
            : "Food - 100 Coins";

        natureStatusText.text = playerProgress.IsCategoryUnlocked("Nature")
            ? "Nature - Unlocked"
            : "Nature - 150 Coins";
    }

    public void SelectCategory(string category)
    {
        if (!playerProgress.IsCategoryUnlocked(category))
        {
            if (!playerProgress.TryUnlockCategoryWithCoins(category))
            {
                categoryMessageText.text = "Not enough coins!";
                return;
            }

            categoryMessageText.text = category + " unlocked!";
            UpdateCategoryStatus();
            return;
        }

        categoryPanel.SetActive(false);
        gamePanel.SetActive(true);

        gameManager.StartGameForCategory(category);
    }

    public void BackToCategories()
    {
        gamePanel.SetActive(false);
        categoryPanel.SetActive(true);

        UpdateCategoryStatus();
    }
}
