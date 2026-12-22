using System.IO;
using Vortice.Direct2D1;
using Vortice.WIC;
using YukkuriMovieMaker.Commons;

namespace CrEasy.Processors;

/// <summary>Mask image cache: reloaded only when the path changes.</summary>
internal sealed class MaskBitmap(IGraphicsDevicesAndContext devices) : IDisposable
{
    string path = "";
    public ID2D1Bitmap? Bitmap { get; private set; }

    public void Load(string newPath)
    {
        if (newPath == path) return;
        path = newPath;
        Dispose();
        if (!File.Exists(newPath)) return;
        try
        {
            using var factory = new IWICImagingFactory();
            using var decoder = factory.CreateDecoderFromFileName(newPath);
            using var frame = decoder.GetFrame(0);
            using var converter = factory.CreateFormatConverter();
            converter.Initialize(frame, PixelFormat.Format32bppPBGRA, BitmapDitherType.None, null, 0, BitmapPaletteType.Custom);
            Bitmap = devices.DeviceContext.CreateBitmapFromWicBitmap(converter);
        }
        catch (Exception e) when (e is SharpGen.Runtime.SharpGenException or IOException)
        {
            // Broken or unsupported file: fall back to the rectangular mask
        }
    }

    public void Dispose()
    {
        Bitmap?.Dispose();
        Bitmap = null;
    }
}
