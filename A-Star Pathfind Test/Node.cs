using System;
using System.Collections.Generic;
using System.Text;

namespace A_Star_Pathfind_Test
{
    internal class Node
    {
        int fCost { get; set; }
        int gCost { get; set; }
        int hCost { get; set; }
        bool isObstacle { get; set; }

        public Node(bool isObstacle)
        {
            this.isObstacle = isObstacle;
        }


    }
}
