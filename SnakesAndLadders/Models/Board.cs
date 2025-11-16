using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakesAndLadders.Models
{
    public class Board
    {
        public List<Space> Spaces { get; set; }
        public List<SnakeOrLadder> Ladders { get; set; }
        public List<SnakeOrLadder> Snakes { get; set; }

        public Board()
        {
            Spaces = new List<Space>();
            AddSpaces();

            Ladders = new List<SnakeOrLadder>();
            Snakes = new List<SnakeOrLadder>();
            AddSnakesAndLadders();
        }

        public void AddSpaces()
        {
            for (int i = 1; i < 101; i++)
            {
                Space space = new Space();
                space.Id = i;

                if (i <= 10)
                {
                    space.Row = 1;
                }
                else if (i <= 20)
                {
                    space.Row = 2;
                }
                else if (i <= 30)
                {
                    space.Row = 3;
                }
                else if (i <= 40)
                {
                    space.Row = 4;
                }
                else if (i <= 50)
                {
                    space.Row = 5;
                }
                else if (i <= 60)
                {
                    space.Row = 6;
                }
                else if (i <= 70)
                {
                    space.Row = 7;
                }
                else if (i <= 80)
                {
                    space.Row = 8;
                }
                else if (i <= 90)
                {
                    space.Row = 9;
                }
                else if (i <= 100)
                {
                    space.Row = 10;
                }

                Spaces.Add(space);
            }
        }

        public void AddSnakesAndLadders()
        {
            foreach (Space space in Spaces)
            {
                Random rnd = new Random();
                int x = rnd.Next(1, 11); // Creates a number between 1 and 10

                if (x == 1 && space.Id < 91)
                {                   
                    SnakeOrLadder ladder = new SnakeOrLadder(space, this, rnd, "ladder");
                    Ladders.Add(ladder);
                }
                else if (x == 2 && space.Id > 10)
                {
                    SnakeOrLadder snake = new SnakeOrLadder(space, this, rnd, "snake");
                    Snakes.Add(snake);
                }
            }
        }

        public Space GetSpaceById(int id)
        {
            Space space;
            space = Spaces.FirstOrDefault(x => x.Id == id);

            return space;
        }

        public void DisplayBoard(List<Player> players)
        {
            int row = 1;

            foreach (var space in Spaces)
            {
                if (space.Row > row)
                {
                    Console.WriteLine();
                    row++;
                }

                if (space.Ladder)
                {
                    Console.Write("L");
                }
                else if (space.Snake)
                {
                    Console.Write("S");
                }
                /*else if (space.Player.Location.Id == space.Id)
                {
                    Console.WriteLine(space.Player.Id.ToString());
                }*/
                else
                {
                    Console.Write("-");
                }
            }

            Console.WriteLine("\n");
        }
    }
}