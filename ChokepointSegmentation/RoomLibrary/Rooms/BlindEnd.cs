using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary.Rooms
{
    internal class BlindEnd : Drawing
    {
        public BlindEnd() : base()
        {
            SetWall(Direction.South, 0, true);

            GetDoorCount();
        }
    }
}
