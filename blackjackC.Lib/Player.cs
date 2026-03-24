using blackjackC.Lib;

namespace blackjackC.Lib;

public class Participant
{
    public int SumTotal = 0;
    private CardsGeneric _cardManager = new CardsGeneric();
    public string Alias;
    private List<int> _playerHandValueList = new List<int>();

    public Participant(string alias)
    {
        this.Alias = alias;
    }

    public (int, string) DrawCard()
    {
        // Console.WriteLine(CardsGeneric.BeeShoe());
        (int, string) playerCard = _cardManager.BeeShoe(); // pulls the card
        _playerHandValueList.Add(playerCard.Item1); // adds value of card to list
        SumTotal = _playerHandValueList.Sum(); // adds value together
        // visual //
        return (playerCard.Item1, playerCard.Item2);

    }

    public int CanKeepGoing(int input)
    // 0 = keep going
    // 1 = bust
    // 2 = 21
    {
        if (input > 21)
        {
            return 1;
        }
       else if (input == 21)
       {
           return 2;
       }
        return 0;
    }
 
}
