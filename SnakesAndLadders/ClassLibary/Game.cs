using SnakesAndLadders.Models;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SnakesAndLadders.ClassLibary
{
    public class Game
    {
        public Board Board { get; set; }
        public List<Player> Players { get; set; }
        public int Turn { get; set; } = 1;
        public bool GameFinished { get; set; } = false;

        public void StartGame()
        {
            Players = CreatePlayers();
            Board = new Board();
            Board.DisplayBoard(Players);            
            SetPlayOrder();
            PlayGame();
        }

        public List<Player> CreatePlayers()
        {
            Players = new List<Player>();
            bool validNumber = false;

            while (validNumber == false)
            {
                Console.Write("Enter the number of players: ");
                string numberOfPlayersString = Console.ReadLine();

                Console.WriteLine();

                if (Int32.TryParse(numberOfPlayersString, out int numberOfPlayers))
                {
                    validNumber = true;

                    for (int i = 0; i < numberOfPlayers; i++)
                    {
                        Player player = new Player(Players, i);
                        Players.Add(player);
                    }
                }
                else { Console.WriteLine("Enter a number"); }
            }

            return Players;
        }

        public void SetPlayOrder()
        {
            var rolls = new List<(int, int)> { };

            foreach (Player player in Players)
            {
                int roll = player.Roll();
                rolls.Add((roll, player.Id));
            }

            Console.WriteLine();

            rolls.Sort();

            int x = 1;

            foreach (var roll in rolls)
            {
                Players[roll.Item2].PlayOrder = x;

                if (x % 10 == 1 && x != 11)
                {
                    Console.WriteLine($"{Players[roll.Item2].Name} will roll {x}st");
                }
                else if (x % 10 == 2 && x != 12)
                {
                    Console.WriteLine($"{Players[roll.Item2].Name} will roll {x}nd");
                }
                else if (x % 10 == 3 && x != 13)
                {
                    Console.WriteLine($"{Players[roll.Item2].Name} will roll {x}rd");
                }
                else
                {
                    Console.WriteLine($"{Players[roll.Item2].Name} will roll {x}th");
                }

                x++;
            }

            Console.WriteLine();
        }

        public void PlayGame()
        {
            while (!GameFinished)
            {
                foreach (var player in Players)
                {
                    if (player.PlayOrder == Turn)
                    {
                        int roll = player.Roll();
                        player.Move(roll, this);

                        Console.WriteLine();

                        //Board.DisplayBoard(Players);

                        if (Turn == Players.Count)
                        {
                            Turn = 1;
                        }
                        else
                        {
                            Turn++;
                        }

                        if (player.Location.Id > 99)
                        {
                            GameFinished = true;
                            Console.WriteLine($"{player.Name} wins!");
                        }
                    }
                }
            }
        }
    }
}
