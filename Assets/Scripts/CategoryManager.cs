
using System.Collections.Generic;
using UnityEngine;

public class CategoryManager : MonoBehaviour
{
    private Dictionary<string, List<string>> wordPools =
        new Dictionary<string, List<string>>();

    private Dictionary<string, string[]> categories =
        new Dictionary<string, string[]>
    {
        {
            "Colors", new string[]
            {
                "RED", "BLUE", "GREEN", "PURPLE", "ORANGE",
                "YELLOW", "PINK", "BLACK", "WHITE", "BROWN"
            }
        },
        {
            "Animals", new string[]
            {
                "TIGER", "LION", "ZEBRA", "MONKEY", "RABBIT",
                "ELEPHANT", "GIRAFFE", "PENGUIN", "DOLPHIN", "KANGAROO"
            }
        },
        {
            "Technology", new string[]
            {
                "COMPUTER", "KEYBOARD", "MOUSE", "LAPTOP", "ANDROID",
                "PRINTER", "MONITOR", "INTERNET", "SOFTWARE", "ROBOT"
            }
        },
        {
            "Food", new string[]
            {
                "PIZZA", "BURGER", "SPAGHETTI", "CHICKEN", "BANANA",
                "MANGO", "APPLE", "SANDWICH", "PANCAKE", "CHOCOLATE"
            }
        },
        {
            "Nature", new string[]
            {
                "FOREST", "MOUNTAIN", "OCEAN", "RIVER", "FLOWER",
                "SUNSHINE", "VOLCANO", "DESERT", "WATERFALL", "RAINBOW"
            }
        }
    };

    
private Dictionary<string, string> clues =
    new Dictionary<string, string>
{
    // COLORS
    { "RED", "The color that is associated with anger." },
    { "BLUE", "The color of the sky on a clear day." },
    { "GREEN", "The color that is associated with nature." },
    { "PURPLE", "A color made by mixing red and blue." },
    { "ORANGE", "The color of carrots and some citrus fruits." },
    { "YELLOW", "The color that is associated with happiness." },
    { "PINK", "A color made by mixing red and white." },
    { "BLACK", "The darkest color." },
    { "WHITE", "The color of fresh snow." },
    { "BROWN", "The color of chocolate and tree trunks." },

    // ANIMALS
    { "TIGER", "A large wild cat with black stripes." },
    { "LION", "Known as the king of the jungle." },
    { "ZEBRA", "An animal with black and white stripes." },
    { "MONKEY", "A primate that can climb trees." },
    { "RABBIT", "A small animal with long ears." },
    { "ELEPHANT", "The largest land animal." },
    { "GIRAFFE", "An animal with an extremely long neck." },
    { "PENGUIN", "A flightless bird often found in cold places." },
    { "DOLPHIN", "An intelligent marine mammal." },
    { "KANGAROO", "An Australian animal that hops and has a pouch." },

    // TECHNOLOGY
    { "COMPUTER", "An electronic machine used to process information." },
    { "KEYBOARD", "A device used for typing letters and numbers." },
    { "MOUSE", "A computer device used to move the cursor." },
    { "LAPTOP", "A portable personal computer." },
    { "ANDROID", "A popular mobile operating system." },
    { "PRINTER", "A machine that produces paper copies." },
    { "MONITOR", "A screen used to display computer output." },
    { "INTERNET", "A worldwide network connecting computers." },
    { "SOFTWARE", "Programs and applications that run on computers." },
    { "ROBOT", "A machine that can perform automated tasks." },

    // FOOD
    { "PIZZA", "An Italian dish with a flat base and toppings." },
    { "BURGER", "A sandwich usually made with a meat patty." },
    { "SPAGHETTI", "A popular pasta dish with long thin noodles." },
    { "CHICKEN", "A common poultry meat." },
    { "BANANA", "A long yellow fruit." },
    { "MANGO", "A sweet tropical fruit with yellow flesh." },
    { "APPLE", "A crunchy fruit that can be red or green." },
    { "SANDWICH", "Food made with fillings between slices of bread." },
    { "PANCAKE", "A flat breakfast food cooked on a pan." },
    { "CHOCOLATE", "A sweet treat made from cocoa." },

    // NATURE
    { "FOREST", "A large area covered with trees." },
    { "MOUNTAIN", "A very high natural landform." },
    { "OCEAN", "A huge body of salt water." },
    { "RIVER", "A natural flowing body of water." },
    { "FLOWER", "The colorful part of many plants." },
    { "SUNSHINE", "Light and warmth coming from the sun." },
    { "VOLCANO", "A mountain that can release lava." },
    { "DESERT", "A very dry area that receives little rainfall." },
    { "WATERFALL", "Water that flows over a steep edge." },
    { "RAINBOW", "A colorful arc that can appear after rain." }
};

    void Awake()
    {
        foreach (var category in categories)
        {
            wordPools[category.Key] =
                new List<string>(category.Value);
        }
    }

    public string GetRandomWord(string category)
    {
        if (!wordPools.ContainsKey(category))
        {
            Debug.LogError("Category not found: " + category);
            return "";
        }

        List<string> pool = wordPools[category];

        // Refill when all words have been used
        if (pool.Count == 0)
        {
            pool.AddRange(categories[category]);
        }

        // Pick a random word
        int randomIndex = Random.Range(0, pool.Count);

        string selectedWord = pool[randomIndex];

        // Remove the selected word to prevent repetition
        pool.RemoveAt(randomIndex);

        return selectedWord;
    }

    public string GetClue(string word)
{
    if (clues.ContainsKey(word))
    {
        return clues[word];
    }

    return "No clue available.";
}
}
