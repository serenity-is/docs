# Image Processors

Serenity does not ship an image library. Everything the upload system does with images goes through one interface, [IImageProcessor](../api/dotnet/Serenity.Net.Services/Serenity.Web/IImageProcessor.md), and your application decides which library implements it.

This page explains what the interface is used for, compares the libraries you can use, gives a complete implementation for [SkiaSharp](#skiasharp), [System.Drawing.Common](#systemdrawingcommon-windows-only) and [ImageSharp](#sixlaborsimagesharp), and shows how to [keep SkiaSharp's publish size small](#reducing-the-publish-size-of-skiasharp).

> StartSharp and Serene already include a `SkiaSharpImageProcessor` and register it. You only need this page if you want to use another library, or if your publish folder grew after the switch to SkiaSharp.

## What It Is Used For

`AddUploadStorage()` registers a [ThrowingImageProcessor](../api/dotnet/Serenity.Net.Services/Serenity.Web/ThrowingImageProcessor.md) as a placeholder. Uploads that check or resize images, for example fields with `[ImageUploadEditor]` or `[MultipleImageUploadEditor]`, fail with a descriptive error until you register a real processor **before** calling `AddUploadStorage()`:

```cs
services.AddSingleton<IImageProcessor, SkiaSharpImageProcessor>();
services.AddUploadStorage();
```

The upload system calls it to:

- **check an uploaded image** with `Load` and `GetImageSize`. [ImageChecker](../api/dotnet/Serenity.Net.Services/Serenity.Web/ImageChecker.md) rejects a file `Load` cannot read, and compares the size with the editor's width and height limits. The upload's file extension must be one of the extensions `Load` reports for the format, unless the editor sets `IgnoreExtensionMismatch`.
- **scale the image and generate thumbnails** with `Scale`, when the editor sets `ScaleWidth` / `ScaleHeight` or `ThumbSizes`.
- **encode** the scaled image and thumbnails with `Save`. They are always saved as JPEG (`image/jpeg`), using the quality from the editor's `ScaleQuality` / `ThumbQuality`.

The interface works with `object`, so each implementation decides what an image is (an `SKBitmap`, a `System.Drawing.Bitmap` and so on). The upload system disposes the objects it gets when it is done with them.

| Method | What it must do |
|---|---|
| `Load(stream, out formatInfo)` | Decode the image and report its MIME type and file extensions. Report extensions for every format it accepts, or uploads of that format fail the extension check. Throw `ArgumentException` for data that is not a supported image. |
| `GetImageSize(image)` | Return the width and height. |
| `Scale(image, width, height, mode, backgroundColor, inplace)` | Return a new, resized image. A `0` width or height means "keep the aspect ratio". The [ImageScaleMode](../api/dotnet/Serenity.Net.Core/Serenity.Web/ImageScaleMode.md) values are explained below. Scaling in place is optional: throw `NotSupportedException` if you don't support it, the upload system never asks for it. |
| `Save(image, target, mimeType, encoderParams)` | Encode the image to the stream. `encoderParams.Quality` is the JPEG quality (1-100). |

The scale modes, when both a width and a height are given:

- `StretchToFit`: resize to exactly that size, the aspect ratio may change.
- `PreserveRatioNoFill`: fit inside that size keeping the aspect ratio, so one side may be smaller than asked.
- `PreserveRatioWithFill`: fit inside that size keeping the aspect ratio, and fill the empty sides with `backgroundColor`, a hex color like `#ffffff`.
- `CropSourceImage`: fill that size keeping the aspect ratio, and cut off what does not fit.

## Choosing a Library

| Library | Platforms | Publish size | License | Notes |
|---|---|---|---|---|
| [SkiaSharp](#skiasharp) | Windows, Linux, macOS | about 14 MB for one platform, but over 450 MB with every platform and debug symbols, see [below](#reducing-the-publish-size-of-skiasharp) | MIT | Used by the StartSharp and Serene templates. Reads and writes JPEG, PNG, GIF and WebP. |
| [System.Drawing.Common](#systemdrawingcommon-windows-only) | **Windows only** | under 1 MB, it uses GDI+ which is part of Windows | MIT | Microsoft does not support it in services and ASP.NET apps, and GDI+ runs much of its work one call at a time per process, so it can be slow when many images are uploaded together. Fine for occasional uploads on a Windows server. No WebP. |
| [SixLabors.ImageSharp](#sixlaborsimagesharp) | Windows, Linux, macOS | about 2.6 MB, fully managed, no native files | Six Labors Split License | Free only in some cases, such as open source projects, companies under USD 1M annual revenue, or use as a transitive dependency; others need a commercial license. Since 3.2, Release builds also need a Six Labors license key. Serenity removed its ImageSharp 2.x dependency because that version is no longer maintained and was reported vulnerable, and because of this license. You may still use a newer version in your own application if its license suits you. Reads and writes JPEG, PNG, GIF and WebP. |

## SkiaSharp

This is the implementation the StartSharp and Serene templates use (`Modules/Common/AppServices/SkiaSharpImageProcessor.cs`). It needs these package references in your web project:

```xml
<ItemGroup>
  <PackageReference Include="SkiaSharp" />
</ItemGroup>
<ItemGroup Condition="$([MSBuild]::IsOSPlatform('Linux'))">
  <!-- Remove "Condition" above if you will publish on Windows/macOS but host on Linux/Ubuntu -->
  <PackageReference Include="SkiaSharp.NativeAssets.Linux.NoDependencies" />
</ItemGroup>
```

`SkiaSharp` brings the native library for Windows and macOS. Linux needs the extra `SkiaSharp.NativeAssets.Linux.NoDependencies` package, which the templates add only when building on Linux. If you build on Windows and host on Linux, remove that condition. If you host only on Windows, you don't need that package at all.

The template processor refuses an image with more than `MaxPixels` pixels, 100 million by default. A small file can decode to a large bitmap, at 4 bytes per pixel. So `Load` reads the size from the codec header first, before it allocates memory for the pixels. Set `MaxPixels` if your users need larger images.

Phones often save a photo sideways, with a note in the file (the EXIF orientation) that tells how to turn it. The scaled images and thumbnails don't have this note, so `Load` turns the image itself. Do the same in your own processor.

```cs
using SkiaSharp;
using System.IO;

namespace Serenity.Web;

/// <summary>
/// An <see cref="IImageProcessor"/> implementation based on SkiaSharp.
/// </summary>
/// <remarks>
/// Register this in <c>Startup.cs</c> before calling <c>services.AddUploadStorage()</c>:
/// <code>services.AddSingleton&lt;IImageProcessor, SkiaSharpImageProcessor&gt;();</code>
/// </remarks>
public class SkiaSharpImageProcessor : IImageProcessor
{
    private static readonly SKSamplingOptions Sampling = new(SKFilterMode.Linear, SKMipmapMode.Linear);

    /// <summary>
    /// The largest image that is loaded, in pixels, 100 million by default. An image takes 4 bytes of memory per pixel
    /// when it is loaded, while its file can be very small. One that has to be turned takes it twice for a moment.
    /// </summary>
    public long MaxPixels { get; set; } = 100_000_000;

    /// <inheritdoc/>
    public (int width, int height) GetImageSize(object image)
    {
        ArgumentNullException.ThrowIfNull(image);

        return image switch
        {
            SKBitmap bitmap => (bitmap.Width, bitmap.Height),
            SKImage skImage => (skImage.Width, skImage.Height),
            _ => throw new ArgumentOutOfRangeException(nameof(image))
        };
    }

    /// <inheritdoc/>
    public object? Load(Stream source, out ImageFormatInfo? formatInfo)
    {
        ArgumentNullException.ThrowIfNull(source);

        formatInfo = null;

        using var data = SKData.Create(source);
        using var codec = SKCodec.Create(data)
            ?? throw new ArgumentException("Invalid or unsupported image format.", nameof(source));

        // the codec only reads the header, so the size is known before the memory for the pixels is taken
        if ((long)codec.Info.Width * codec.Info.Height > MaxPixels)
            throw new ArgumentException($"The image has {codec.Info.Width} x {codec.Info.Height} pixels, which is more than " +
                $"the limit of {MaxPixels} pixels.", nameof(source));

        var bitmap = SKBitmap.Decode(data)
            ?? throw new ArgumentException("Error loading image.", nameof(source));

        // phones save a photo as the sensor sees it, and only note how it has to be turned
        if (codec.EncodedOrigin != SKEncodedOrigin.TopLeft)
        {
            using var encoded = bitmap;
            bitmap = ApplyOrigin(encoded, codec.EncodedOrigin);
        }

        formatInfo = new ImageFormatInfo
        {
            MimeType = GetMimeType(codec.EncodedFormat),
            FileExtensions = GetFileExtensions(codec.EncodedFormat)
        };

        return bitmap;
    }

    /// <inheritdoc/>
    public object Scale(object image, int width, int height, ImageScaleMode mode, string? backgroundColor, bool inplace)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (image is not SKBitmap source)
            throw new ArgumentOutOfRangeException(nameof(image));

        if (inplace)
            throw new NotSupportedException("Scaling images in place is not supported.");

        var sourceWidth = source.Width;
        var sourceHeight = source.Height;
        var padColor = ParseColor(backgroundColor);

        if (sourceWidth <= 0 || sourceHeight <= 0 || (width <= 0 && height <= 0))
            return GenerateEmptyBitmap(sourceWidth, sourceHeight, padColor);

        if (width == 0)
        {
            width = Math.Max(1, (int)Math.Round(sourceWidth * (height / (double)sourceHeight)));
            mode = ImageScaleMode.StretchToFit;
        }
        else if (height == 0)
        {
            height = Math.Max(1, (int)Math.Round(sourceHeight * (width / (double)sourceWidth)));
            mode = ImageScaleMode.StretchToFit;
        }

        return mode switch
        {
            ImageScaleMode.PreserveRatioNoFill => ScalePreserveRatioNoFill(source, width, height),
            ImageScaleMode.PreserveRatioWithFill => ScalePreserveRatioWithFill(source, width, height, padColor),
            ImageScaleMode.CropSourceImage => ScaleCropSourceImage(source, width, height),
            _ => ScaleTo(source, width, height)
        };
    }

    /// <inheritdoc/>
    public void Save(object image, Stream target, string mimeType, ImageEncoderParams encoderParams)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(mimeType);

        if (image is not SKBitmap bitmap)
            throw new ArgumentOutOfRangeException(nameof(image));

        var format = mimeType switch
        {
            "image/jpeg" => SKEncodedImageFormat.Jpeg,
            "image/png" => SKEncodedImageFormat.Png,
            "image/gif" => SKEncodedImageFormat.Gif,
            "image/webp" => SKEncodedImageFormat.Webp,
            _ => throw new ArgumentOutOfRangeException(nameof(mimeType))
        };

        var quality = encoderParams?.Quality ?? 0;
        if (quality <= 0 || quality > 100)
            quality = 75;

        using var skImage = SKImage.FromBitmap(bitmap);
        using var data = skImage.Encode(format, quality)
            ?? throw new InvalidOperationException($"Cannot encode image as {mimeType}.");

        data.SaveTo(target);
    }

    /// <summary>
    /// Creates a bitmap whose pixels are in the order that the image is shown, as the ones that are saved have no origin.
    /// </summary>
    private static SKBitmap ApplyOrigin(SKBitmap source, SKEncodedOrigin origin)
    {
        float width = source.Width;
        float height = source.Height;

        // the values are scaleX, skewX, transX, skewY, scaleY, transY and the perspective
        var matrix = origin switch
        {
            SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, width, 0, 1, 0, 0, 0, 1), // mirrored
            SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, width, 0, -1, height, 0, 0, 1), // upside down
            SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, height, 0, 0, 1), // upside down and mirrored
            SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1), // turned left and mirrored
            SKEncodedOrigin.RightTop => new SKMatrix(0, -1, height, 1, 0, 0, 0, 0, 1), // turned left
            SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, height, -1, 0, width, 0, 0, 1), // turned right and mirrored
            SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, width, 0, 0, 1), // turned right
            _ => SKMatrix.Identity
        };

        var result = matrix.ScaleX == 0 ? new SKBitmap(source.Height, source.Width) : new SKBitmap(source.Width, source.Height);
        using var canvas = new SKCanvas(result);
        canvas.SetMatrix(matrix);

        source.SetImmutable(); // so that the image uses its pixels instead of a copy
        using var image = SKImage.FromBitmap(source);
        canvas.DrawImage(image, 0, 0, SKSamplingOptions.Default);
        return result;
    }

    private static SKBitmap ScaleTo(SKBitmap source, int width, int height)
    {
        var result = new SKBitmap(width, height);
        using var canvas = new SKCanvas(result);
        using var image = SKImage.FromBitmap(source);
        canvas.DrawImage(image, new SKRect(0, 0, width, height), Sampling, null);
        return result;
    }

    private static SKBitmap ScalePreserveRatioNoFill(SKBitmap source, int width, int height)
    {
        var ratio = Math.Min(width / (double)source.Width, height / (double)source.Height);
        var scaledWidth = Math.Max(1, (int)Math.Round(source.Width * ratio));
        var scaledHeight = Math.Max(1, (int)Math.Round(source.Height * ratio));
        return ScaleTo(source, scaledWidth, scaledHeight);
    }

    private static SKBitmap ScalePreserveRatioWithFill(SKBitmap source, int width, int height, SKColor padColor)
    {
        var ratio = Math.Min(width / (double)source.Width, height / (double)source.Height);
        var scaledWidth = Math.Max(1, (int)Math.Round(source.Width * ratio));
        var scaledHeight = Math.Max(1, (int)Math.Round(source.Height * ratio));

        var result = new SKBitmap(width, height);
        using var canvas = new SKCanvas(result);
        canvas.Clear(padColor);

        var left = (width - scaledWidth) / 2f;
        var top = (height - scaledHeight) / 2f;
        using var image = SKImage.FromBitmap(source);
        canvas.DrawImage(image, new SKRect(left, top, left + scaledWidth, top + scaledHeight), Sampling, null);
        return result;
    }

    private static SKBitmap ScaleCropSourceImage(SKBitmap source, int width, int height)
    {
        var ratio = Math.Max(width / (double)source.Width, height / (double)source.Height);
        var scaledWidth = source.Width * ratio;
        var scaledHeight = source.Height * ratio;

        var result = new SKBitmap(width, height);
        using var canvas = new SKCanvas(result);

        var left = (width - scaledWidth) / 2.0;
        var top = (height - scaledHeight) / 2.0;
        using var image = SKImage.FromBitmap(source);
        canvas.DrawImage(image, new SKRect((float)left, (float)top,
            (float)(left + scaledWidth), (float)(top + scaledHeight)), Sampling, null);
        return result;
    }

    private static SKBitmap GenerateEmptyBitmap(int width, int height, SKColor color)
    {
        var result = new SKBitmap(Math.Max(1, width), Math.Max(1, height));
        using var canvas = new SKCanvas(result);
        canvas.Clear(color);
        return result;
    }

    private static SKColor ParseColor(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return SKColors.Black;

        return SKColor.TryParse(value, out var color) ? color : SKColors.Black;
    }

    private static string? GetMimeType(SKEncodedImageFormat format) => format switch
    {
        SKEncodedImageFormat.Jpeg => "image/jpeg",
        SKEncodedImageFormat.Png => "image/png",
        SKEncodedImageFormat.Gif => "image/gif",
        SKEncodedImageFormat.Webp => "image/webp",
        SKEncodedImageFormat.Bmp => "image/bmp",
        _ => null
    };

    private static IEnumerable<string>? GetFileExtensions(SKEncodedImageFormat format) => format switch
    {
        SKEncodedImageFormat.Jpeg => [".jpg", ".jpeg", ".jpe", ".jfif"],
        SKEncodedImageFormat.Png => [".png"],
        SKEncodedImageFormat.Gif => [".gif"],
        SKEncodedImageFormat.Webp => [".webp"],
        SKEncodedImageFormat.Bmp => [".bmp"],
        _ => null
    };
}
```

## Reducing the Publish Size of SkiaSharp

SkiaSharp's managed `SkiaSharp.dll` is small, but it comes with a native library for every platform, and SkiaSharp 4.x also ships native debug symbols for Windows. A plain `dotnet publish` copies all of them under a `runtimes` folder:

- `runtimes/win-x64`, `win-x86`, `win-arm64`: `libSkiaSharp.dll` (about 13 MB) **and `libSkiaSharp.pdb` (about 99 MB) each**
- `runtimes/osx`: `libSkiaSharp.dylib`
- `runtimes/linux-*`: thirteen `libSkiaSharp.so` files (x64, arm, arm64, musl, bionic, riscv64, loongarch64...), when the Linux package is referenced

In a test application with SkiaSharp 4.156.1, the Linux package and `Microsoft.Data.SqlClient`, the publish folder was:

| Publish | Size |
|---|---|
| `dotnet publish` | 492 MB |
| `dotnet publish` with [package pdbs removed](#remove-the-debug-symbols) | 210 MB |
| `dotnet publish` with [only win-x64 SkiaSharp files kept](#keep-only-the-skiasharp-files-for-your-platform) | 29 MB |
| `dotnet publish -r win-x64` with package pdbs removed | 25 MB |

### Publish for Your Server's Platform

If all your servers use the same platform, publishing for it is the simplest fix:

```bash
dotnet publish -c Release -r win-x64 --self-contained false
```

Only the native files of `win-x64` are copied, directly to the publish folder, and the `runtimes` folder is not created. Use `linux-x64` for a Linux server.

Pass the runtime identifier to `dotnet publish`, or set `<RuntimeIdentifier>` in your publish profile (`.pubxml`). Don't set it in the `.csproj`: there it also changes the build output folder, and every developer gets the native files of that platform only.

The 99 MB `libSkiaSharp.pdb` is still copied this way. Add the target below to remove it.

### Remove the Debug Symbols

A `.pdb` file is never needed to run the application. There are two kinds:

- The `.pdb` files of **your own assemblies** let .NET include file names and line numbers in exception stack traces, which helps when reading the exception log. Keep them.
- **Native** `.pdb` files that come with NuGet packages, like `libSkiaSharp.pdb`, are only used by a native debugger (WinDbg, Visual Studio) to investigate a crash inside that native library. .NET does not use them for stack traces.

The .NET SDK already leaves out the `.pdb` files of managed package assemblies (unless you set `CopyDebugSymbolFilesFromPackages` to `true`), but it copies native ones. This target, added to your web project's `.csproj`, removes `.pdb` files coming from any package on publish, and keeps your own:

```xml
<!-- Package-shipped debug symbols (e.g. libSkiaSharp.pdb, ~99 MB per platform)
     are not needed at runtime; the app's own .pdb files are kept for stack traces -->
<Target Name="RemovePackagePdbsFromPublish" AfterTargets="ResolvePackageAssets"
        Condition="'$(_IsPublishing)' == 'true'">
  <ItemGroup>
    <RuntimeTargetsCopyLocalItems Remove="@(RuntimeTargetsCopyLocalItems)" Condition="'%(Extension)' == '.pdb'" />
    <NativeCopyLocalItems Remove="@(NativeCopyLocalItems)" Condition="'%(Extension)' == '.pdb'" />
  </ItemGroup>
</Target>
```

It works for both a plain `dotnet publish` and one with `-r`.

### Keep Only the SkiaSharp Files for Your Platform

If you can't publish with a runtime identifier, for example because the same output is copied to more than one kind of server, this target keeps only the SkiaSharp native files of one platform and removes its debug symbols. It touches only the `SkiaSharp.NativeAssets.*` packages, so the platform files of other packages, like `Microsoft.Data.SqlClient`, are kept:

```xml
<!-- Publish output for win-x64 servers only: drop SkiaSharp native files for other
     platforms and libSkiaSharp.pdb (~99 MB per platform). Other packages are untouched. -->
<Target Name="TrimSkiaSharpNativeAssets" AfterTargets="ResolvePackageAssets"
        Condition="'$(_IsPublishing)' == 'true'">
  <ItemGroup>
    <_SkiaNativeAsset Include="@(RuntimeTargetsCopyLocalItems);@(NativeCopyLocalItems)"
      Condition="$([System.String]::Copy('%(NuGetPackageId)').StartsWith('SkiaSharp.NativeAssets.'))" />
    <_SkiaNativeAssetToRemove Include="@(_SkiaNativeAsset)"
      Condition="'%(_SkiaNativeAsset.RuntimeIdentifier)' != '' and '%(_SkiaNativeAsset.RuntimeIdentifier)' != 'win-x64'" />
    <_SkiaNativeAssetToRemove Include="@(_SkiaNativeAsset)" Condition="'%(Extension)' == '.pdb'" />
    <RuntimeTargetsCopyLocalItems Remove="@(_SkiaNativeAssetToRemove)" />
    <NativeCopyLocalItems Remove="@(_SkiaNativeAssetToRemove)" />
  </ItemGroup>
</Target>
```

Replace `win-x64` with the runtime identifier of your servers. Some notes:

- Both targets run only on publish (`_IsPublishing` is set by `dotnet publish`), so a developer building on macOS or Linux still gets the native library they need. If your publish tool does not set it, use a property of your own instead, like `'$(TrimNativeAssets)' == 'true'`, and pass `-p:TrimNativeAssets=true` when publishing.
- The application's `.deps.json` file still lists the removed files. This does no harm: .NET only looks for the files of the platform it runs on.
- If you also use `SkiaSharp.HarfBuzz`, its native files come from the `HarfBuzzSharp.NativeAssets.*` packages. Add `or $([System.String]::Copy('%(NuGetPackageId)').StartsWith('HarfBuzzSharp.NativeAssets.'))` to the first condition.

## System.Drawing.Common (Windows Only)

If your application runs only on Windows servers, `System.Drawing.Common` avoids SkiaSharp's native files completely: it calls GDI+, which is part of Windows. Before you choose it, keep in mind that:

- it fails with a `PlatformNotSupportedException` on Linux and macOS,
- Microsoft does not support it in Windows services and ASP.NET applications. GDI+ runs much of its work one call at a time per process, so it can be slow when many images are uploaded together, but it works for the occasional upload,
- it reads and writes JPEG, PNG, GIF and BMP, but not WebP. A WebP upload is rejected as an invalid image.

Replace the SkiaSharp package references with:

```xml
<PackageReference Include="System.Drawing.Common" />
```

Add a version for it to `Directory.Packages.props` if your solution uses central package management, or a `Version` attribute here if it does not.

Register it only on Windows. The class is marked Windows only, and without the check the platform compatibility analyzer reports a `CA1416` warning (an error in projects that treat warnings as errors):

```cs
if (OperatingSystem.IsWindows())
    services.AddSingleton<IImageProcessor, SystemDrawingImageProcessor>();
services.AddUploadStorage();
```

The implementation:

```cs
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.Versioning;

namespace Serenity.Web;

/// <summary>
/// An <see cref="IImageProcessor"/> implementation based on System.Drawing.Common (GDI+), Windows only.
/// </summary>
/// <remarks>
/// Register this in <c>Startup.cs</c> before calling <c>services.AddUploadStorage()</c>:
/// <code>services.AddSingleton&lt;IImageProcessor, SystemDrawingImageProcessor&gt;();</code>
/// </remarks>
[SupportedOSPlatform("windows")]
public class SystemDrawingImageProcessor : IImageProcessor
{
    /// <inheritdoc/>
    public (int width, int height) GetImageSize(object image)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (image is not Image img)
            throw new ArgumentOutOfRangeException(nameof(image));

        return (img.Width, img.Height);
    }

    /// <inheritdoc/>
    public object? Load(Stream source, out ImageFormatInfo? formatInfo)
    {
        ArgumentNullException.ThrowIfNull(source);

        formatInfo = null;

        // GDI+ needs the stream for the lifetime of an image loaded from it,
        // so load from a copy and return a bitmap that does not depend on it
        using var memory = new MemoryStream();
        source.CopyTo(memory);
        memory.Position = 0;

        Image loaded;
        try
        {
            loaded = Image.FromStream(memory, useEmbeddedColorManagement: false, validateImageData: true);
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException("Invalid or unsupported image format.", nameof(source), ex);
        }

        using (loaded)
        {
            var format = loaded.RawFormat.Guid;
            formatInfo = new ImageFormatInfo
            {
                MimeType = GetMimeType(format),
                FileExtensions = GetFileExtensions(format)
            };

            // phones save a photo as the sensor sees it, and only note how it has to be turned
            const int orientationId = 0x0112;
            var orientation = loaded.PropertyIdList.Contains(orientationId) ?
                BitConverter.ToUInt16(loaded.GetPropertyItem(orientationId)!.Value!, 0) : 1;

            var bitmap = new Bitmap(loaded);
            bitmap.RotateFlip(orientation switch
            {
                2 => RotateFlipType.RotateNoneFlipX,
                3 => RotateFlipType.Rotate180FlipNone,
                4 => RotateFlipType.Rotate180FlipX,
                5 => RotateFlipType.Rotate90FlipX,
                6 => RotateFlipType.Rotate90FlipNone,
                7 => RotateFlipType.Rotate270FlipX,
                8 => RotateFlipType.Rotate270FlipNone,
                _ => RotateFlipType.RotateNoneFlipNone
            });
            return bitmap;
        }
    }

    /// <inheritdoc/>
    public object Scale(object image, int width, int height, ImageScaleMode mode, string? backgroundColor, bool inplace)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (image is not Image source)
            throw new ArgumentOutOfRangeException(nameof(image));

        if (inplace)
            throw new NotSupportedException("Scaling images in place is not supported.");

        var sourceWidth = source.Width;
        var sourceHeight = source.Height;
        var padColor = ParseColor(backgroundColor);

        if (sourceWidth <= 0 || sourceHeight <= 0 || (width <= 0 && height <= 0))
            return GenerateEmptyBitmap(sourceWidth, sourceHeight, padColor);

        if (width == 0)
        {
            width = Math.Max(1, (int)Math.Round(sourceWidth * (height / (double)sourceHeight)));
            mode = ImageScaleMode.StretchToFit;
        }
        else if (height == 0)
        {
            height = Math.Max(1, (int)Math.Round(sourceHeight * (width / (double)sourceWidth)));
            mode = ImageScaleMode.StretchToFit;
        }

        return mode switch
        {
            ImageScaleMode.PreserveRatioNoFill => ScalePreserveRatioNoFill(source, width, height),
            ImageScaleMode.PreserveRatioWithFill => ScalePreserveRatioWithFill(source, width, height, padColor),
            ImageScaleMode.CropSourceImage => ScaleCropSourceImage(source, width, height),
            _ => Draw(source, width, height, null, new RectangleF(0, 0, width, height))
        };
    }

    /// <inheritdoc/>
    public void Save(object image, Stream target, string mimeType, ImageEncoderParams encoderParams)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(mimeType);

        if (image is not Image img)
            throw new ArgumentOutOfRangeException(nameof(image));

        var format = mimeType switch
        {
            "image/jpeg" => ImageFormat.Jpeg,
            "image/png" => ImageFormat.Png,
            "image/gif" => ImageFormat.Gif,
            "image/bmp" => ImageFormat.Bmp,
            _ => throw new ArgumentOutOfRangeException(nameof(mimeType))
        };

        if (format.Guid != ImageFormat.Jpeg.Guid)
        {
            img.Save(target, format);
            return;
        }

        var quality = encoderParams?.Quality ?? 0;
        if (quality <= 0 || quality > 100)
            quality = 75;

        var encoder = ImageCodecInfo.GetImageEncoders().First(x => x.FormatID == ImageFormat.Jpeg.Guid);
        using var parameters = new EncoderParameters(1);
        parameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)quality);
        img.Save(target, encoder, parameters);
    }

    private static Bitmap Draw(Image source, int width, int height, Color? padColor, RectangleF target)
    {
        var result = new Bitmap(width, height);
        try
        {
            using var graphics = Graphics.FromImage(result);
            if (padColor is not null)
                graphics.Clear(padColor.Value);

            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.SmoothingMode = SmoothingMode.HighQuality;

            // avoids a faded border, as GDI+ blends edge pixels with transparent ones by default
            using var attributes = new ImageAttributes();
            attributes.SetWrapMode(WrapMode.TileFlipXY);

            graphics.DrawImage(source, [
                    new PointF(target.Left, target.Top),
                    new PointF(target.Right, target.Top),
                    new PointF(target.Left, target.Bottom)
                ], new RectangleF(0, 0, source.Width, source.Height), GraphicsUnit.Pixel, attributes);

            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static Bitmap ScalePreserveRatioNoFill(Image source, int width, int height)
    {
        var ratio = Math.Min(width / (double)source.Width, height / (double)source.Height);
        var scaledWidth = Math.Max(1, (int)Math.Round(source.Width * ratio));
        var scaledHeight = Math.Max(1, (int)Math.Round(source.Height * ratio));
        return Draw(source, scaledWidth, scaledHeight, null, new RectangleF(0, 0, scaledWidth, scaledHeight));
    }

    private static Bitmap ScalePreserveRatioWithFill(Image source, int width, int height, Color padColor)
    {
        var ratio = Math.Min(width / (double)source.Width, height / (double)source.Height);
        var scaledWidth = Math.Max(1, (int)Math.Round(source.Width * ratio));
        var scaledHeight = Math.Max(1, (int)Math.Round(source.Height * ratio));
        var left = (width - scaledWidth) / 2f;
        var top = (height - scaledHeight) / 2f;
        return Draw(source, width, height, padColor, new RectangleF(left, top, scaledWidth, scaledHeight));
    }

    private static Bitmap ScaleCropSourceImage(Image source, int width, int height)
    {
        var ratio = Math.Max(width / (double)source.Width, height / (double)source.Height);
        var scaledWidth = (float)(source.Width * ratio);
        var scaledHeight = (float)(source.Height * ratio);
        var left = (width - scaledWidth) / 2f;
        var top = (height - scaledHeight) / 2f;
        return Draw(source, width, height, null, new RectangleF(left, top, scaledWidth, scaledHeight));
    }

    private static Bitmap GenerateEmptyBitmap(int width, int height, Color color)
    {
        var result = new Bitmap(Math.Max(1, width), Math.Max(1, height));
        using var graphics = Graphics.FromImage(result);
        graphics.Clear(color);
        return result;
    }

    private static Color ParseColor(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return Color.Black;

        try
        {
            return ColorTranslator.FromHtml(value);
        }
        catch (Exception)
        {
            return Color.Black;
        }
    }

    private static string? GetMimeType(Guid format)
    {
        if (format == ImageFormat.Jpeg.Guid) return "image/jpeg";
        if (format == ImageFormat.Png.Guid) return "image/png";
        if (format == ImageFormat.Gif.Guid) return "image/gif";
        if (format == ImageFormat.Bmp.Guid) return "image/bmp";
        return null;
    }

    private static IEnumerable<string>? GetFileExtensions(Guid format)
    {
        if (format == ImageFormat.Jpeg.Guid) return [".jpg", ".jpeg", ".jpe", ".jfif"];
        if (format == ImageFormat.Png.Guid) return [".png"];
        if (format == ImageFormat.Gif.Guid) return [".gif"];
        if (format == ImageFormat.Bmp.Guid) return [".bmp"];
        return null;
    }
}
```

## SixLabors.ImageSharp

ImageSharp is fully managed, so it adds no native files: `SixLabors.ImageSharp.dll` is about 2.6 MB (version 4.1.4), the same for every platform. It reads JPEG, PNG, GIF, WebP, BMP and a few other formats, and this implementation writes JPEG, PNG, GIF and WebP. Unlike the other two samples, it also supports scaling in place.

Before you choose it, check two things:

- **The license.** ImageSharp uses the [Six Labors Split License](https://github.com/SixLabors/ImageSharp/blob/main/LICENSE). It is free (Apache 2.0) for software under an open source license, as a transitive dependency, for companies with less than USD 1M annual gross revenue, and for non-profit organizations. Everyone else needs a [commercial license](https://sixlabors.com/pricing/).
- **The license key.** From version 3.2 on, the package checks for a Six Labors license key when it builds. Without one, a Debug build only shows a warning, but **a Release build fails** with `No Six Labors license found`. Set the key in the `SixLaborsLicenseKey` property, point the `SixLaborsLicenseFile` property to a license file, or put a `sixlabors.lic` file in your project folder. MSBuild also reads properties from environment variables, so a build server can provide the key as a `SixLaborsLicenseKey` secret, and the key does not need to be in your repository.

Version 3.1.12, the last 3.1 version, does not check for a key, but don't use it to avoid one: NuGet reports several known vulnerabilities in it (one moderate, three high severity). It reports none for 3.2.1 and 4.1.4.

Replace the SkiaSharp package references with:

```xml
<PackageReference Include="SixLabors.ImageSharp" />
```

and add its version to `Directory.Packages.props` (or put the `Version` attribute on the reference above if your solution does not use central package management):

```xml
<PackageVersion Include="SixLabors.ImageSharp" Version="4.1.4" />
```

This sample is written for ImageSharp 4.1.4 and also works unchanged with 3.2.1. Both have the same license and the same license key check.

```cs
services.AddSingleton<IImageProcessor, ImageSharpImageProcessor>();
services.AddUploadStorage();
```

The implementation:

```cs
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.IO;

namespace Serenity.Web;

/// <summary>
/// An <see cref="IImageProcessor"/> implementation based on SixLabors.ImageSharp.
/// </summary>
/// <remarks>
/// Register this in <c>Startup.cs</c> before calling <c>services.AddUploadStorage()</c>:
/// <code>services.AddSingleton&lt;IImageProcessor, ImageSharpImageProcessor&gt;();</code>
/// </remarks>
public class ImageSharpImageProcessor : IImageProcessor
{
    /// <inheritdoc/>
    public (int width, int height) GetImageSize(object image)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (image is not Image img)
            throw new ArgumentOutOfRangeException(nameof(image));

        return (img.Width, img.Height);
    }

    /// <inheritdoc/>
    public object? Load(Stream source, out ImageFormatInfo? formatInfo)
    {
        ArgumentNullException.ThrowIfNull(source);

        formatInfo = null;

        Image image;
        try
        {
            image = Image.Load(source);
        }
        catch (ImageFormatException ex)
        {
            throw new ArgumentException("Invalid or unsupported image format.", nameof(source), ex);
        }

        var format = image.Metadata.DecodedImageFormat;
        formatInfo = new ImageFormatInfo
        {
            MimeType = format?.DefaultMimeType,
            FileExtensions = format?.FileExtensions.Select(x => "." + x).ToArray()
        };

        // phones save a photo as the sensor sees it, and only note how it has to be turned
        image.Mutate(x => x.AutoOrient());

        return image;
    }

    /// <inheritdoc/>
    public object Scale(object image, int width, int height, ImageScaleMode mode, string? backgroundColor, bool inplace)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (image is not Image source)
            throw new ArgumentOutOfRangeException(nameof(image));

        var sourceWidth = source.Width;
        var sourceHeight = source.Height;
        var padColor = ParseColor(backgroundColor);

        if (sourceWidth <= 0 || sourceHeight <= 0 || (width <= 0 && height <= 0))
            return new Image<Rgba32>(Math.Max(1, sourceWidth), Math.Max(1, sourceHeight), padColor.ToPixel<Rgba32>());

        if (width == 0)
        {
            width = Math.Max(1, (int)Math.Round(sourceWidth * (height / (double)sourceHeight)));
            mode = ImageScaleMode.StretchToFit;
        }
        else if (height == 0)
        {
            height = Math.Max(1, (int)Math.Round(sourceHeight * (width / (double)sourceWidth)));
            mode = ImageScaleMode.StretchToFit;
        }

        var options = new ResizeOptions
        {
            Size = new Size(width, height),
            Mode = mode switch
            {
                ImageScaleMode.PreserveRatioNoFill => ResizeMode.Max,
                ImageScaleMode.PreserveRatioWithFill => ResizeMode.Pad,
                ImageScaleMode.CropSourceImage => ResizeMode.Crop,
                _ => ResizeMode.Stretch
            },
            PadColor = padColor
        };

        if (inplace)
        {
            source.Mutate(x => x.Resize(options));
            return source;
        }

        return source.Clone(x => x.Resize(options));
    }

    /// <inheritdoc/>
    public void Save(object image, Stream target, string mimeType, ImageEncoderParams encoderParams)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(mimeType);

        if (image is not Image img)
            throw new ArgumentOutOfRangeException(nameof(image));

        var quality = encoderParams?.Quality ?? 0;
        if (quality <= 0 || quality > 100)
            quality = 75;

        IImageEncoder encoder = mimeType switch
        {
            "image/jpeg" => new JpegEncoder { Quality = quality },
            "image/png" => new PngEncoder(),
            "image/gif" => new GifEncoder(),
            "image/webp" => new WebpEncoder(),
            _ => throw new ArgumentOutOfRangeException(nameof(mimeType))
        };

        img.Save(target, encoder);
    }

    private static Color ParseColor(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return Color.Black;

        return Color.TryParse(value, out var color) ? color : Color.Black;
    }
}
```

## See Also

- [Uploads](upload.md)
- [IImageProcessor API reference](../api/dotnet/Serenity.Net.Services/Serenity.Web/IImageProcessor.md)
