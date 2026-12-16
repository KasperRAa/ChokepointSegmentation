using RoomLibrary.Regulations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary.Regulations
{
    internal class RoomRegulation : Regulation<Drawing, Room, Map>
    {
        public RoomRegulation(bool isWeighted) : base()
        {
            if (isWeighted) AddScale(new DoorScale());
        }
    }
}
