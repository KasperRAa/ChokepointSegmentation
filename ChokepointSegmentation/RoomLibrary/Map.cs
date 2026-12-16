using ChokepointSegmentation.RoomLibrary.Regulations;
using ChokepointSegmentation.RoomLibrary.Rooms;
using RoomLibrary;
using RoomLibrary.Enums;
using RoomLibrary.Segmenters;
using SixLabors.ImageSharp.ColorProfiles;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation.RoomLibrary
{
    internal class Map : Floor<Drawing, Room, Map>
    {
        private HashSet<Point> _chokepoints = new();
        private List<Area> _areas = new();
        private bool _useSquareColors;

        public bool NoMoreChokepoints { get; private set; }
        public int MinArea { get; }
        public Map(int width, int height, bool isWeighted, int minArea, bool useSquareColors) : base(width, height, new NoneSegmenter(), new RoomFabricator(), null)
        {
            AddStandardBlueprint(new BlindEnd(), new RoomRegulation(isWeighted));
            AddDefaultBlueprint(new BlindEnd());

            AddStandardBlueprint(new Corner(), new RoomRegulation(isWeighted));
            AddDefaultBlueprint(new Corner());

            AddStandardBlueprint(new Cross(), new RoomRegulation(isWeighted));
            AddDefaultBlueprint(new Cross());

            AddStandardBlueprint(new Hallway(), new RoomRegulation(isWeighted));
            AddDefaultBlueprint(new Hallway());

            AddStandardBlueprint(new TCross(), new RoomRegulation(isWeighted));
            AddDefaultBlueprint(new TCross());

            MinArea = minArea;

            ConstructHouse();

            _areas.Add(new Area(GetAllPlacedRooms()));
            _useSquareColors = useSquareColors;
            ColorAreas();
        }

        public void ColorAreas()
        {
            if (_useSquareColors) ColorAreas_Squared();
            else ColorAreas_Cubed();
        }
        public void ColorAreas_Cubed()
        {
            int count = _areas.Count;
            int power = (int)MathF.Ceiling(MathF.Cbrt(count));

            float stepSize = 1f / (power + 1);

            var start = new Vector4(stepSize, stepSize, stepSize, 0);

            for (int i = 0; i < count; i++)
            {
                int x = i / (power * power);
                int y = i / power % power;
                int z = i % power;

                _areas[i].Brush =
                    SixLabors.ImageSharp.Drawing.Processing.
                    Brushes.Solid(
                        SixLabors.ImageSharp.
                        Color.FromScaledVector(start + new Vector4(x * stepSize, y * stepSize, z * stepSize, 0)));
            }
        }
        public void ColorAreas_Squared()
        {
            int count = _areas.Count;
            if (count == 1)
            {
                _areas[0].Brush = GetBrushes.GetYCbCrBrush(0.5f, 0.5f, 0.5f);
                return;
            }

            int power = (int)MathF.Ceiling(MathF.Sqrt(count));

            float stepSize = 1f / power;

            for (int i = 0; i < count; i++)
            {
                int x = i / power;
                int y = i % power;

                _areas[i].Brush = GetBrushes.GetYCbCrBrush(0.5f, stepSize * x, stepSize * y);
            }
        }

        public bool IsChokepoint(Point point) => _chokepoints.Contains(point);
        public IEnumerable<Point> GetChokepoints() => _chokepoints;

        public IEnumerable<Area> GetAreas() => _areas;

        public void MarkHeatmap()
        {
            foreach (var room in GetAllPlacedRooms()) room.Heat = 0;

            foreach (var area in _areas)
            {
                MarkHeatmapForArea(area);
            }
        }
        private void MarkHeatmapForArea(Area area)
        {
            HashSet<Point> analysedPoints = new();
            var allPoints = area.GetAreaPoints().ToHashSet();
            foreach (var start in allPoints)
            {
                analysedPoints.Add(start);
                foreach (var end in allPoints.Except(analysedPoints))
                {
                    MarkPath(start, end);
                }
            }
        }
        private void MarkPath(Point start, Point end)
        {
            var path = FindPath(start, end, null);

            if (path is null) throw new Exception("Cannot mark this path, as it could not be found");

            foreach (var point in path) GetRoomAt(point).Heat++;
        }

        private List<Point>? FindPath(Point start, Point end, Point? blockage)
        {
            Dictionary<Point, Point> stepbackPath = new();

            Queue<Point> frontier = new();
            frontier.Enqueue(start);

            while (frontier.Count != 0)
            {
                Point point = frontier.Dequeue();
                if (point == end) break;

                if (CanCross(point, Direction.North))
                {
                    var p = new Point(point.X, point.Y - 1);
                    if (!stepbackPath.ContainsKey(p) && p != start)
                    {
                        if (!blockage.HasValue || blockage.Value != p)
                        {
                            stepbackPath.Add(p, point);
                            frontier.Enqueue(p);
                        }
                    }
                }
                if (CanCross(point, Direction.East))
                {
                    var p = new Point(point.X + 1, point.Y);
                    if (!stepbackPath.ContainsKey(p) && p != start)
                    {
                        if (!blockage.HasValue || blockage.Value != p)
                        {
                            stepbackPath.Add(p, point);
                            frontier.Enqueue(p);
                        }
                    }
                }
                if (CanCross(point, Direction.South))
                {
                    var p = new Point(point.X, point.Y + 1);
                    if (!stepbackPath.ContainsKey(p) && p != start)
                    {
                        if (!blockage.HasValue || blockage.Value != p)
                        {
                            stepbackPath.Add(p, point);
                            frontier.Enqueue(p);
                        }
                    }
                }
                if (CanCross(point, Direction.West))
                {
                    var p = new Point(point.X - 1, point.Y);
                    if (!stepbackPath.ContainsKey(p) && p != start)
                    {
                        if (!blockage.HasValue || blockage.Value != p)
                        {
                            stepbackPath.Add(p, point);
                            frontier.Enqueue(p);
                        }
                    }
                }

                if (frontier.Count == 0) return null;
            }

            List<Point> path = new() { end };
            while (stepbackPath.ContainsKey(path.Last())) path.Add(stepbackPath[path.Last()]);

            return path;
        }

        public void PutDownChokepoints()
        {
            List<Area> newAreas = new();

            bool sucess = false;

            foreach (var area in _areas)
            {
                bool chokepointPutDown = PutDownChokepointInArea(area, newAreas);
                sucess |= chokepointPutDown;
                if (!chokepointPutDown) newAreas.Add(area);
            }
            _areas = newAreas;

            if (!sucess) NoMoreChokepoints = true;
            else ColorAreas();
        }
        private bool PutDownChokepointInArea(Area area, List<Area> newAreas)
        {
            List<Room> rooms = area.GetRooms().ToList();
            rooms.Sort((r1, r2) => r2.Heat.CompareTo(r1.Heat));

            foreach (var room in rooms)
            {
                if (IsValidChokepoint(room, newAreas))
                {
                    room.IsChokepoint = true;
                    _chokepoints.Add(room.RoomSpace.Location);
                    return true;
                }
            }

            return false;
        }
        private bool IsValidChokepoint(Room room, List<Area> newAreas)
        {
            if (room.InvalidChokepoint) return false;

            List<HashSet<Point>> potentielAreas = new();

            if (RoomNearChokepoint(room)) return false;
            if (RoomCanBeBypassed(room)) return false;
            if (ChokepointTooTight(room, potentielAreas)) return false;

            foreach (var area in potentielAreas) newAreas.Add(new Area(area.ToList().ConvertAll(GetRoomAt)));
            return true;
        }
        private bool RoomNearChokepoint(Room room)
        {
            if (room.TooCloseToChokepoint) return true;

            Point point = room.RoomSpace.Location;

            if (CanCross(point, Direction.North)) if (_chokepoints.Contains(new Point(point.X, point.Y - 1)))
                {
                    room.TooCloseToChokepoint = true;
                    return true;
                }
            if (CanCross(point, Direction.East)) if (_chokepoints.Contains(new Point(point.X + 1, point.Y)))
                {
                    room.TooCloseToChokepoint = true;
                    return true;
                }
            if (CanCross(point, Direction.South)) if (_chokepoints.Contains(new Point(point.X, point.Y + 1)))
                {
                    room.TooCloseToChokepoint = true;
                    return true;
                }
            if (CanCross(point, Direction.West)) if (_chokepoints.Contains(new Point(point.X - 1, point.Y)))
                {
                    room.TooCloseToChokepoint = true;
                    return true;
                }

            return false;
        }
        private bool RoomCanBeBypassed(Room room)
        {
            if (room.CanBeBypassed) return true;

            List<Point> neighbors = new();

            Point point = room.RoomSpace.Location;

            if (CanCross(point, Direction.North)) neighbors.Add(new Point(point.X, point.Y - 1));
            if (CanCross(point, Direction.East)) neighbors.Add(new Point(point.X + 1, point.Y));
            if (CanCross(point, Direction.South)) neighbors.Add(new Point(point.X, point.Y + 1));
            if (CanCross(point, Direction.West)) neighbors.Add(new Point(point.X - 1, point.Y));

            neighbors = neighbors.Where(p => !_chokepoints.Contains(p)).ToList();

            int neighborCount = neighbors.Count;

            List<bool> bypasses = new();

            for (int i = 0; i < neighborCount; i++)
            {
                for (int j = i + 1; j < neighborCount; j++)
                {
                    var path = FindPath(neighbors[i], neighbors[j], point);
                    bypasses.Add(path is not null);
                }
            }

            if (bypasses.All(bypass => bypass))
            {
                room.CanBeBypassed = true;
                return true;
            }
            else return false;
        }
        private bool ChokepointTooTight(Room room, List<HashSet<Point>> potentielAreas)
        {
            if (room.TooSmallForChokepoint) return true;

            List<Point> neighbors = new();

            Point point = room.RoomSpace.Location;

            if (CanCross(point, Direction.North)) neighbors.Add(new Point(point.X, point.Y - 1));
            if (CanCross(point, Direction.East)) neighbors.Add(new Point(point.X + 1, point.Y));
            if (CanCross(point, Direction.South)) neighbors.Add(new Point(point.X, point.Y + 1));
            if (CanCross(point, Direction.West)) neighbors.Add(new Point(point.X - 1, point.Y));

            neighbors = neighbors.Where(n => !IsChokepoint(n)).ToList();

            if (neighbors.Count < 2) return true;

            //Filter the neighbors for only those in the area
            HashSet<Point> potentielArea;
            foreach (var neighbor in neighbors)
            {
                if (potentielAreas.Any(set => set.Contains(neighbor))) continue;

                if (MinArea > GetAreaSize(neighbor, point, out potentielArea))
                {
                    return true;
                }

                potentielAreas.Add(potentielArea);
            }

            return false;
        }
        private int GetAreaSize(Point start, Point chokepoint, out HashSet<Point> points)
        {
            HashSet<Point> area = new();
            Queue<Point> frontier = new();

            area.Add(start);
            frontier.Enqueue(start);

            while (frontier.Count != 0)
            {
                Point point = frontier.Dequeue();

                if (CanCross(point, Direction.North))
                {
                    var p = new Point(point.X, point.Y - 1);
                    AddPoint(p);
                }
                if (CanCross(point, Direction.East))
                {
                    var p = new Point(point.X + 1, point.Y);
                    AddPoint(p);
                }
                if (CanCross(point, Direction.South))
                {
                    var p = new Point(point.X, point.Y + 1);
                    AddPoint(p);
                }
                if (CanCross(point, Direction.West))
                {
                    var p = new Point(point.X - 1, point.Y);
                    AddPoint(p);
                }
            }

            points = area;

            return area.Count;

            void AddPoint(Point point)
            {
                if (!area.Contains(point) && point != chokepoint && !IsChokepoint(point))
                {
                    area.Add(point);
                    frontier.Enqueue(point);
                }
            }
        }
    }
}
