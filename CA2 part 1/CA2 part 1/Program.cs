using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

namespace CA2_part_1
{
    //Author: Calvin Regan
    //Date (as of last github commit): 02/12/2024
    //Function: This is a game of blackjack, coded in C#
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Player player;  //This declares the Player class with the object 'player'
            Dealer dealer; //This declares the Dealer class with the object 'dealer'
            string sentinel = "y";      //This variable is used to stop the loop using player input
            decimal betAmount;
            while (sentinel == "y")
            {
                Console.Write("How much would you like to bet : €");
                betAmount = decimal.Parse(Console.ReadLine());      //This variable is used to store player bets
                player = new Player();
                dealer = new Dealer();
                int playerScore = int.Parse(player.ToString());
                int dealerScore = int.Parse(dealer.ToString());



                // This variable calls the WinOrLose method which checks player and dealer scores
                // to return a simgular character, which is then used in a switch statement to
                // return a message to the user showing if they won, lost or drew.
                char winLossDraw = WinOrLose(playerScore, dealerScore);         
                switch (winLossDraw)
                {
                    case 'w':
                        Console.WriteLine("You win this hand.");
                        Console.WriteLine($"You won {betAmount * 2:c}!");
                        break;
                    case 'd':
                        Console.WriteLine("This round is a draw.");
                        Console.WriteLine($"Your bet of {betAmount} is returned to you.");
                        break;
                    case 'l':
                        Console.WriteLine("Dealer wins this hand.");
                        break;
                    case '?':
                        Console.WriteLine("Error");
                        break;
                        default:
                        break;
                }
                Console.Write("Do you want to play another hand? y/n :");
                sentinel = Console.ReadLine();      //This provides the sentinel value for the while loop that can repeat for a new game of blackjack
                sentinel = sentinel.ToLower();
                if (sentinel == "n")
                {
                    Console.WriteLine("Thank you for playing!");
                    Console.WriteLine("Exiting...");
                }
            }

        }
        static char WinOrLose(int playerScore, int dealerScore)     //This method compares the dealer and player scores to see who is on or closer to 21 without going bust
        {
            if (playerScore <= 21 && dealerScore <= 21)
            {
                if (playerScore > dealerScore)
                {
                    return 'w';
                }
                else if (dealerScore > playerScore)
                {
                    return 'l';
                }
                else
                {
                    return 'd';
                }
            }
            else if (playerScore > 21 && dealerScore > 21)
            {
                if (playerScore < dealerScore)
                {
                    return 'w';
                }
                else if (dealerScore < playerScore)
                {
                    return 'l';
                }
                else
                {
                    return 'd';
                }
            }

            else if (playerScore <= 21 && dealerScore > 21)
            {
                return 'w';
            }

            else if (dealerScore <= 21 && playerScore > 21)
            {
                return 'l';
            }
            else { return '?'; }
        }
    }
}
