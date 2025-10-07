using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CA2_part_1
{
    //Author: Calvin Regan
    //Date (as of last github commit): 02/12/2024
    //Function: This is a game of blackjack, coded in C#
    internal class Dealer
    {
        
        


            static int aceCounter = 0;
            static int score = 0;
            List<string> cards = [  "ace of hearts", "2 of hearts", "3 of hearts", "4 of hearts", "5 of hearts", "6 of hearts", "7 of hearts", "8 of hearts", "9 of hearts", "10 of hearts", "jack of hearts", "queen of hearts", "king of hearts",
                                    "ace of diamonds", "2 of diamonds", "3 of diamonds", "4 of diamonds", "5 of diamonds", "6 of diamonds", "7 of diamonds", "8 of diamonds", "9 of diamonds", "10 of diamonds", "jack of diamonds", "queen of diamonds", "king of diamonds",
                                    "ace of spades", "2 of spades", "3 of spades", "4 of spades", "5 of spades", "6 of spades", "7 of spades", "8 of spades", "9 of spades", "10 of spades", "jack of spades", "queen of spades", "king of spades",
                                    "ace of clubs", "2 of clubs", "3 of clubs", "4 of clubs", "5 of clubs", "6 of clubs", "7 of clubs", "8 of clubs", "9 of clubs", "10 of clubs", "jack of clubs", "queen of clubs", "king of clubs" ]; 
            // This is a list of all cards in one regular deck of cards, minus the two jokers as they are not used in blackjack

            public Dealer()     //This is the default and only constructor for this class, as the dealer does not start with any unique traits.
             {
                score = 0;
                bool over21 = false;        
                string sentinelValue = "h";
                string card = CardGetter(ref cards);
                score += ScoreGetter(card);
                while (sentinelValue == "h")
                {
                    card = CardGetter(ref cards);           
                    score += ScoreGetter(card);
                    over21 = ScoreChecker(ref score);
                    if (over21 == true)
                    {
                        break;
                    }
                    if (score < 17)         //In this iteration of blackjack, the dealer must stand if his score is 17 or more, so this while loop contains if statements that will change the value of the sentinel value controlling the loop.
                {
                    sentinelValue = "h";
                }
                    else
                {
                    sentinelValue = "s";
                }
                    if (sentinelValue == "s")
                    {
                    Thread.Sleep(1000);
                    Console.WriteLine($"Dealer stands. Dealer score is {score}.");
                    }
                }
            }
        public string CardGetter(ref List<string> cards)        //This method returns a random card remaining in the deck, using the list 'cards', and then removes the returned card from the list so that it isn't chosen again.
        {
            Random rnd = new Random();
            int randomNo;
            randomNo = rnd.Next(cards.Count);
            string card = cards[randomNo - 1];
            Thread.Sleep(1000);     //Thread.Sleep is a handy method to space out and slow down the pace of your program to make it easier for a user to keep track of what is happening
            Console.WriteLine($"Dealer card picked is the {card}.");
            cards.Remove(card);
            return card;
        }

        public bool ScoreChecker(ref int score)      //This method uses the players score as a parameter to see if they have gone bust
        {
            if (score > 21)
            {
                if (aceCounter > 0)     // This if statement uses the static variable aceCounter to see if the player has an ace in their hand
                {
                    while (aceCounter > 0 && score > 21)        //If the player has an ace, and the player has also gone bust, the code will change the ace to its lower score of one to stop the player going bust.
                    {
                        score -= 10;
                        aceCounter--;
                    }
                    Thread.Sleep(1000);
                    Console.WriteLine($"Dealer score is {score}");
                    return false;
                }
                Thread.Sleep(1000);
                Console.WriteLine("Dealer went bust!");
                Thread.Sleep(1000);
                Console.WriteLine($"Dealer score is {score}");
                return true;
            }
            else if (score == 21)
            {
                Thread.Sleep(1000);
                Console.WriteLine("Dealer has BlackJack");
                Thread.Sleep(1000);
                Console.WriteLine($"Dealer score is {score}");
                return true;
            }
            else
            {
                Thread.Sleep(1000);
                Console.WriteLine($"Dealer score is {score}");
                return false;
            }
        }

        public int ScoreGetter(string card)         //This method uses 'card' as a parameter, giving it a score from 1 to 11 based on blackjack's rules.
        {
            int score = 0;
            switch (card[0])
            {
                case 'a':
                    score = 11;
                    aceCounter++;
                    return score;

                case '2':
                    score = 2;
                    return score;

                case '3':
                    score = 3;
                    return score;

                case '4':
                    score = 4;
                    return score;

                case '5':
                    score = 5;
                    return score;

                case '6':
                    score = 6;
                    return score;

                case '7':
                    score = 7;
                    return score;

                case '8':
                    score = 8;
                    return score;

                case '9':
                    score = 9;
                    return score;

                case '1':
                    score = 10;
                    return score;

                case 'j':
                    score = 10;
                    return score;

                case 'q':
                    score = 10;
                    return score;

                case 'k':
                    score = 10;
                    return score;

                default:
                    return score;
            }
        }
        public override string ToString()
        {
            return $"{score}";
        }
    }
}

