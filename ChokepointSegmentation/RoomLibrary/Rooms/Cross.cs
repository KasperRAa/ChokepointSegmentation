using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary.Rooms
{
    internal class Cross : Drawing
    {
        public Cross() : base()
        {
            SetWall(Direction.North, 0, true);
            SetWall(Direction.East, 0, true);
            SetWall(Direction.South, 0, true);
            SetWall(Direction.West, 0, true);

            GetDoorCount();
        }
    }
}
