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
    internal class Room : RoomPlacement<Drawing>
    {
        public int DoorCount { get => Blueprint.DoorCount; }

        public bool IsChokepoint { get; set; }

        public bool CanBeBypassed { get; set; }
        public bool TooSmallForChokepoint { get; set; }
        public bool TooCloseToChokepoint { get; set; }
        public bool InvalidChokepoint { get => CanBeBypassed || TooSmallForChokepoint || TooCloseToChokepoint; }

        public int Heat { get; set; }

        public Room(Drawing blueprint, Point location, Direction rotation) : base(blueprint, location, rotation)
        {
        }
    }
}
