# Uploads

Serenity has a complete upload infrastructure for handling file and image uploads in your row-based services. It covers storing the file, validating it, optionally processing images (scaling/thumbnails), moving the temporary file to its permanent location on save, deleting old files, and serving the file back to the client.

## How Uploads Work

Uploads follow a two-phase flow so that a file isn't committed to permanent storage until the row is actually saved:

1. **Temporary upload.** The client-side upload editor posts the file to a temporary upload endpoint (`/File/TemporaryUpload`). The endpoint uses [IUploadProcessor](../api/dotnet/Serenity.Net.Services/Serenity.Web/IUploadProcessor.md) to validate the file and write it to the temporary folder, returning a temporary path (prefixed `temporary/`). The row field is set to this temporary path. The template's `FilePage` checks `UploadSettings.TemporaryUploadPermission` (`?`, i.e. logged-in users, by default) before it accepts the file, so anonymous visitors cannot fill the disk. For a `CKEditor` request the check returns a JSON error instead of throwing, so the editor shows it.
2. **Save.** When the row is saved, the [FileUploadBehavior](../api/dotnet/Serenity.Net.Web/Serenity.Services/FileUploadBehavior.md) moves the temporary file to its permanent location, writes the permanent path into the field, and deletes (or archives) the previous file. Old temporary files are purged periodically.

Files are served back through [IUploadFileResponder](../api/dotnet/Serenity.Net.Web/Serenity.Web/IUploadFileResponder.md), which exposes files at `/upload/{path}`.

## Declaring an Upload Field

Decorating a `String` field on your **row** (not the form) with an upload editor attribute is enough to enable uploads. The attribute provides the editor type for the client and the options used by `FileUploadBehavior`.

```cs
[DisplayText("User Image"), Size(100)]
[ImageUploadEditor(FilenameFormat = "UserImage/~", CopyToHistory = true)]
public string? UserImage { get => fields.UserImage[this]; set => fields.UserImage[this] = value; }
```

The Northwind sample uses the same pattern:

```cs
[DisplayText("Product Image"), Size(100)]
[ImageUploadEditor(FilenameFormat = "ProductImage/~", CopyToHistory = true)]
public string? ProductImage { get => fields.ProductImage[this]; set => fields.ProductImage[this] = value; }
```

### Upload editor attributes

| Attribute | Editor type | Multiple? | Description |
| --- | --- | --- | --- |
| [ImageUploadEditor](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/ImageUploadEditorAttribute.md) | `ImageUpload` | No | Allows only image files by default |
| [FileUploadEditor](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/FileUploadEditorAttribute.md) | `ImageUpload` | No | Allows image and non-image files |
| [MultipleImageUploadEditor](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/MultipleImageUploadEditorAttribute.md) | `MultipleImageUpload` | Yes | Multiple images; stores a JSON array |
| [MultipleFileUploadEditor](../api/dotnet/Serenity.Net.Core/Serenity.ComponentModel/MultipleFileUploadEditorAttribute.md) | `MultipleImageUpload` | Yes | Multiple files; stores a JSON array |

> **Important:** put the attribute in `Row.cs`, not `Form.cs`. The `FileUploadBehavior` only runs when the attribute is on the field, so if you only put it on the form your files will stay in the temporary folder.

### Common options

All upload editor attributes derive from `BaseUploadEditorAttribute`, which exposes options such as:

- `FilenameFormat` — folder/file naming, e.g. `"UserImage/~"`.
- `OriginalNameProperty` — the name of another field in the row that stores the original file name.
- `MaxSize` / `MinSize` (bytes), `MaxWidth`/`MaxHeight`/`MinWidth`/`MinHeight`.
- `AllowNonImage`, `ImageExtensions`, `AllowedExtensions`.
- `ScaleWidth`/`ScaleHeight`, `ScaleSmaller`, `ScaleMode`, `ScaleQuality`, `ScaleBackColor`.
- `ThumbWidth`/`ThumbHeight`, `ThumbSizes`, `ThumbMode`, `ThumbQuality`, `ThumbBackColor`.
- `CopyToHistory` — archive the previous file instead of deleting it.
- `JsonEncodeValue` — multiple editors store the file list as a JSON array.
- `DropHint` / `DropHintDetail` — the text of the drop box that the editor shows while it has no file (or a local text key),
  and an optional line under it, instead of the default "Drop a file here or click to choose".
- `Toolbar` — keeps the toolbar with the select file and delete buttons, instead of the drop box and the menu or tile by the
  files. Off by default; set it for one editor, or for all of them with `FileUploadEditor.defaults.toolbar` and
  `MultipleFileUploadEditor.defaults.toolbar`. See [Editors](../editors/readme.md#file-editors).

For multiple uploads, each item in the stored JSON array is an [`UploadedFile`](../api/dotnet/Serenity.Net.Services/Serenity.Services/UploadedFile.md) with `Filename` and `OriginalName`. The `FilenameFormat` pattern is expanded by [UploadFormatting](../api/dotnet/Serenity.Net.Services/Serenity.Web/UploadFormatting.md) (`FormatFilename`), which substitutes the entity ID, group key, random code, date, and original file name.

## Upload Storage

[IUploadStorage](../api/dotnet/Serenity.Net.Services/Serenity.Web/IUploadStorage.md) abstracts where files live. It provides methods to write, read, delete, and copy files, get file URLs and sizes, and manage file metadata.

The default implementation, `DefaultUploadStorage`, is disk-based and writes files under `App_Data/upload/`. Related implementations include `DiskUploadStorage`, `TempUploadStorage`, and `CombinedUploadStorage`. `DiskUploadStorage` writes through [PhysicalDiskUploadFileSystem](../api/dotnet/Serenity.Net.Services/Serenity.Web/PhysicalDiskUploadFileSystem.md) (an `IDiskUploadFileSystem` implementation over the physical file system).

A file is found only by the name it is stored with. If you write your own `IDiskUploadFileSystem`, its `GetFullPath` must return that
name. This matters when your storage also matches other spellings of a name, e.g. because of a database collation.

`DefaultUploadStorage` itself is a `CombinedUploadStorage` of two `DiskUploadStorage` instances: a **permanent** storage rooted at `UploadSettings.Path` (default `App_Data/upload/`) served at `UploadSettings.Url` (default `/upload/`), and a **temporary** storage under `<path>/temporary` served at `<url>/temporary/`. The temporary prefix is what lets the framework distinguish temporary files (from the upload editor) from permanent ones, and is what `FileUploadBehavior` checks before copying a file into place.

StartSharp has a `SqlUploadStorage` that keeps the permanent files in a SQL database, see [Storage for Several Servers](../startsharp/features/sql-storage.md#uploaded-files).

[UploadPathHelper](../api/dotnet/Serenity.Net.Services/Serenity.Web/UploadPathHelper.md) contains path utilities (thumbnail names, security checks), and `UploadStorageExtensions` provides helpers such as `CopyTemporaryFile` and `GetThumbnailUrl`.

`GetFileUrl` returns an encoded address, so files with characters like `#` or `%` in their name open. Don't encode it again. The
same is true for `UploadHelper.dbFileUrl` on the client. Use `Uri.UnescapeDataString` if you read a file name from the address.

New temporary files are kept for at least 6 hours, even when there are more than 1000 of them, unless there are more than 50,000,
or they take more than 10 GB in total. If one user has more than 1000 of them, or more than 2 GB, only the oldest ones of that user are
deleted. See [File System](../framework/file-system.md) for how old files are cleaned.

A temporary file can only be used by the signed-in user who uploaded it. Others get a 404 answer for its address, and an error when they
save it to a record. This also works for your own code that calls `IUploadProcessor`. If your service reads a temporary file whose name
comes from the request, e.g. to import it, check it first:

```cs
uploadStorage.ValidateTemporaryFile(request.FileName, User, localizer);
```

`CanUseTemporaryFile` does the same check and returns a `bool`.

If your code creates a temporary file for a user in another way than `IUploadProcessor`, keep its owner, and count it against the limits
of the user:

```cs
uploadStorage.SetTemporaryOwner(path, User);
limiter.Add(User, path, size); // ITemporaryUploadLimiter
```

Storage is registered by `AddUploadStorage()`:

```cs
public static IServiceCollection AddUploadStorage(this IServiceCollection collection)
{
    collection.TryAddSingleton<IFilenameFormatSanitizer, DefaultFilenameFormatSanitizer>();
    collection.TryAddSingleton<IUploadStorage, DefaultUploadStorage>();
    collection.TryAddSingleton<IUploadValidator, DefaultUploadValidator>();
    collection.TryAddSingleton<IImageProcessor, ThrowingImageProcessor>();
    collection.TryAddSingleton<IUploadProcessor, DefaultUploadProcessor>();
    collection.TryAddSingleton<IUploadFileResponder, DefaultUploadFileResponder>();
    return collection;
}
```

### Registering an IImageProcessor

`AddUploadStorage()` registers a [ThrowingImageProcessor](../api/dotnet/Serenity.Net.Services/Serenity.Web/ThrowingImageProcessor.md) as a placeholder — any upload path that checks or resizes images (e.g. `[ImageUploadEditor]`, `[MultipleImageUploadEditor]`) throws a descriptive error unless you register a real [IImageProcessor](../api/dotnet/Serenity.Net.Services/Serenity.Web/IImageProcessor.md) **before** calling `AddUploadStorage()`:

```cs
// Startup.cs (StartSharp / Serene sample)
services.AddSingleton<IImageProcessor, SkiaSharpImageProcessor>();
services.AddUploadStorage(...);
```

> Serenity itself does not bundle an image processing library: the `SixLabors.ImageSharp` dependency was removed (the 2.1.13 package was marked vulnerable and no longer maintained, and newer versions have licensing issues), as were the legacy `ThumbnailGenerator` / `UploadProcessor` classes. StartSharp and Serene ship a `SkiaSharpImageProcessor` backed by SkiaSharp — you can copy it into your application. It covers image size detection, loading with format/extension detection, all scaling modes (stretch, preserve ratio with and without fill, crop) and encoding to JPEG, PNG, GIF and WebP. In-place scaling is optional in the `IImageProcessor` contract and is not supported by the SkiaSharp implementation.

See [Image Processors](image-processing.md) for a comparison of image libraries, implementations based on `System.Drawing.Common` (Windows only) and `SixLabors.ImageSharp`, and how to reduce the publish size SkiaSharp adds.

## Processing and Validation

The pipeline is handled by [IUploadProcessor](../api/dotnet/Serenity.Net.Services/Serenity.Web/IUploadProcessor.md), whose default implementation does the following when a file is posted:

1. **Security check** on the file name (via `UploadPathHelper.CheckFileNameSecurity`).
2. Optional **antivirus scan** through [IUploadAVScanner](../api/dotnet/Serenity.Net.Services/Serenity.Web/IUploadAVScanner.md).
3. **Validation** with [IUploadValidator](../api/dotnet/Serenity.Net.Services/Serenity.Web/IUploadValidator.md) — checks file size and allowed extensions, and image constraints (dimensions).
4. **Write the temporary file** to storage.
5. **Image processing** with [IImageProcessor](../api/dotnet/Serenity.Net.Services/Serenity.Web/IImageProcessor.md) — scale the main image and generate thumbnails if options specify sizes.
6. Returns a `ProcessedUploadInfo` whose `TemporaryFile` is the new temporary path.

If anything fails, the partially written temporary file is cleaned up and the exception is thrown (so the client shows a validation error).

> The old `UploadProcessor` class is obsolete — inject and use `IUploadProcessor` instead.

### Image processing

`ImageChecker` validates image content through the registered [IImageProcessor](../api/dotnet/Serenity.Net.Services/Serenity.Web/IImageProcessor.md) and returns an [`ImageCheckResult`](../api/dotnet/Serenity.Net.Services/Serenity.Web/ImageCheckResult.md) code describing why an image was rejected (e.g. `InvalidImage`, `WidthTooHigh`, `SizeMismatch`). Scaling and thumbnail generation also go through the same `IImageProcessor` (see [Registering an IImageProcessor](#registering-an-iimageprocessor) above), and [`ImageEncoderParams`](../api/dotnet/Serenity.Net.Services/Serenity.Web/ImageEncoderParams.md) carries the JPEG quality used when encoding. The scaling options (`ScaleWidth`, `ScaleHeight`, `ThumbWidth`, etc.) on the editor attribute control what happens.

## Configuration

[UploadSettings](../api/dotnet/Serenity.Net.Services/Serenity.Web/UploadSettings.md) are read from the `UploadSettings` section of `appsettings.json`:

```json
{
  "UploadSettings": {
    "Path": "App_Data/upload/",
    "Url": "~/upload/",
    "TemporaryUploadPermission": "?",
    "ExtensionBlacklistInclude": ".exe;.dll;",
    "ExtensionWhitelistExclude": ".zip;"
  }
}
```

- `Path` — the root folder for uploads (default `App_Data/upload/`).
- `Url` — the public URL prefix (default `~/upload/`).
- `TemporaryUploadPermission` — the permission (or permission expression) required to upload a temporary file (default
  `"?"`, any logged-in user). Set it to `"*"` when anonymous visitors must be able to upload, e.g. on a public sign-up or
  contact form with a file editor; the template's `FilePage` enforces it.
- `ExtensionBlacklist` / `ExtensionWhitelist` (plus `*Include` / `*Exclude` variants) — control which file extensions are allowed.
  `"ExtensionWhitelistExclude": ".svg"` refuses SVG uploads, which are otherwise accepted and served inline (see
  [UploadResponseHelper](#uploadresponsehelper)); this only affects new uploads, the SVG files that are already uploaded are
  still served.
- `MaxParallelImages` — how many images are loaded and scaled at the same time (default `4`), as an image takes much more memory
  than its file. The others wait up to 5 seconds, and are refused with an error after that. Raise it if many users upload images at
  the same time, and lower it on a server with little memory.
- `MaxTemporaryFilesPerUser` — how many files of a signed-in user are kept while they are not saved to a record yet (default `1000`).
  Set it to `0` to turn the limit off.
- `MaxTemporaryMegabytesPerUser` — how large these files can be in total, in megabytes (default `2048`). The last one is kept
  whatever its size is. Set it to `0` to turn the limit off.
- `EditableMetadataKeys` — metadata keys clients are allowed to set.

## Deleting and Archiving Files

When a field value changes, `FileUploadBehavior` registers the old file for deletion through `FilesToDelete` (via `UnitOfWork.RegisterFilesToDelete`), so the file is removed only if the transaction commits. If `CopyToHistory` is set, the old file is archived instead of deleted. The same happens on row delete (`OnAfterDelete`), unless the row uses soft delete.

`FilesToDelete` implements [IFilesToDelete](../api/dotnet/Serenity.Net.Services/Serenity.Web/IFilesToDelete.md), which tracks new and old files. [FilesToDeleteExtensions](../api/dotnet/Serenity.Net.Services/Serenity.Web/FilesToDeleteExtensions.md) provides `RegisterFilesToDelete`, which hooks the container into the unit of work so old files are deleted on commit and new files on rollback. [FileMetadataKeys](../api/dotnet/Serenity.Net.Services/Serenity.Web/FileMetadataKeys.md) defines the metadata keys stored alongside files (e.g. `OriginalName`, `EntityId`, `ImageSize`).

## Temporary → Permanent Copy

When a row is saved, `FileUploadBehavior` moves the temporary file to its permanent location. The copy is driven by `UploadStorageExtensions.CopyTemporaryFile`, which takes a [`CopyTemporaryFileOptions`](../api/dotnet/Serenity.Net.Services/Serenity.Web/CopyTemporaryFileOptions.md) (the temporary file, the target `FilenameFormat`, and an `IFilesToDelete` container) and returns a [`CopyTemporaryFileResult`](../api/dotnet/Serenity.Net.Services/Serenity.Web/CopyTemporaryFileResult.md) with the new path, original name, thumbnail flag, and file size. `FileUploadBehavior` also writes file metadata (entity table, type, field, property, and ID) via `SetFileMetadata`.

The [`OverwriteOption`](../api/dotnet/Serenity.Net.Services/Serenity.Web/OverwriteOption.md) controls what happens when a file already exists at the target path:

| Value | Behavior |
| --- | --- |
| `Disallowed` | Raise an error |
| `Overwrite` | Overwrite the target file |
| `AutoRename` | Find a suitable new name for the source file |

## File Read Access

Uploaded files are served through `/upload/{path}`. In StartSharp, a user can read a file if either is true:

- The user **can open the record** of the file, i.e. the retrieve service of its row returns it with the field. The permissions, the tenant and the
  other rules of the row apply.
- The user has the **permission of the file**. It is the one of the `[FileReadPermission]` or `[FileReadAccess]` attribute of the field,
  otherwise the `DefaultPermission` setting. It is `DENY` in new projects, so the files of a field without an attribute are only for
  the users who can open the record.

> **Note:** The file read access checks described in this section are enforced by `SecureUploadFileResponder`, which is provided by **Serenity.Pro.Extensions** (a premium package). It is available in **StartSharp** but **not in Serene**. The default `DefaultUploadFileResponder` (in the open-source framework) serves files without checking these attributes. Both serve the files with the same content type and security headers, as they create their response with [UploadResponseHelper.CreateResult](#uploadresponsehelper). In StartSharp, `SecureUploadFileResponder` is registered as the `IUploadFileResponder` via `AddSecureUploadFileResponder()` in `Startup.cs`:
>
> ```cs
> services.AddSecureUploadFileResponder();
> ```

> **Serene** has no such check. Anyone who has the address of an uploaded file can open it, even without signing in. Don't keep private files
> there, unless you write your own `IUploadFileResponder`.

Files whose name or folder ends with a dot or a space are refused in both, as Windows ignores these characters and the file
would have more than one address.

### Files for Other Users

Some files are for users who can't open the record. For example, the visitors of a shop see the image of a product, but they have no permission for
the Products page. Open the files of only that field:

```cs
// anyone, even without signing in
[ImageUploadEditor(FilenameFormat = "ProductImage/~")]
[FileReadPermission("*")]
public string? ProductImage { get; set; }

// not opened, so only for the users who can open the product
[FileUploadEditor(FilenameFormat = "ProductContract/~")]
public string? SupplierContract { get; set; }
```

| Permission | Who can read the files, besides the users who can open the record |
| --- | --- |
| `"*"` | Anyone, even without signing in |
| `"?"` | Any signed-in user, e.g. for the pictures of the users in an app that shows them next to their names |
| A permission key | The users with that permission |
| `"DENY"` | Nobody, whatever `DefaultPermission` is. Add `AllowBypass = false` to leave out `BypassPermission` too |

The permission of a field **adds to** the access of the record. To check only the permission, even for the users who can open the record, set
`PermissionOnly = true`.

### The User's Own Files

In StartSharp, the picture of a user is for the ones who can open the user record, and for that user:

```cs
[ImageUploadEditor(FilenameFormat = "UserImage/~"), FileReadAccess(AllowOwnUser = true)]
public partial string? UserImage { get; set; }
```

`AllowOwnUser` works in the row that is the `RowType` of `UserEntityOptions` in `Startup.cs`. It is off by default, as the user row may also have files that
the user shouldn't see. If your app shows the pictures of the other users too, use `[FileReadPermission("?")]` in place of it.

### `[FileReadPermission]`

[FileReadPermissionAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/FileReadPermissionAttribute.md) specifies a permission that lets the users who can't open the record read the file of a field:

```cs
[ImageUploadEditor(FilenameFormat = "UserImage/~")]
[FileReadPermission("Administration:Security")]
public string? UserImage { get; set; }
```

### `[FileReadAccess]`

[FileReadAccessAttribute](../api/dotnet/Serenity.Net.Core/Serenity.Data/FileReadAccessAttribute.md) is the base attribute with more options:

- `Permission` — the permission to check. Use `"*"` for public access, `"?"` for any logged-in user, or a specific key. If `LogicOperatorPermissionService` is registered, this can also be a logical expression like `A|B&!C`.
- `AllowBypass` — whether users with the bypass permission (see settings below) are allowed to read the file. Default `true`.
- `AllowOwnUser` — let the users read the file of [their own user record](#the-users-own-files). Default `false`.
- `PermissionOnly` — skip entity-level access control and use only permission-based access.

### `FileReadAccessSettings`

[FileReadAccessSettings](../api/dotnet/Serenity.Net.Core/Serenity.Web/FileReadAccessSettings.md) configures file read access from the `FileReadAccess` section of `appsettings.json`:

```json
{
  "FileReadAccess": {
    "BypassPermission": "Administration:General",
    "DefaultPermission": "DENY",
    "MissingMetadataPermission": "?",
    "PathPermissions": "^public/:*;^temporary/:*"
  }
}
```

- `BypassPermission` — a permission that bypasses all file read access checks (e.g. give administrators access to all files).
- `DefaultPermission` — the permission for the fields without an attribute, or with one that has no permission. It is `DENY` in new StartSharp projects. Without the setting, it is `"*"`, so anyone who has the address of a file can read it.
- `MissingMetadataPermission` — the permission for the files that have no metadata, or whose metadata doesn't tell a record, e.g. the ones that your own code copied. It is `DefaultPermission` when it is not set, and `?` in new StartSharp projects.
- `PathPermissions` — regex patterns for paths and their permissions, evaluated in order (default allows public access to `public/` and `temporary/`). The first match decides alone, before the record and the attributes are checked.
- `EnableAccessLogging` — log access control decisions for debugging.
- `ReturnForbidResult` — return a 403 instead of the default 404 when access is denied.

## Serving Uploaded Files

Uploaded files are served through an `IUploadFileResponder`, which reads a file from the upload storage and writes it to the HTTP response.

### IUploadFileResponder

[IUploadFileResponder](../api/dotnet/Serenity.Net.Web/Serenity.Web/IUploadFileResponder.md) is the abstraction for reading a file via the `/upload/{path}` route:

```cs
public interface IUploadFileResponder
{
    IActionResult Read(string pathInfo, IHeaderDictionary responseHeaders);
}
```

It takes the path from the URL and the response headers, and returns an `IActionResult` based on the file's MIME type.

### DefaultUploadFileResponder

[DefaultUploadFileResponder](../api/dotnet/Serenity.Net.Web/Serenity.Web/DefaultUploadFileResponder.md) is the default implementation. Its `Read` method:

1. Returns `404` if the path is not a safe file name (`UploadPathHelper.IsSecureFileName`). Use the same method for such an address in
   a page of your own.
2. Returns `404` if the file doesn't exist in the upload storage.
3. Creates the response with [UploadResponseHelper.CreateResult](#uploadresponsehelper), which determines the MIME type via `KnownMimeTypes.Get(path)` and decides whether the file is served inline or as an attachment, and which headers it gets.

### UploadResponseHelper

[UploadResponseHelper](../api/dotnet/Serenity.Net.Web/Serenity.Web/UploadResponseHelper.md) builds the result of a file read, so every `IUploadFileResponder` implementation serves files with the same content type and security headers. `CreateResult(uploadStorage, pathInfo, responseHeaders)`:

1. Adds an `X-Content-Type-Options: nosniff` header.
2. For PDFs, plain text, and images ([IsInlineMimeType](../api/dotnet/Serenity.Net.Web/Serenity.Web/UploadResponseHelper/IsInlineMimeType.md)), returns the file **inline** (`FileStreamResult` with the detected MIME type).
3. For everything else, returns the file as an **attachment** (`application/octet-stream` with a `Content-Disposition` header), so the browser downloads it instead of rendering it.
4. For the inline types that may contain active content ([IsSandboxedMimeType](../api/dotnet/Serenity.Net.Web/Serenity.Web/UploadResponseHelper/IsSandboxedMimeType.md), which is every inline type except PDF), also adds the [SandboxContentSecurityPolicy](../api/dotnet/Serenity.Net.Web/Serenity.Web/UploadResponseHelper/SandboxContentSecurityPolicy.md) header:

```text
Content-Security-Policy: default-src 'none'; img-src data:; font-src data:; style-src 'unsafe-inline'; sandbox
```

An image is also a document that can have a script in it, e.g. an SVG file. Shown in an `img` element such a file is harmless, as browsers don't run the scripts of an image, but when its URL is opened directly, the browser shows it as a document of the application, and the script could run in the origin of the application, with the session of the user who opened it. The `sandbox` directive turns the scripts of such a file off and gives it an opaque origin, so it can't reach the cookies, the storage or the services of the application, while the file is still displayed when it is opened directly. The CSP of the layout does not help here, as it is a `meta` tag and applies to the pages only, not to a file served from `/upload`.

PDF files are served inline **without** the header, as the built-in PDF viewers of some browsers don't work in a sandboxed document.

Both [DefaultUploadFileResponder](#defaultuploadfileresponder) and `SecureUploadFileResponder` of Serenity.Pro.Extensions create their result with `UploadResponseHelper.CreateResult`, so they can't differ. An application that has its own `IUploadFileResponder` should call it too, instead of creating the result itself:

```cs
public IActionResult Read(string pathInfo, IHeaderDictionary responseHeaders)
{
    UploadPathHelper.CheckFileNameSecurity(pathInfo);

    if (!uploadStorage.FileExists(pathInfo))
        return new NotFoundResult();

    // ... the access checks of the application

    return UploadResponseHelper.CreateResult(uploadStorage, pathInfo, responseHeaders);
}
```

### The /upload route

The route comes from `FilePageBase` of Serenity.Extensions, which also takes the temporary uploads. The `FilePage` of the templates derives from it:

```cs
public class FilePage(IUploadStorage uploadStorage, IUploadProcessor uploadProcessor,
    IPermissionService permissions, IOptions<UploadSettings> uploadSettings, ITextLocalizer localizer)
    : FilePageBase(uploadStorage, uploadProcessor, permissions, uploadSettings, localizer)
{
}
```

Its `Read` action delegates to the responder. Override an action to change it, and don't repeat its route attributes.

So a stored file with path `product/00001/00000001_abc.jpg` is served at `/upload/product/00001/00000001_abc.jpg`.

### KnownMimeTypes

[KnownMimeTypes](../api/dotnet/Serenity.Net.Web/Serenity.Web/KnownMimeTypes.md) is a static helper for determining the MIME type of a file from its extension:

- `Get(path)` — returns the MIME type, or `application/octet-stream` if unknown.
- `TryGet(path)` — returns the MIME type, or `null` if unknown.

It uses ASP.NET Core's `FileExtensionContentTypeProvider` for the standard mappings, plus a small set of additional known types (e.g. `.apng`, `.avif`). This is what [UploadResponseHelper.CreateResult](#uploadresponsehelper) uses to decide whether to serve a file inline or as a download.

## See Also

- [Service Behaviors](behaviors.md)
- [Built-in Service Behaviors](built-in-behaviors.md)
- [Save Request Handler](save_request_handler.md)
- [Image Processors](image-processing.md)
- [Antivirus Scan](../av.md)
