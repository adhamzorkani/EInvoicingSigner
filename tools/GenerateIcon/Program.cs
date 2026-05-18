using System.Drawing;
using SkiaSharp;
using Svg.Skia;

if (args.Length < 2)
{
    Console.Error.WriteLine("Usage: GenerateIcon <input.svg> <output.ico>");
    return 1;
}

var svgPath = Path.GetFullPath(args[0]);
var icoPath = Path.GetFullPath(args[1]);

var svg = new SKSvg();
if (svg.Load(svgPath) is null)
{
    Console.Error.WriteLine("Failed to load SVG: " + svgPath);
    return 1;
}

const int size = 256;
var bounds = svg.Picture?.CullRect ?? new SKRect(0, 0, size, size);
using var surface = SKSurface.Create(new SKImageInfo(size, size, SKColorType.Bgra8888, SKAlphaType.Premul));
var canvas = surface.Canvas;
canvas.Clear(SKColors.Transparent);

var scale = Math.Min(size / bounds.Width, size / bounds.Height) * 0.9f;
var dx = (size - bounds.Width * scale) / 2f - bounds.Left * scale;
var dy = (size - bounds.Height * scale) / 2f - bounds.Top * scale;
canvas.Save();
canvas.Translate(dx, dy);
canvas.Scale(scale);
canvas.DrawPicture(svg.Picture);
canvas.Restore();

using var image = surface.Snapshot();
using var pngStream = new MemoryStream();
image.Encode(SKEncodedImageFormat.Png, 100).SaveTo(pngStream);
pngStream.Position = 0;

using var bitmap = new Bitmap(pngStream);
using var tempIcon = Icon.FromHandle(bitmap.GetHicon());
using var icon = (Icon)tempIcon.Clone();
using var fileStream = File.Create(icoPath);
icon.Save(fileStream);

Console.WriteLine("Wrote " + icoPath);
return 0;
