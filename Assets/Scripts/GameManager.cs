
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
    public GameObject letterButtonPrefab;

    public TMP_Text wordText;
    public TMP_Text messageText;
    public TMP_Text attemptsText;
    public TMP_Text clueText;
    public HangmanDrawing hangmanDrawing;
    public GameObject restartButton;

    private int wrongGuesses = 0;
    private string secretWord = "UNITY";
    private int remainingAttempts = 6;
    private bool gameEnded = false;
    private char[] displayedWord;
    private string selectedCategory = "Animals";

    void Start()
    {
        secretWord = categoryManager.GetRandomWord(selectedCategory);
        clueText.text = categoryManager.GetClue(secretWord);
        displayedWord = new char[secretWord.Length];

        for (int i = 0; i < displayedWord.Length; i++)
        {
            displayedWord[i] = '_';
        }

        UpdateWordDisplay();
        GenerateLetterButtons();
        restartButton.SetActive(false);

        messageText.text = "Guess the word!";
        UpdateAttemptsDisplay();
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
            if (System.Array.IndexOf(displayedWord, '_') == -1)
            {
                messageText.text = "You Win!";
                gameEnded = true;
                playerProgress.AddCoins(20);
                restartButton.SetActive(true);
            }
            else
            {
                messageText.text = "Good guess!";
            }
        }
        else
        {
            remainingAttempts--;
            wrongGuesses++;

            UpdateAttemptsDisplay();
            hangmanDrawing.UpdateDrawing(wrongGuesses);

            if (remainingAttempts <= 0)
            {
                messageText.text =
                    "Game Over! The word was " + secretWord;

                gameEnded = true;
                playerProgress.AddCoins(5);
                restartButton.SetActive(true);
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
}
