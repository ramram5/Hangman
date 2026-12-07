
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Transform row1;
    public Transform row2;
    public Transform row3;
    public Transform row4;
    public Transform row5;
    public CategoryManager categoryManager;
    public PlayerProgress playerProgress;
    public SettingsManager settingsManager;
    public GameObject letterButtonPrefab;

    public TMP_Text wordText;
    public TMP_Text messageText;
    public TMP_Text attemptsText;
    public TMP_Text clueText;
    public Button hintButton;
    public GameObject victoryPopup;
    public GameObject defeatPopup;
    public TMP_Text victoryRewardText;
    public TMP_Text defeatAnswerText;
    public TMP_Text defeatRewardText;
    public TMP_Text categoryProgressText;
    public HangmanDrawing hangmanDrawing;
    public GameObject restartButton;
    public GameObject nextWordButton;
    public GameObject tryAgainButton;

    private int wrongGuesses = 0;
    private string secretWord = "UNITY";
    private int remainingAttempts = 6;
    private bool gameEnded = false;
    private char[] displayedWord;
    public string selectedCategory = "Animals";

    void Start()
{
    StartGameForCategory(selectedCategory);
}

public void StartGameForCategory(string category)
{
    selectedCategory = category;

    secretWord = categoryManager.GetRandomWord(selectedCategory);

    if (string.IsNullOrEmpty(secretWord))
    {
        messageText.text = "You've completed all words!";
        return;
    }

    remainingAttempts = 6;
    wrongGuesses = 0;
    gameEnded = false;

    hangmanDrawing.UpdateDrawing(0);

    clueText.text = categoryManager.GetClue(secretWord);
    displayedWord = new char[secretWord.Length];

    for (int i = 0; i < displayedWord.Length; i++)
    {
        displayedWord[i] = '_';
    }

    UpdateWordDisplay();
    GenerateLetterButtons();

    victoryPopup.SetActive(false);
    defeatPopup.SetActive(false);
    restartButton.SetActive(false);
    nextWordButton.SetActive(false);
    tryAgainButton.SetActive(false);

    messageText.text = "Guess the word!";
    UpdateAttemptsDisplay();
    UpdateCategoryProgressDisplay();
}

    void ResetRound()
{
    remainingAttempts = 6;
    wrongGuesses = 0;
    gameEnded = false;

    displayedWord = new char[secretWord.Length];

    for (int i = 0; i < displayedWord.Length; i++)
    {
        displayedWord[i] = '_';
    }

    UpdateWordDisplay();
    UpdateAttemptsDisplay();

    GenerateLetterButtons();

    hangmanDrawing.UpdateDrawing(0);

    messageText.text = "Guess the word!";

    victoryPopup.SetActive(false);
    defeatPopup.SetActive(false);
    nextWordButton.SetActive(false);
    tryAgainButton.SetActive(false);
    restartButton.SetActive(false);
}

void UpdateCategoryProgressDisplay()
{
    int completed = playerProgress.GetCompletedWordCount(selectedCategory);

    categoryProgressText.text = selectedCategory + ": " + completed + "/10";
}

public void NextWord()
{
    secretWord = categoryManager.GetRandomWord(selectedCategory);

    if (string.IsNullOrEmpty(secretWord))
    {
        messageText.text = "You've completed all words!";
        nextWordButton.SetActive(false);
        return;
    }

    clueText.text = categoryManager.GetClue(secretWord);

    ResetRound();
}

public void TryAgain()
{
    ResetRound();
}
    
    void GenerateLetterButtons()
{
    string[] keyboardRows =
{
    "ABCDEF",
    "GHIJKL",
    "MNOPQR",
    "STUVWX",
    "YZ"
};

Transform[] rows = { row1, row2, row3, row4, row5 };

    foreach (Transform row in rows)
{
    foreach (Transform child in row)
    {
        Destroy(child.gameObject);
    }
}

    for (int i = 0; i < rows.Length; i++)
    {
        foreach (char letter in keyboardRows[i])
        {
            GameObject newButton = Instantiate(letterButtonPrefab, rows[i]);

            TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
            buttonText.text = letter.ToString();

            char selectedLetter = letter;
            Button button = newButton.GetComponent<Button>();

            button.onClick.AddListener(() =>
{
    GuessLetter(selectedLetter);

    button.interactable = false;
    button.transition = Selectable.Transition.None;

    button.image.color = secretWord.Contains(selectedLetter)
        ? new Color(0.2f, 0.65f, 0.35f)
        : new Color(0.75f, 0.25f, 0.25f);
});
        }
    }
}

    void GuessLetter(char letter)
    {
        if (gameEnded)
        {
            return;
        }

        bool correct = false;

        for (int i = 0; i < secretWord.Length; i++)
        {
            if (secretWord[i] == letter)
            {
                displayedWord[i] = letter;
                correct = true;
            }
        }

        UpdateWordDisplay();

        if (correct)
        {
            settingsManager.PlaySound(settingsManager.correctAnswerClip);
            if (System.Array.IndexOf(displayedWord, '_') == -1)
    
            {
                messageText.text = "You Win!";
                gameEnded = true;

                int coinsEarned = 0;

            if (playerProgress.CompleteWord(selectedCategory, secretWord))
                {
                    playerProgress.AddCoins(20);
                    coinsEarned += 20;

                    UpdateCategoryProgressDisplay();

            if (playerProgress.ClaimCategoryBonus(selectedCategory))
                    {
                    coinsEarned += 50;
                    }
                }

                victoryRewardText.text = "You earned " + coinsEarned + " coins!";

                settingsManager.PlaySound(settingsManager.victoryClip);
                victoryPopup.SetActive(true);

                nextWordButton.SetActive(false);
                tryAgainButton.SetActive(false);
            }
            else
            {
                messageText.text = "Good guess!";
            }
        }
        else
        {
            settingsManager.PlaySound(settingsManager.wrongAnswerClip);
            remainingAttempts--;
            wrongGuesses++;

            UpdateAttemptsDisplay();
            hangmanDrawing.UpdateDrawing(wrongGuesses);

            if (remainingAttempts <= 0)
        {
            messageText.text = "Game Over! The word was " + secretWord;

            gameEnded = true;
            playerProgress.AddLossRewardOnce(selectedCategory, secretWord);

            defeatAnswerText.text = "The word was: " + secretWord;
            defeatRewardText.text = "You earned 5 coins!";

            settingsManager.PlaySound(settingsManager.defeatClip);
            defeatPopup.SetActive(true);

            tryAgainButton.SetActive(false);
            nextWordButton.SetActive(false);
        }
            else
            {
                messageText.text =
                    "Wrong guess!";
            }
        }
    }

    void UpdateWordDisplay()
    {
        wordText.text = string.Join(" ", displayedWord);
    }
    void UpdateAttemptsDisplay()
{
    attemptsText.text = "Attempts: " + remainingAttempts;
}

    public void RestartGame()
    {
    UnityEngine.SceneManagement.SceneManager
        .LoadScene(
            UnityEngine.SceneManagement.SceneManager
                .GetActiveScene().buildIndex
        );
    }
        public void UseHint()
    {
        if (gameEnded)
        {
            return;
        }

        if (displayedWord == null ||
            System.Array.IndexOf(displayedWord, '_') == -1)
        {
            return;
        }

        if (!playerProgress.SpendCoins(20))
        {
            messageText.text = "Not enough coins!";
            return;
        }

        System.Collections.Generic.List<int> hiddenLetters =
            new System.Collections.Generic.List<int>();

        for (int i = 0; i < displayedWord.Length; i++)
        {
            if (displayedWord[i] == '_')
            {
                hiddenLetters.Add(i);
            }
        }

        int randomIndex = Random.Range(0, hiddenLetters.Count);
        int letterPosition = hiddenLetters[randomIndex];

        char revealedLetter = secretWord[letterPosition];

        GuessLetter(revealedLetter);
    }
}
