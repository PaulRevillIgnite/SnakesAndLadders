using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakesAndLadders.Models
{
    public class Space
    {
        public int Id { get; set; }
        public int Row { get; set; }
        public bool Snake { get; set; } = false;
        public bool Ladder { get; set; } = false;
        public Player Player { get; set; }
    }
}
