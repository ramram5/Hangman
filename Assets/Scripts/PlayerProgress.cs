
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
        coinsText.text = coins.ToString();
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

public bool AddLossRewardOnce(string category, string word)
{
    if (GetCompletedWordCount(category) >= 10)
    {
        return false;
    }

    string key = "LossRewarded_" + category + "_" + word;

    if (PlayerPrefs.GetInt(key, 0) == 1)
    {
        return false;
    }

    PlayerPrefs.SetInt(key, 1);
    PlayerPrefs.Save();

    AddCoins(5);

    return true;
}

public bool IsCategoryUnlocked(string category)
{
    // These categories are free from the start
    if (category == "Animals" || category == "Colors")
    {
        return true;
    }

    // Check if the category was already unlocked
    string key = "Unlocked_" + category;

    if (PlayerPrefs.GetInt(key, 0) == 1)
    {
        return true;
    }

    // Automatically unlock categories after completing requirements
    if (category == "Technology" &&
        GetCompletedWordCount("Animals") >= 10)
    {
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        return true;
    }

    if (category == "Food" &&
        GetCompletedWordCount("Colors") >= 10)
    {
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        return true;
    }

    if (category == "Nature" &&
        GetCompletedWordCount("Technology") >= 10)
    {
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        return true;
    }

    return false;
}

public bool TryUnlockCategoryWithCoins(string category)
{
    if (IsCategoryUnlocked(category))
    {
        return true;
    }

    int price = 0;

    if (category == "Technology" || category == "Food")
    {
        price = 100;
    }
    else if (category == "Nature")
    {
        price = 150;
    }
    else
    {
        return false;
    }

    if (!SpendCoins(price))
    {
        return false;
    }

    PlayerPrefs.SetInt("Unlocked_" + category, 1);
    PlayerPrefs.Save();

    return true;
}


public void ResetProgress()
{
    string[] categories =
    {
        "Animals", "Colors", "Technology", "Food", "Nature"
    };

    string[][] words =
    {
        new string[]
        {
            "TIGER", "LION", "ZEBRA", "MONKEY", "RABBIT",
            "ELEPHANT", "GIRAFFE", "PENGUIN", "DOLPHIN", "KANGAROO"
        },
        new string[]
        {
            "RED", "BLUE", "GREEN", "PURPLE", "ORANGE",
            "YELLOW", "PINK", "BLACK", "WHITE", "BROWN"
        },
        new string[]
        {
            "COMPUTER", "KEYBOARD", "MOUSE", "LAPTOP", "ANDROID",
            "PRINTER", "MONITOR", "INTERNET", "SOFTWARE", "ROBOT"
        },
        new string[]
        {
            "PIZZA", "BURGER", "SPAGHETTI", "CHICKEN", "BANANA",
            "MANGO", "APPLE", "SANDWICH", "PANCAKE", "CHOCOLATE"
        },
        new string[]
        {
            "FOREST", "MOUNTAIN", "OCEAN", "RIVER", "FLOWER",
            "SUNSHINE", "VOLCANO", "DESERT", "WATERFALL", "RAINBOW"
        }
    };

    PlayerPrefs.DeleteKey("Coins");

    for (int i = 0; i < categories.Length; i++)
    {
        string category = categories[i];

        PlayerPrefs.DeleteKey("CompletedCount_" + category);
        PlayerPrefs.DeleteKey("CategoryBonus_" + category);

        PlayerPrefs.DeleteKey("Unlocked_" + category);

        foreach (string word in words[i])
        {
            PlayerPrefs.DeleteKey("Completed_" + category + "_" + word);
            PlayerPrefs.DeleteKey("LossRewarded_" + category + "_" + word);
        }
    }

    coins = 0;

    PlayerPrefs.Save();

    UpdateCoinsDisplay();
}


}
