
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
}
