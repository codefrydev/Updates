using SkiaSharp;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.PixelFormats;

namespace GenerateAlgorithmGifs;

public static class GifEncoder
{
    public sealed record GifFrame(SKBitmap Bitmap, int DelayMs);

    public static void Save(string outputPath, IReadOnlyList<GifFrame> frames)
    {
        if (frames.Count == 0)
            throw new ArgumentException("At least one frame is required.", nameof(frames));

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath))!);

        var first = frames[0].Bitmap;
        using var gif = new Image<Rgba32>(first.Width, first.Height);

        var gifMeta = gif.Metadata.GetGifMetadata();
        gifMeta.RepeatCount = 0; // Loop forever
        gifMeta.ColorTableMode = GifColorTableMode.Local;

        for (int i = 0; i < frames.Count; i++)
        {
            var (bitmap, delayMs) = frames[i];
            if (bitmap.ColorType != SKColorType.Rgba8888)
                throw new InvalidOperationException($"Expected Rgba8888 bitmap, got {bitmap.ColorType}.");

            using var frameImage = Image.LoadPixelData<Rgba32>(bitmap.GetPixelSpan(), bitmap.Width, bitmap.Height);
            var frameMeta = frameImage.Frames.RootFrame.Metadata.GetGifMetadata();
            // GIF delays are in 1/100ths of a second.
            frameMeta.FrameDelay = Math.Max(1, (int)Math.Round(delayMs / 10.0));
            frameMeta.DisposalMethod = GifDisposalMethod.RestoreToBackground;

            if (i == 0)
            {
                gif.Frames.AddFrame(frameImage.Frames.RootFrame);
                gif.Frames.RemoveFrame(0);
            }
            else
            {
                gif.Frames.AddFrame(frameImage.Frames.RootFrame);
            }
        }

        gif.SaveAsGif(outputPath, new SixLabors.ImageSharp.Formats.Gif.GifEncoder
        {
            ColorTableMode = GifColorTableMode.Local
        });
    }
}
