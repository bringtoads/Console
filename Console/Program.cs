using Microsoft.Extensions.DependencyInjection;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
internal class Program
{
    private static async Task Main(string[] args)
    {
        // Composition root
        var services = new ServiceCollection();
        //services.AddSingleton<IImageResizer, ImageResizer>();
        using var provider = services.BuildServiceProvider();

        //var resizer = provider.GetRequiredService<IImageResizer>();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Select an option:");
            Console.WriteLine("1) Resize images in folder");
            Console.WriteLine("0) Exit");
            Console.Write("Choice: ");
            var choice = Console.ReadLine()?.Trim();

            if (string.Equals(choice, "0", StringComparison.OrdinalIgnoreCase))
                break;

            if (string.Equals(choice, "1", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Enter the folder path containing images: ");
                var folderPath = Console.ReadLine();
                Console.Write("Enter the size you want (e.g. 128): ");
                var sizeText = Console.ReadLine();

                if (!int.TryParse(sizeText, out int size) || size <= 0)
                {
                    Console.WriteLine("Invalid size.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(folderPath))
                {
                    Console.WriteLine("Folder path is required.");
                    continue;
                }

                using var cts = new CancellationTokenSource();
                Console.CancelKeyPress += (s, e) =>
                {
                    e.Cancel = true;
                    cts.Cancel();
                };

                try
                {
                    // await resizer.ResizeFolderAsync(folderPath, size, cts.Token);
                    ResizePixelArt();
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("Operation canceled.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Unknown option.");
            }
        }

        Console.WriteLine("Exiting.");
    }
    private static void ResizePixelArt()
    {
        Console.WriteLine("Enter the folder path containing images:");
        string? folderPath = Console.ReadLine();

        Console.WriteLine("Enter the size you want:");
        string? size = Console.ReadLine();

        if (!string.IsNullOrEmpty(folderPath))
        {
            if (!Directory.Exists(folderPath))

            {
                Console.WriteLine("folder does not exits");
                return;
            }
            string formatString = $"Resized_{size}X{size}";
            string outputPath = Path.Combine(folderPath, formatString);
            Directory.CreateDirectory(outputPath);

            string[] files = Directory.GetFiles(folderPath, "*.*") ?? Array.Empty<string>();
            foreach (string file in files)
            {
                string ext = Path.GetExtension(file).ToLower();
                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp")
                {
                    try
                    {
                        using (Image img = Image.FromFile(file))
                        {
                            using (Bitmap resized = new Bitmap(768, 768))
                            {
                                using (Graphics g = Graphics.FromImage(resized))
                                {
                                    g.InterpolationMode = InterpolationMode.NearestNeighbor; // Good for pixel art
                                    g.PixelOffsetMode = PixelOffsetMode.Half;
                                    g.DrawImage(img, 0, 0, 768, 768);
                                }

                                string outFile = Path.Combine(outputPath, Path.GetFileName(file));
                                resized.Save(outFile);
                            }
                        }
                        Console.WriteLine($"Resized: {Path.GetFileName(file)}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing {file}: {ex.Message}");
                    }
                }
            }
            Console.WriteLine("Done! Resized images saved in: " + outputPath);
        }
    }
}


