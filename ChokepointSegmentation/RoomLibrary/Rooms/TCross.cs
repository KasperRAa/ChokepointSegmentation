using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary.Rooms
{
    internal class TCross : Drawing
    {
        public TCross() : base()
        {
            SetWall(Direction.East, 0, true);
            SetWall(Direction.South, 0, true);
            SetWall(Direction.West, 0, true);

            GetDoorCount();
        }
    }
}
