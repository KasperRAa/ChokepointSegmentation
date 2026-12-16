using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary.Rooms
{
    internal class Corner : Drawing
    {
        public Corner() : base()
        {
            SetWall(Direction.North, 0, true);
            SetWall(Direction.East, 0, true);

            GetDoorCount();
        }
    }
}
