using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary.Regulations
{
    internal class DoorScale : Scale<Drawing, Room, Map>
    {
        public override int CheckWeight(Room placement, Map building)
        {
            return (5 - placement.DoorCount) * (5 - placement.DoorCount) - 1;
        }
    }
}
