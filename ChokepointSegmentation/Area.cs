using ChokepointSegmentation.RoomLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation
{
    internal class Area
    {
        private HashSet<Room> _rooms = new();
        private HashSet<Point> _point = new();

        public SixLabors.ImageSharp.Drawing.Processing.SolidBrush Brush { get; set; }

        public Area(IEnumerable<Room> rooms)
        {
            _rooms = rooms.ToHashSet();
            _point = rooms.ToList().ConvertAll(r => r.RoomSpace.Location).ToHashSet();

            Brush = SixLabors.ImageSharp.Drawing.Processing.Brushes.Solid(SixLabors.ImageSharp.Color.Gray);
        }

        public bool Contains(Room room) => _rooms.Contains(room);
        public bool Contains(Point point) => _point.Contains(point);
        public IEnumerable<Point> GetAreaPoints() => _rooms.ToList().ConvertAll(r => r.RoomSpace.Location);
        public IEnumerable<Room> GetRooms() => _rooms;
    }
}
