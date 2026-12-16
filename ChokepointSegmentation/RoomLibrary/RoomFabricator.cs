using RoomLibrary;
using RoomLibrary.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary
{
    internal class RoomFabricator : IPlacementFactory<Drawing, Room>
    {
        public Room CreatePlacement(Drawing blueprint, Point location, Direction rotation)
        {
            return new Room(blueprint, location, rotation);
        }
    }
}
