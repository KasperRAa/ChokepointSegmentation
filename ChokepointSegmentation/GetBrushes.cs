using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation
{
    internal static class GetBrushes
    {
        public static SolidBrush WhiteBrush { get => Brushes.Solid(Color.White); }
        public static SolidBrush BlackBrush { get => Brushes.Solid(Color.Black); }

        public static SolidBrush GetYCbCrBrush(float y, float cb, float cr)
        {

            float r = y + 1.402f * (cr - 0.5f);
            float g = y - 0.344136f * (cb - 0.5f) - 0.714136f * (cr - 0.5f);
            float b = y + 1.772f * (cb - 0.5f);

            return Brushes.Solid(Color.FromScaledVector(new Vector4(r, g, b, 0)));
        }

        public static SolidBrush GetLinearInterpretation(float value, Color color1, Color color2)
        {
            return Brushes.Solid(Color.FromScaledVector(color1.ToScaledVector4() * (1 - value) + color2.ToScaledVector4() * value));
        }
    }
}
