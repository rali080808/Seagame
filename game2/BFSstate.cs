using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game2
{
    public class BFSstate
    {
        int distance;
        int x;
        int y;
        public int Distance { get { return distance; } }
        public int X { get { return x; } }
        public int Y { get { return y; } }
        public BFSstate(int distance, int x, int y)
        {
            this.distance = distance;
            this.x = x;
            this.y = y;
        }
    }
}
