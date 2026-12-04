
using UnityEngine;


public class PlayerProgress : MonoBehaviour
{
    public int coins;
    public TMPro.TMP_Text coinsText;
    

    void Awake()
    {
        LoadProgress();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        SaveProgress();
        UpdateCoinsDisplay();
    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount)
        {
            return false;
        }

        coins -= amount;
        SaveProgress();
        UpdateCoinsDisplay();

        return true;
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt("Coins", coins);
        PlayerPrefs.Save();
    }

    public void LoadProgress()
    {
        coins = PlayerPrefs.GetInt("Coins", 0);
        
        UpdateCoinsDisplay();
    }
    public void UpdateCoinsDisplay()
{
    if (coinsText != null)
    {
        coinsText.text = "Coins: " + coins;
    }
}

public bool CompleteWord(string category, string word)
{
    string key = "Completed_" + category + "_" + word;

    if (PlayerPrefs.GetInt(key, 0) == 1)
    {
        return false;
    }

    PlayerPrefs.SetInt(key, 1);

    int count = GetCompletedWordCount(category);
    PlayerPrefs.SetInt("CompletedCount_" + category, count + 1);

    PlayerPrefs.Save();

    return true;
}

public int GetCompletedWordCount(string category)
{
    return PlayerPrefs.GetInt("CompletedCount_" + category, 0);
}
public bool ClaimCategoryBonus(string category)
{
    string key = "CategoryBonus_" + category;

    if (PlayerPrefs.GetInt(key, 0) == 1)
    {
        return false;
    }

    if (GetCompletedWordCount(category) < 10)
    {
        return false;
    }

    PlayerPrefs.SetInt(key, 1);
    PlayerPrefs.Save();

    AddCoins(50);

    return true;
}
public bool IsWordCompleted(string category, string word)
{
    string key = "Completed_" + category + "_" + word;

    return PlayerPrefs.GetInt(key, 0) == 1;
}

public void AddLossRewardOnce(string category, string word)
{
    string key = "LossRewarded_" + category + "_" + word;

    if (PlayerPrefs.GetInt(key, 0) == 1)
    {
        return;
    }

    PlayerPrefs.SetInt(key, 1);
    PlayerPrefs.Save();

    AddCoins(5);
    
}

}
