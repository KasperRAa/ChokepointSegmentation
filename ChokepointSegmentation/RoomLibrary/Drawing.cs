using RoomLibrary;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary
{
    internal abstract class Drawing : RoomBlueprint
    {
        public int DoorCount { get; private set; }

        public Drawing() : base(1, 1)
        {
        }

        protected void GetDoorCount()
        {
            if (GetWall_North(Direction.North, 0) == WallType.Door) DoorCount++;
            if (GetWall_East(Direction.North, 0) == WallType.Door) DoorCount++;
            if (GetWall_South(Direction.North, 0) == WallType.Door) DoorCount++;
            if (GetWall_West(Direction.North, 0) == WallType.Door) DoorCount++;
        }
    }
}
