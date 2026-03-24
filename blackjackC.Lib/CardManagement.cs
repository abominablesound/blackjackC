namespace blackjackC.Lib;
public class CardsGeneric

{
    private enum Suit
    {
        Spades = 0,
        Hearts = 1,
        Clubs = 2,
        Diamonds = 3
    }
    private enum SpecialNames
    {
        Ace,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Jack,
        Queen,
        King
    }
    private string CardNamer(int pIndex)
    {
        int lSuite = (pIndex / 13);
        int lCardInSuite = (pIndex % 13);
        return ($"{(SpecialNames)lCardInSuite} of {(Suit)lSuite}");
    }
    private static readonly int NumberOfDecks = UserSettings.NumberOfDecks; // imports number of decks from user settings
    private static readonly int[] Deck = new int[52 * NumberOfDecks]; // creates a from 0 to number of cards across decks
    private static void CreateArray() // populates the deck, wraps numbers higher than 52 around
    {
        for (int i = 0; i < 52 * NumberOfDecks; i++)
        {
            Deck[i] = i % 52;
        }
    }
    public static void ShuffleDeck() // shuffles it
    {
        CreateArray();
        Random.Shared.Shuffle(Deck);
    }
    
    private static int _cardInDeckIndex = 0; // initializes index

    public (int, string) BeeShoe()
    {
        string outputName = CardNamer(Deck[_cardInDeckIndex]); // spits out card name
        int outputValue = (Deck[_cardInDeckIndex] % 13) + 1; // spits out value of card
        if (outputValue > 10)
        {
            outputValue = 10;
        }
        _cardInDeckIndex++; // increments card index
        return (outputValue, outputName);
    }
}
