//I ask the reader to understand, that this code is only
//meant to produce a video in accordance with the demnads
//of the assignment.
//Please be aware that I know the code underneath could do with a refactor,
//but time was better spent elsewhere.
//\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\
using ChokepointSegmentation;
using ChokepointSegmentation.RoomLibrary;
using ImageToVideoLibrary;
using RoomLibrary;
using RoomLibrary.Enums;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.ColorProfiles;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Numerics;

SolidBrush wall = GetBrushes.GetYCbCrBrush(0, 0.5f, 0.5f);
SolidBrush chokepointTileInside = GetBrushes.BlackBrush;
SolidBrush chokepointTileOutside = GetBrushes.WhiteBrush;

int width;
int height;

int minSizeForChokepoints;

int wallThickness;
int roomSize;

int framerate;
string name;
string? path = null;

int imageStepSize;
int imageWidth;
int imageHeight;

while (true)
{

    width = UI.GetFromList("Decide the width of the map.", 3, 5, 7, 9, 11, 13, 15, 17, 19, 21);
    height = UI.GetFromList("Decide the height of the map.", 3, 5, 7, 9, 11, 13, 15, 17, 19, 21);

    minSizeForChokepoints = UI.GetFromList("Decide the minimum allowed size of an area created by a chokepoint.", 5, 10, 15, 20, 25, 30, 35, 40, 45, 50);

    List<int> wallThicknessOptions = new() { 1, 3, 5, 8, 10, 16 };
    wallThickness = UI.GetFromList("Decide the pixel-thickness of the walls.", wallThicknessOptions); ;

    List<int> roomSizeOptions = new() { 5, 8, 10, 16, 20, 25, 32, 48 };
    roomSize = UI.GetFromList("Decide the pixel-size of the rooms.", roomSizeOptions.Where(p => p >= wallThickness * 3).ToList());

    framerate = UI.GetFromList("Decide on the framerate.", 1, 2, 3, 4, 5);

    Console.WriteLine("Please decide on a name for the avi-file");
    name = Console.ReadLine() ?? "defaultName";
    Console.Clear();

    if (UI.Confirm("Do you want to provide a path (else the video will be in the same folder as the .exe)?"))
    {
        Console.WriteLine("Where do you want to place the file?");
        path = Console.ReadLine();
    }
    Console.Clear();

    imageStepSize = wallThickness + roomSize;
    imageWidth = wallThickness + imageStepSize * width;
    imageHeight = wallThickness + imageStepSize * height;

    if (!UI.Confirm(
            $"You have chosen to make a map with dimensions of {width}*{height}, which wil segment into pieces no smaller than {minSizeForChokepoints}." +
            $"\nThis will result in a video with dimensions {imageWidth}*{imageHeight}." +
            $"\nPlease note, bigger maps take more time, and bigger videos take more space." +
            $"\nThe video will likely be longer with bigger minimum areas." +
            $"\nThe video will be named \"{name}\", have a framerate of {framerate} frames per second and be located at {path ?? AppContext.BaseDirectory}\\{name}.avi." +
            $"\nDo you wish to change your values?"
        )) break;
    else Console.Clear();
}

Console.WriteLine($"Started Construction");
var map = new Map(width, height, true, minSizeForChokepoints, true);
Console.WriteLine($"Finished Construction");

List<Image<Rgb24>> images = new List<Image<Rgb24>>();
images.Add(GetImage(map, MapTypes.Standard));
while (!map.NoMoreChokepoints)
{
    Console.WriteLine($"Started Heatmapping");
    map.MarkHeatmap();
    Console.WriteLine($"Finished Heatmapping");
    images.Add(GetImage(map, MapTypes.Mixed));
    images.Add(GetImage(map, MapTypes.Heat));
    Console.WriteLine($"Started Putting Down Chokepoints");
    map.PutDownChokepoints();
    Console.WriteLine($"Finished Putting Down Chokepoints");
    images.Add(GetImage(map, MapTypes.Standard));

}

VideoSettings settings = new();
settings.FramesPerImage = 1;
settings.FramesPerSecond = framerate;
settings.OverwriteExistingFile = true;

ValidationResult validation = VideoMaker.ValidateArguments(images, settings, name, path);
if (validation.IsValid)
{
    Console.WriteLine($"No erros found. Making video.");
    string videoCreatedAt = VideoMaker.CreateVideo(images, settings, name, path);
    Console.WriteLine($"Video made at {videoCreatedAt}");
    Console.WriteLine($"Size: {new FileInfo(videoCreatedAt).Length / 1024}kb, {images.Count} frames");
}
else
{
    Console.WriteLine($"Errors ({validation.Errors.Count})");
    foreach (var error in validation.Errors) Console.WriteLine($"\t{error}");
}
Console.WriteLine("Press any key to close the console...");
Console.ReadKey(true);


Image<Rgb24> GetImage(Map map, MapTypes type)
{
    Console.WriteLine($"Started Painting {type}-Map");
    Image<Rgb24> image = new Image<Rgb24>(imageWidth, imageHeight);
    image.Mutate(img => img.Paint(canvas =>
    {
        DrawMap(canvas, type);
    }));
    Console.WriteLine($"Finished Painting");
    return image;
}

void DrawMap(DrawingCanvas canvas, MapTypes type)
{
    canvas.Fill(wall, canvas.Bounds);
    SolidBrush?[,] colors = new SolidBrush[map.FloorSpace.Width, map.FloorSpace.Height];

    if (type == MapTypes.Standard) DrawStandardMap(canvas, colors);
    else if (type == MapTypes.Mixed) DrawMixedMap(canvas, colors);
    else DrawHeatMap(canvas, colors);

    DrawChokepoints(canvas);
    DrawDoors(canvas, colors);
}

void DrawStandardMap(DrawingCanvas canvas, SolidBrush?[,] colors)
{
    foreach (var area in map.GetAreas())
    {
        foreach (var coordinate in area.GetAreaPoints())
        {
            colors[coordinate.X, coordinate.Y] = area.Brush;
            DrawRoom(canvas, coordinate, area.Brush);
        }
    }
}

void DrawMixedMap(DrawingCanvas canvas, SolidBrush?[,] colors)
{
    foreach (var area in map.GetAreas())
    {
        int min = area.GetRooms().Min(r => r.Heat);
        float max = area.GetRooms().Max(r => r.Heat);
        foreach (var coordinate in area.GetAreaPoints())
        {
            int value = map.GetRoomAt(coordinate.X, coordinate.Y).Heat;
            float factor = (value - min) / max;
            SolidBrush color = GetBrushes.GetLinearInterpretation(
                factor,
                Color.FromScaledVector(area.Brush.Color.ToScaledVector4() * 0.5f),
                Color.Red
            );
            colors[coordinate.X, coordinate.Y] = color;
            DrawRoom(canvas, coordinate, color);
        }
    }
}
void DrawHeatMap(DrawingCanvas canvas, SolidBrush?[,] colors)
{
    foreach (var area in map.GetAreas())
    {
        int min = area.GetRooms().Min(r => r.Heat);
        float max = area.GetRooms().Max(r => r.Heat);
        foreach (var coordinate in area.GetAreaPoints())
        {
            int value = map.GetRoomAt(coordinate.X, coordinate.Y).Heat;
            float factor = (value - min) / max;
            SolidBrush color = GetBrushes.GetLinearInterpretation(
                factor,
                GetBrushes.GetYCbCrBrush(0.25f, 0.5f, 0.5f).Color,
                Color.Red
            );
            colors[coordinate.X, coordinate.Y] = color;
            DrawRoom(canvas, coordinate, color);
        }
    }
}

void DrawRoom(DrawingCanvas canvas, System.Drawing.Point coordinate, SolidBrush color)
{
    int x = coordinate.X;
    int y = coordinate.Y;

    canvas.Fill(color, new Rectangle(wallThickness + imageStepSize * x, wallThickness + imageStepSize * y, roomSize, roomSize));
}
void DrawChokepoints(DrawingCanvas canvas)
{
    foreach (var coordinate in map.GetChokepoints())
    {
        DrawChokepoint(canvas, coordinate);
    }
}
void DrawChokepoint(DrawingCanvas canvas, System.Drawing.Point coordinate)
{
    int x = coordinate.X;
    int y = coordinate.Y;

    canvas.Fill(chokepointTileOutside, new Rectangle(
        wallThickness + imageStepSize * x,
        wallThickness + imageStepSize * y,
        roomSize,
        roomSize));

    canvas.Fill(chokepointTileInside, new Rectangle(
        wallThickness * 2 + imageStepSize * x,
        wallThickness * 2 + imageStepSize * y,
        roomSize - wallThickness * 2,
        roomSize - wallThickness * 2));
}
void DrawDoors(DrawingCanvas canvas, SolidBrush?[,] colors)
{
    var size = map.FloorSpace.Size;
    for (int x = 0; x < size.Width; x++)
    {
        for (int y = 0; y < size.Height; y++)
        {
            DrawDoor(canvas, x, y, colors);
        }
    }
}
void DrawDoor(DrawingCanvas canvas, int x, int y, SolidBrush?[,] colors)
{
    var center = colors[x, y];
    SolidBrush color;

    if (map.CanCross(new System.Drawing.Point(x, y), Direction.East))
    {
        var east = colors[x + 1, y];

        if (center is not null && east is not null) color = GetBrushes.GetLinearInterpretation(0.5f, center.Color, east.Color);
        else if (center is null && east is not null) color = east;
        else if (center is not null && east is null) color = center;
        else color = GetBrushes.GetLinearInterpretation(0.5f, chokepointTileInside.Color, chokepointTileOutside.Color);

        canvas.Fill(color, new Rectangle(imageStepSize * (x + 1), wallThickness + imageStepSize * y, wallThickness, roomSize));
    }

    if (map.CanCross(new System.Drawing.Point(x, y), Direction.South))
    {
        var south = colors[x, y + 1];

        if (center is not null && south is not null) color = GetBrushes.GetLinearInterpretation(0.5f, center.Color, south.Color);
        else if (center is null && south is not null) color = south;
        else if (center is not null && south is null) color = center;
        else color = GetBrushes.GetLinearInterpretation(0.5f, chokepointTileInside.Color, chokepointTileOutside.Color);

        canvas.Fill(color, new Rectangle(wallThickness + imageStepSize * x, imageStepSize * (y + 1), roomSize, wallThickness));
    }
}