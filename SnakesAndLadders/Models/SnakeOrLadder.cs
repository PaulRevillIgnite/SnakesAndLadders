using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SnakesAndLadders.Models
{
    public class SnakeOrLadder
    {
        public Space Start { get; set; }
        public Space End { get; set; }

        public SnakeOrLadder(Space space, Board gameBoard, Random rnd, string snakeOrLadder)
        {
            Start = space;

            bool validEndSpace = false;

            while (!validEndSpace)
            {
                if (snakeOrLadder == "ladder")
                {
                    Start.Ladder = true;
                    int y = rnd.Next(space.Id, 100); // Creates a number between the current space and the end of the board
                    End = gameBoard.GetSpaceById(y);
                }
                else
                {
                    Start.Snake = true;
                    int y = rnd.Next(1, space.Id); // Creates a number between the start of the board and the current space
                    End = gameBoard.GetSpaceById(y);
                }

                if (End.Ladder == false && Start.Row != End.Row && snakeOrLadder == "ladder")
                {
                    End.Ladder = true;
                    validEndSpace = true;
                }
                else if (End.Snake == false && Start.Row != End.Row && snakeOrLadder == "snake")
                {
                    End.Snake = true;
                    validEndSpace = true;
                }
            }
        }
    }
}
