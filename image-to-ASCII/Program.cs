using System;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

class Program
{
  static void Main(string[] args)
  {
    if (args.Length == 0)
    {
      Console.WriteLine("Usage: dotnet run <image-path> [width]");
      return;
    }

    string path = args[0];

    // optional width argument
    int targetWidth = 100;
    if (args.Length >= 2 && int.TryParse(args[1], out int w))
      targetWidth = w;

    double charAspect = 2.0; // typical console characters height/width

    using var original = Image.Load<Rgba32>(path);

    // compute new size preserving aspect ratio
    int newWidth = targetWidth;
    int newHeight = (int)(original.Height * (targetWidth / (double)original.Width) / charAspect);

    using var image = original.Clone(ctx =>
        ctx.Resize(newWidth, newHeight)
           .Grayscale());

    var asciiImage = new string[image.Height];
    for (int i = 0; i < asciiImage.Length; i++) asciiImage[i] = "";

    for (int y = 0; y < image.Height; y++)
    {
      for (int x = 0; x < image.Width; x++)
      {
        var pixel = image[x, y];
        int brightness = (pixel.R + pixel.G + pixel.B) / 3;
        asciiImage[y] += GetAsciiChar(brightness);
      }
    }

    foreach (var line in asciiImage)
      Console.WriteLine(line);
  }

  static char GetAsciiChar(int brightness)
  {
    // gradient ordered from darkest to lightest
    string gradient = "@%#*+=-:. ";

    // map brightness (0-255) to gradient index
    int index = brightness * (gradient.Length - 1) / 255;

    return gradient[index];
  }
}
