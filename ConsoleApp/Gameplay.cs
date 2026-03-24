namespace ConsoleApp;
using blackjackC.Lib;

public class Gameplay
{
    public void GameplayLoop()
    {
        List<Participant> players = new List<Participant>();
        Participant dealer = new Participant("Dealer");
        int numberOfPlayers = 3;
        CardsGeneric.ShuffleDeck();
        for (int i = 0; i <= numberOfPlayers - 1; i++)
        {
            players.Add(new Participant($"Player {i + 1}"));
            var cardDrawnInfo = players[i].DrawCard();
            Console.WriteLine($"{players[i].Alias}'s first draw was {cardDrawnInfo.Item2}");
            Utils.Pause(1000);
        }
        
        var dealerDraw= dealer.DrawCard();
        Console.WriteLine($"Dealer pulled {dealerDraw.Item2}");
        Utils.Pause(1000);

        foreach (Participant i in players)
        {
            var playeroutput = i.DrawCard();
            Console.WriteLine($"{i.Alias}'s second draw was {playeroutput.Item2}.");
            Utils.Pause(1000);
            
            
        }

        foreach (Participant i in players)
        {
            while (true)
            {
                Console.Write($"{i.Alias}: You have {i.SumTotal}. Hit or stand?: ");
                int nextMove = Convert.ToInt32(Console.ReadLine());
                if (nextMove == 1)
                {
                    var hitOutput = i.DrawCard(); 
                    Console.WriteLine($"{players[0].Alias}'s third draw was {hitOutput.Item2}.");
                    if (i.CanKeepGoing(i.SumTotal) == 1)
                    {
                        Console.WriteLine($"{i.Alias} bust!");
                        break;
                    }
                }
            }
        }


        
    }
}