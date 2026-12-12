namespace FeatherQR.Tests;

/// <summary>
/// Texture as fine as a finder's modules, with small finders drawn over it: the images where most windows of a row that read 1:1:3:1:1 are not finders, and where a finder is one pixel from not reading.
/// </summary>
internal static class FinderTextureRenderer
{
    /// <summary>A scene of 130 to 330 pixels by 60 to 200, another for each <paramref name="seed"/>: grain of 1 to 3 px, whole or stretched, on two grey levels or on all of them, under up to 40 finders of 1 to 3 px a module, upright, turned or stretched, with crisp edges or grey ones.</summary>
    internal static byte[] Render(int seed, out int width, out int height)
    {
        var random = new Random(seed);
        width = random.Next(130, 331);
        height = random.Next(60, 201);
        var levels = seed % 3;
        double grainX = (seed / 3 % 4) switch { 0 => 1, 1 => 1.3, 2 => 2, _ => 3 };
        var grainY = random.Next(3) == 0 ? grainX * 1.5 : grainX;

        var cells = new byte[width * height];
        for (var i = 0; i < cells.Length; i++)
            cells[i] = levels switch { 0 => (byte)(random.Next(2) * 255), 1 => (byte)random.Next(256), _ => (byte)(random.Next(100) < 35 ? 20 : 40) };
        var image = new byte[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
                image[y * width + x] = cells[(int)(y / grainY) * width + (int)(x / grainX)];
        }

        for (var finders = random.Next(41); finders > 0; finders--)
            DrawFinder(image, width, height, random, levels == 2 ? 20 : 0, levels == 2 ? 40 : 255);
        return image;
    }

    private static void DrawFinder(byte[] image, int width, int height, Random random, int dark, int light)
    {
        var moduleX = 1 + random.NextDouble() * 2;
        var moduleY = random.Next(3) == 0 ? moduleX * (0.5 + random.NextDouble() * 2) : moduleX;
        var turn = random.Next(2) == 0 ? 0 : random.NextDouble() * Math.PI / 2;
        var samples = random.Next(2) == 0 ? 1 : 4;
        double centreX = random.Next(width), centreY = random.Next(height), cos = Math.Cos(turn), sin = Math.Sin(turn);
        var reach = (int)(6.4 * Math.Max(moduleX, moduleY)) + 1;
        for (var y = Math.Max(0, (int)centreY - reach); y < Math.Min(height, centreY + reach); y++)
        {
            for (var x = Math.Max(0, (int)centreX - reach); x < Math.Min(width, centreX + reach); x++)
            {
                int inside = 0, darkSamples = 0;
                for (var sample = 0; sample < samples * samples; sample++)
                {
                    var dx = x + (sample % samples + 0.5) / samples - centreX;
                    var dy = y + (sample / samples + 0.5) / samples - centreY;
                    var ring = Math.Max(Math.Abs((dx * cos + dy * sin) / moduleX), Math.Abs((dy * cos - dx * sin) / moduleY));
                    if (ring > 4.5)
                        continue;
                    inside++;
                    if (ring < 1.5 || ring is >= 2.5 and < 3.5)
                        darkSamples++;
                }
                if (inside > 0)
                    image[y * width + x] = (byte)(light - (light - dark) * darkSamples / inside);
            }
        }
    }
}
