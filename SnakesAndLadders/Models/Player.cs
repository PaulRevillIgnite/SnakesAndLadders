using SnakesAndLadders.ClassLibary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SnakesAndLadders.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Space Location { get; set; }
        public int PlayOrder { get; set; }
        public bool CurrentPlayer { get; set; } = false;

        public Player(List<Player> players, int id)
        {
            Console.Write("Enter your Name: ");
            Name = Console.ReadLine();

            if (players.Count > 1)
            {
                foreach (var player in players)
                {
                    if (Name == player.Name)
                    {
                        while (Name == player.Name)
                        {
                            Console.Write("Enter a unique name: ");
                            Name = Console.ReadLine();
                        }
                    }
                }
            }      

            Id = id;

            Location = new Space();
            Location.Id = 0;
            Console.WriteLine($"Welcome {Name}\n");
        }

        public int Roll()
        {
            Random rnd = new Random();

            int roll = rnd.Next(1, 7); // creates a number between 1 and 6

            Console.WriteLine($"{Name} rolled a {roll.ToString()}");

            return roll;
        }

        public int Move(int roll, Game game)
        {
            string startingLocation = Location.Id.ToString();

            if (Location.Id + roll > 100)
            {
                Console.WriteLine("Cannot move past the last space.");
                Location = Location;
            }
            else
            {
                Space space = CheckLocation(game, roll);

                if (space.Ladder)
                {
                    foreach (var ladder in game.Board.Ladders)
                    {
                        if (space.Id == ladder.Start.Id)
                        {
                            Console.WriteLine($"{Name} landed on a ladder!");
                            Location.Id = ladder.End.Id;
                        }
                    }
                }
                else if (space.Snake)
                {
                    foreach (var snake in game.Board.Snakes)
                    {
                        if (space.Id == snake.Start.Id)
                        {
                            Console.WriteLine($"{Name} landed on a snake!");
                            Location.Id = snake.End.Id;
                        }
                    }
                }
                else
                {
                    Location.Id = Location.Id + roll;
                }

                //space.Player.Id = Id;
            }
            
            Console.WriteLine($"{Name} moved from {startingLocation} to {Location.Id}");

            return Location.Id;
        }

        public Space CheckLocation(Game game, int roll)
        {
            Space space = game.Board.GetSpaceById(Location.Id + roll);
            string snakeOrLadder = CheckForSnakeOrLadder(space);

            return space;
        }

        public string CheckForSnakeOrLadder(Space space)
        {
            if (space.Snake)
            {
                return "Snake";
            }
            else if (space.Ladder)
            {
                return "Ladder";
            }
            else
            {
                return "";
            }
        }
    }
}
