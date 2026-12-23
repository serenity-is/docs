# Serenity.Net.Web assembly

## Serenity namespace

| public type | description |
| --- | --- |
| static class [DataProtectorBinaryTokenExtensions](./Serenity/DataProtectorBinaryTokenExtensions.md) | Extension methods for IDataProtector to support tokens created via a BinaryWriter. |
| class [HttpContextServiceProviderAccessor](./Serenity/HttpContextServiceProviderAccessor.md) | An IServiceProviderAccessor that uses the current HTTP request's scoped service provider when available, falling back to the root provider otherwise. |
| class [ScriptCulture](./Serenity/ScriptCulture.md) | Culture options that are passed to the client side. |

## Serenity.ComponentModel namespace

| public type | description |
| --- | --- |
| class [EmailEditorAttribute](./Serenity.ComponentModel/EmailEditorAttribute.md) | Email editor type with two inputs. Prefer EmailAddressEditorAttribute which uses a single input. |

## Serenity.Data namespace

| public type | description |
| --- | --- |
| static class [ForXmlHelper](./Serenity.Data/ForXmlHelper.md) | Helper to generate T-SQL `FOR XML RAW` statements. |

## Serenity.Extensions.DependencyInjection namespace

| public type | description |
| --- | --- |
| static class [ApplicationPartsServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/ApplicationPartsServiceCollectionExtensions.md) | DI extension methods related to application parts and type source. |
| static class [DynamicScriptServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/DynamicScriptServiceCollectionExtensions.md) | Contains DI extension methods related to dynamic script services. |
| static class [EsBuildMinifierExtensions](./Serenity.Extensions.DependencyInjection/EsBuildMinifierExtensions.md) | Extensions for adding EsBuild minifiers to an IServiceCollection. |
| static class [EsmAccessApplicationBuilderExtensions](./Serenity.Extensions.DependencyInjection/EsmAccessApplicationBuilderExtensions.md) | Contains the extension to add the ESM access control to the request pipeline |
| static class [HttpContextServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/HttpContextServiceCollectionExtensions.md) | DI extension methods related to the HTTP context. |
| static class [NodeScriptRunnerExtensions](./Serenity.Extensions.DependencyInjection/NodeScriptRunnerExtensions.md) | Contains extension methods for [`NodeScriptRunner`](./Serenity.Web/NodeScriptRunner.md). |
| static class [ServiceCollectionConfigureExtensions](./Serenity.Extensions.DependencyInjection/ServiceCollectionConfigureExtensions.md) | DI extension methods related to configuration and options |
| static class [ServiceEndpointServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/ServiceEndpointServiceCollectionExtensions.md) | DI extension methods related to service endpoints. |
| static class [UploadServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/UploadServiceCollectionExtensions.md) | DI extension methods related to upload services. |

## Serenity.Navigation namespace

| public type | description |
| --- | --- |
| class [NavigationHelper](./Serenity.Navigation/NavigationHelper.md) | Contains helper methods for navigation models and items. |
| class [NavigationLinkAttribute](./Serenity.Navigation/NavigationLinkAttribute.md) | A navigation item with a link. |

## Serenity.Reporting namespace

| public type | description |
| --- | --- |
| class [DefaultReportFactory](./Serenity.Reporting/DefaultReportFactory.md) | Default implementation of IReportFactory. |
| class [DefaultReportRenderer](./Serenity.Reporting/DefaultReportRenderer.md) | Default implementation of IReportRenderer. |
| class [WKHtmlToPdf](./Serenity.Reporting/WKHtmlToPdf.md) | HTML to PDF converter class using WKHTMLToPdf. |
| class [WKHtmlToPdfConverter](./Serenity.Reporting/WKHtmlToPdfConverter.md) | Implementation of IWKHtmlToPdfConverter. |
| class [WKHtmlToPdfSettings](./Serenity.Reporting/WKHtmlToPdfSettings.md) | Set of WKHTMLToPdf settings. |

## Serenity.Services namespace

| public type | description |
| --- | --- |
| class [AntiforgeryCookieResultFilterAttribute](./Serenity.Services/AntiforgeryCookieResultFilterAttribute.md) | Appends the anti forgery token as a `CSRF-TOKEN` cookie to the response, so that AJAX calls can read it client side and send it as a header. |
| class [AuthorizeCreateAttribute](./Serenity.Services/AuthorizeCreateAttribute.md) | Authorizes access to a service method by reading one of InsertPermissionAttribute, ModifyPermissionAttribute or ReadPermissionAttribute from the target type, which is usually a Row class. |
| class [AuthorizeDeleteAttribute](./Serenity.Services/AuthorizeDeleteAttribute.md) | Authorizes access to a service method by reading one of DeletePermissionAttribute, ModifyPermissionAttribute or ReadPermissionAttribute from the target type, which is usually a Row class. |
| class [AuthorizeListAttribute](./Serenity.Services/AuthorizeListAttribute.md) | Authorizes access to a service method by reading ReadPermissionAttribute. It also allows lookup mode access (as an OR permission) if the source type has ServiceLookupPermissionAttribute. |
| class [AuthorizeRetrieveAttribute](./Serenity.Services/AuthorizeRetrieveAttribute.md) | Authorizes retrieve access to a service method by reading ReadPermissionAttribute. |
| class [AuthorizeUndeleteAttribute](./Serenity.Services/AuthorizeUndeleteAttribute.md) | Authorizes access to a service method by reading one of UndeletePermissionAttribute, DeletePermissionAttribute, ModifyPermissionAttribute or ReadPermissionAttribute from the target type, which is usually a Row class. |
| class [AuthorizeUpdateAttribute](./Serenity.Services/AuthorizeUpdateAttribute.md) | Authorizes access to a service method by reading one of UpdatePermissionAttribute, ModifyPermissionAttribute or ReadPermissionAttribute from the target type, which is usually a Row class. |
| static class [EndpointExtensions](./Serenity.Services/EndpointExtensions.md) | Contains some extensions for service endpoints. |
| class [FileUploadBehavior](./Serenity.Services/FileUploadBehavior.md) | Behavior class that handles FileUploadEditorAttribute and ImageUploadEditorAttribute. |
| class [HandleControllerExceptionAttribute](./Serenity.Services/HandleControllerExceptionAttribute.md) | An exception filter attribute to handle controller exceptions and return them as a view. |
| class [HandleServiceExceptionAttribute](./Serenity.Services/HandleServiceExceptionAttribute.md) | An exception filter attribute to handle service exceptions and return them as ServiceResponse objects. |
| class [JsonRequestAttribute](./Serenity.Services/JsonRequestAttribute.md) | An action filter for methods that accept JSON content via their "request" arguments. |
| class [Result&lt;TResponse&gt;](./Serenity.Services/Result-1.md) | An action result type containing an object. |
| class [ResultWithStatus&lt;TResponse&gt;](./Serenity.Services/ResultWithStatus-1.md) | An action result type containing an object with a status code. |
| class [ServiceAuthorizeAttribute](./Serenity.Services/ServiceAuthorizeAttribute.md) | Authorizes access to a service action. Optionally checks the permission provided as the first argument. Use special permission key `?` to check for logged-in users, and `*` to allow anyone including anonymous access. This returns a service error instead of raising an exception like [`PageAuthorizeAttribute`](./Serenity.Web/PageAuthorizeAttribute.md). |
| abstract class [ServiceEndpoint](./Serenity.Services/ServiceEndpoint.md) | Subclass of controller for service endpoints. |
| class [ServiceEndpointActionModelConvention](./Serenity.Services/ServiceEndpointActionModelConvention.md) | Action model convention for [`ServiceEndpoint`](./Serenity.Services/ServiceEndpoint.md) actions. |
| class [ServiceEndpointApplicationModelProvider](./Serenity.Services/ServiceEndpointApplicationModelProvider.md) | Applies action model conventions for [`ServiceEndpoint`](./Serenity.Services/ServiceEndpoint.md) controllers. |
| class [ServiceEndpointBindingMetadataProvider](./Serenity.Services/ServiceEndpointBindingMetadataProvider.md) | An IBindingMetadataProvider which configures `ModelMetadata.IsBindingAllowed` to `false` for IDbConnection and IUnitOfWork types. |
| class [ServiceEndpointModelBinderProvider](./Serenity.Services/ServiceEndpointModelBinderProvider.md) | Provides model binding for service endpoints. |
| class [ServiceEndpointNullModelBinder](./Serenity.Services/ServiceEndpointNullModelBinder.md) | Null model binder for interface arguments. |

## Serenity.Web namespace

| public type | description |
| --- | --- |
| class [AntiforgeryFilterOptions](./Serenity.Web/AntiforgeryFilterOptions.md) | Options for AutoValidateAntiforgeryIgnoreBearerFilter. |
| class [ApplicationPartsTypeSource](./Serenity.Web/ApplicationPartsTypeSource.md) | Implementation of a type source that uses ApplicationPartManager to get assemblies. Note that it only includes assemblies that are marked with TypeSourceAssemblyAttribute, which is automatically added to assemblies that reference the Serenity.Net.Web NuGet package (or Serenity.Net.Web.targets). |
| class [AutoValidateAntiforgeryIgnoreBearerAttribute](./Serenity.Web/AutoValidateAntiforgeryIgnoreBearerAttribute.md) | An attribute that causes validation of antiforgery tokens for all unsafe HTTP methods. An antiforgery token is required for HTTP methods other than GET, HEAD, OPTIONS, and TRACE, and when there is no cookie header and authorization is Bearer, e.g. JWT. |
| abstract class [BaseDynamicDataGenerator](./Serenity.Web/BaseDynamicDataGenerator.md) | Base class for generating `.json` files under the `dynamic-data` folder for script testing purposes. |
| static class [ButtonTexts](./Serenity.Web/ButtonTexts.md) | The texts of the buttons that many pages and dialogs share, e.g. Save, Refresh or Discard changes, so that they are translated once. A text that a page means differently, e.g. a Delete that deletes something else than the record of the page, can still be its own. |
| static class [CheckTreeEditorTexts](./Serenity.Web/CheckTreeEditorTexts.md) |  |
| static class [ColumnPickerDialogTexts](./Serenity.Web/ColumnPickerDialogTexts.md) |  |
| class [ColumnsScriptRegistration](./Serenity.Web/ColumnsScriptRegistration.md) | Contains registration methods for ColumnsScript types. |
| class [ContentHashCache](./Serenity.Web/ContentHashCache.md) | Default [`IContentHashCache`](./Serenity.Web/IContentHashCache.md) implementation. |
| class [CssBundleBuilder](./Serenity.Web/CssBundleBuilder.md) | Default implementation of [`ICssBundleBuilder`](./Serenity.Web/ICssBundleBuilder.md). |
| class [CssBundleManager](./Serenity.Web/CssBundleManager.md) | Default implementation of [`ICssBundleManager`](./Serenity.Web/ICssBundleManager.md). |
| class [CssBundlingOptions](./Serenity.Web/CssBundlingOptions.md) | Options for CSS bundling. |
| class [CssMinifyOptions](./Serenity.Web/CssMinifyOptions.md) | Set of options for CSS minifying. |
| class [CssMinifyResult](./Serenity.Web/CssMinifyResult.md) | Result returned from a CSS minifier. |
| static class [DataGridTexts](./Serenity.Web/DataGridTexts.md) |  |
| class [DataScriptRegistration](./Serenity.Web/DataScriptRegistration.md) | Contains helper methods for data script registration. |
| static class [DateTimeEditorTexts](./Serenity.Web/DateTimeEditorTexts.md) |  |
| class [DefaultFileWatcherFactory](./Serenity.Web/DefaultFileWatcherFactory.md) | Default implementation of [`IFileWatcherFactory`](./Serenity.Web/IFileWatcherFactory.md) that keeps created watchers alive for the lifetime of the factory. |
| class [DefaultLocalTextInitializer](./Serenity.Web/DefaultLocalTextInitializer.md) | Default ILocalTextInitializer that registers base texts and JSON texts from the `App_Data/texts` folder, then the texts of the IDynamicLocalTextSource services, which are kept in the data of the application. |
| class [DefaultUploadFileResponder](./Serenity.Web/DefaultUploadFileResponder.md) | Default implementation of the upload file responder. |
| class [DefaultUploadStorage](./Serenity.Web/DefaultUploadStorage.md) | Default IUploadStorage implementation which uses a combined upload storage of two DiskUploadStorage instances. |
| static class [DialogTexts](./Serenity.Web/DialogTexts.md) |  |
| class [DistinctValuesRegistration](./Serenity.Web/DistinctValuesRegistration.md) | Contains helper methods for distinct values scripts. |
| class [DistinctValuesScript&lt;TRow&gt;](./Serenity.Web/DistinctValuesScript-1.md) | A dynamic script type for distinct values of a field. |
| class [DynamicScriptManager](./Serenity.Web/DynamicScriptManager.md) | Default implementation of [`IDynamicScriptManager`](./Serenity.Web/IDynamicScriptManager.md). |
| static class [EntityDialogTexts](./Serenity.Web/EntityDialogTexts.md) |  |
| static class [EntityGridTexts](./Serenity.Web/EntityGridTexts.md) |  |
| class [EsmAccessControlOptions](./Serenity.Web/EsmAccessControlOptions.md) | Options for the ESM access control (see `UseEsmAccessControl`), which serves the ES modules and chunks under an `esm` folder (e.g. `/esm/` or `/Serenity.Extensions/esm/`) only to users who may load an entry point (e.g. a page module) that needs them, using the `build.esm-manifest` that tsbuild writes next to them. |
| class [EsmAccessPolicy](./Serenity.Web/EsmAccessPolicy.md) | Determines who can load the files under an `esm` folder from the `build.esm-manifest` in the folder and [`EsmAccessControlOptions`](./Serenity.Web/EsmAccessControlOptions.md). See [`EsmAccessControlOptions`](./Serenity.Web/EsmAccessControlOptions.md) for the rules. |
| class [EsmFileAccess](./Serenity.Web/EsmFileAccess.md) | The access to a file that [`EsmAccessPolicy`](./Serenity.Web/EsmAccessPolicy.md) determines. |
| enum [EsmFileAccessKind](./Serenity.Web/EsmFileAccessKind.md) | The kind of access to a file that [`EsmAccessPolicy`](./Serenity.Web/EsmAccessPolicy.md) determines. |
| class [EsmManifest](./Serenity.Web/EsmManifest.md) | The contents of the `build.esm-manifest` file that tsbuild writes to an `esm` folder. |
| class [EsmPathPattern](./Serenity.Web/EsmPathPattern.md) | A glob pattern for [`EsmAccessControlOptions`](./Serenity.Web/EsmAccessControlOptions.md), which matches a path relative to an `esm` folder, or the full request path if it starts with a slash. Supports `**` (any characters), `*` (any characters except a slash) and `?` (a single character except a slash). Matching is case-insensitive. |
| static class [ExcelContentResult](./Serenity.Web/ExcelContentResult.md) | Excel content result helper methods. |
| class [FeatureBarrierAttribute](./Serenity.Web/FeatureBarrierAttribute.md) | An attribute that can be placed on MVC controllers, controller actions, or Razor pages to require all or any of a set of features to be enabled. Note that if no IFeatureToggles service is registered, the feature barrier will always pass. |
| class [FileWatcher](./Serenity.Web/FileWatcher.md) | Default file watcher implementation for the physical file system. |
| class [FilteredFileProvider](./Serenity.Web/FilteredFileProvider.md) | A file provider that only exposes the files of another file provider that a filter accepts, e.g. by the include / exclude patterns of [`StaticAssetPatternFilter`](./Serenity.Web/StaticAssetPatternFilter.md). Directories are always exposed, their contents are filtered. |
| static class [FilterPanelTexts](./Serenity.Web/FilterPanelTexts.md) |  |
| class [FormScriptRegistration](./Serenity.Web/FormScriptRegistration.md) | Contains registration methods for FormScript types. |
| static class [FormValidationTexts](./Serenity.Web/FormValidationTexts.md) |  |
| class [HandleAccessDeniedAttribute](./Serenity.Web/HandleAccessDeniedAttribute.md) | Answers a request of a page or a file with the status 403 and the message of the error, instead of the status 500 of an unexpected error, when its action finds out that the user lacks a permission, e.g. as it depends on the record or the report that is asked for. The other errors are left as they are. |
| static class [HtmlContentEditorTexts](./Serenity.Web/HtmlContentEditorTexts.md) |  |
| static class [HtmlCspExtensions](./Serenity.Web/HtmlCspExtensions.md) | Contains CSP related extension methods for HTML helpers and HTTP contexts. |
| static class [HtmlImportMapExtensions](./Serenity.Web/HtmlImportMapExtensions.md) | Contains import map related extension methods for HTML helpers and HTTP contexts. |
| static class [HtmlLayoutFilesExtensions](./Serenity.Web/HtmlLayoutFilesExtensions.md) | Contains extensions for including layout CSS and JS files declared with [`LayoutCssFileAttribute`](./Serenity.Web/LayoutCssFileAttribute.md) / [`LayoutScriptFileAttribute`](./Serenity.Web/LayoutScriptFileAttribute.md). |
| static class [HtmlLazyTypesExtensions](./Serenity.Web/HtmlLazyTypesExtensions.md) | Contains extensions for the client side types that are loaded when they are first requested. |
| static class [HtmlScriptExtensions](./Serenity.Web/HtmlScriptExtensions.md) | Contains Serenity related helper methods that can be used in Razor CSHTML files. |
| class [HttpContextItemsAccessor](./Serenity.Web/HttpContextItemsAccessor.md) | Default implementation of IHttpContextItemsAccessor that reads the HttpContext items. |
| class [HttpContextUserAccessor](./Serenity.Web/HttpContextUserAccessor.md) | Default implementation of IUserAccessor that reads the current user from the HTTP context. |
| static class [HttpRequestExtensions](./Serenity.Web/HttpRequestExtensions.md) | Contains HTTP request related extensions. |
| interface [IContentHashCache](./Serenity.Web/IContentHashCache.md) | An abstraction for a content hash cache, which contains hashes of web servable files. |
| interface [ICssBundleBuilder](./Serenity.Web/ICssBundleBuilder.md) | Abstraction for building a CSS bundle from a list of source files. |
| interface [ICssBundleManager](./Serenity.Web/ICssBundleManager.md) | Abstraction for a CSS bundling manager. |
| interface [ICssMinifier](./Serenity.Web/ICssMinifier.md) | Abstraction for a CSS minifier. |
| interface [IDynamicScriptManager](./Serenity.Web/IDynamicScriptManager.md) | Dynamic script manager abstraction. |
| interface [IFileWatcher](./Serenity.Web/IFileWatcher.md) | Abstraction for a file system watcher. |
| interface [IFileWatcherFactory](./Serenity.Web/IFileWatcherFactory.md) | An abstract factory for creating file system watchers. |
| interface [ILayoutCssFileProvider](./Serenity.Web/ILayoutCssFileProvider.md) | Abstraction for a provider of layout CSS files declared with [`LayoutCssFileAttribute`](./Serenity.Web/LayoutCssFileAttribute.md). |
| interface [ILayoutScriptFileProvider](./Serenity.Web/ILayoutScriptFileProvider.md) | Abstraction for a provider of layout script files declared with [`LayoutScriptFileAttribute`](./Serenity.Web/LayoutScriptFileAttribute.md). |
| interface [ILocalTextPermissionFilter](./Serenity.Web/ILocalTextPermissionFilter.md) | Filters the local texts sent to the client by the permissions of the current user. |
| interface [IScriptBundleBuilder](./Serenity.Web/IScriptBundleBuilder.md) | Abstraction for building a script bundle from a list of source files. |
| interface [IScriptBundleManager](./Serenity.Web/IScriptBundleManager.md) | Abstraction for a script bundling manager. |
| interface [IScriptMinifier](./Serenity.Web/IScriptMinifier.md) | Abstraction for a script minifier. |
| interface [IStartedProcess](./Serenity.Web/IStartedProcess.md) | Abstraction for a started system process, so it can be replaced in tests. |
| interface [IUploadFileResponder](./Serenity.Web/IUploadFileResponder.md) | Abstraction for reading a file via `/upload/path`, e.g. the Read action in the FilePage. |
| interface [IWebRootFileWatcher](./Serenity.Web/IWebRootFileWatcher.md) | Provides change tokens for web files (under `wwwroot` or static web assets), usually only in development, by reusing physical file providers. |
| static class [KnownMimeTypes](./Serenity.Web/KnownMimeTypes.md) | Contains a set of known popular mime types. |
| class [LayoutCssBundleScript](./Serenity.Web/LayoutCssBundleScript.md) | A predefined dynamic CSS bundle that concatenates the layout CSS files declared with [`LayoutCssFileAttribute`](./Serenity.Web/LayoutCssFileAttribute.md). It is registered under [`ScriptName`](./Serenity.Web/LayoutCssBundleScript/ScriptName.md) at startup, so it can be referenced from a bundle definition (e.g. `dynamic://CssBundle.LayoutCssFiles`) or rendered with `@Html.Stylesheet("dynamic://CssBundle.LayoutCssFiles")`. |
| class [LayoutCssFileAttribute](./Serenity.Web/LayoutCssFileAttribute.md) | Declares a CSS file that should be included in the layout on every page, usually rendered with `@Html.LayoutCssFiles()`. This is intended for dynamically loaded libraries that need their navigation or layout styles to be available on all pages, without depending on a page specific entry point. The declared files are also exposed as a predefined dynamic bundle named [`ScriptName`](./Serenity.Web/LayoutCssBundleScript/ScriptName.md), which can be referenced from a bundle definition (e.g. `dynamic://CssBundle.LayoutCssFiles`). Note that the predefined bundle is generated once and cached, so it does not follow feature toggles dynamically; use `@Html.LayoutCssFiles()` for that. |
| class [LayoutCssFileOptions](./Serenity.Web/LayoutCssFileOptions.md) | Options for layout CSS files declared with [`LayoutCssFileAttribute`](./Serenity.Web/LayoutCssFileAttribute.md). |
| class [LayoutCssFileProvider](./Serenity.Web/LayoutCssFileProvider.md) | Default implementation of [`ILayoutCssFileProvider`](./Serenity.Web/ILayoutCssFileProvider.md), which discovers [`LayoutCssFileAttribute`](./Serenity.Web/LayoutCssFileAttribute.md)s from the type source, filters them by the registered IFeatureToggles and an optional filter, and returns them ordered with duplicates removed. |
| static class [LayoutFileListHash](./Serenity.Web/LayoutFileListHash.md) | Computes a short hash of a list of layout files, used to tell the different file sets of the layout bundles apart, e.g. for users with different permissions. |
| static class [LayoutFilePermissions](./Serenity.Web/LayoutFilePermissions.md) | Helpers for the permissions of [`LayoutScriptFileAttribute`](./Serenity.Web/LayoutScriptFileAttribute.md) and [`LayoutCssFileAttribute`](./Serenity.Web/LayoutCssFileAttribute.md). As elsewhere, a null or empty permission is invalid and denies access, it does not mean public. |
| class [LayoutScriptBundleScript](./Serenity.Web/LayoutScriptBundleScript.md) | A predefined dynamic script bundle that concatenates the layout JS files declared with [`LayoutScriptFileAttribute`](./Serenity.Web/LayoutScriptFileAttribute.md). It is registered under [`ScriptName`](./Serenity.Web/LayoutScriptBundleScript/ScriptName.md) at startup, so it can be referenced from a bundle definition (e.g. `dynamic://Bundle.LayoutScriptFiles`) or rendered with `@Html.Script("dynamic://Bundle.LayoutScriptFiles")`. |
| class [LayoutScriptFileAttribute](./Serenity.Web/LayoutScriptFileAttribute.md) | Declares a JS file that should be included in the layout on every page, usually rendered with `@Html.LayoutScriptFiles()`. This is intended for dynamically loaded libraries that need their scripts to be available on all pages, without depending on a page specific entry point. The declared files are also exposed as a predefined dynamic bundle named [`ScriptName`](./Serenity.Web/LayoutScriptBundleScript/ScriptName.md), which can be referenced from a bundle definition (e.g. `dynamic://Bundle.LayoutScriptFiles`). Note that the predefined bundle is generated once and cached, so it does not follow feature toggles dynamically; use `@Html.LayoutScriptFiles()` for that. |
| class [LayoutScriptFileOptions](./Serenity.Web/LayoutScriptFileOptions.md) | Options for layout script files declared with [`LayoutScriptFileAttribute`](./Serenity.Web/LayoutScriptFileAttribute.md). |
| class [LayoutScriptFileProvider](./Serenity.Web/LayoutScriptFileProvider.md) | Default implementation of [`ILayoutScriptFileProvider`](./Serenity.Web/ILayoutScriptFileProvider.md), which discovers [`LayoutScriptFileAttribute`](./Serenity.Web/LayoutScriptFileAttribute.md)s from the type source, filters them by the registered IFeatureToggles and an optional filter, and returns them ordered with duplicates removed. |
| class [LazyLoadTypesAttribute](./Serenity.Web/LazyLoadTypesAttribute.md) | Declares the client side types implementing the `LazyLoadInclude` marker of corelib and the module that loads them, which is generated for a project that has such types. `Html.LazyTypes()` renders these for the default `Config.lazyTypeLoader`, which uses them to load a type when it is first requested from a type registry. |
| class [LocalTextDataScript](./Serenity.Web/LocalTextDataScript.md) | Local text data script to access local texts from an external app like mobile. |
| class [LocalTextPermissionFilter](./Serenity.Web/LocalTextPermissionFilter.md) | Default implementation of [`ILocalTextPermissionFilter`](./Serenity.Web/ILocalTextPermissionFilter.md), see [`Enabled`](./Serenity.Web/LocalTextPermissionOptions/Enabled.md) for the rules. |
| class [LocalTextPermissionModel](./Serenity.Web/LocalTextPermissionModel.md) | Which permissions local text keys require, as determined once by [`LocalTextPermissionFilter`](./Serenity.Web/LocalTextPermissionFilter.md). Permissions are referred to by their index in [`Permissions`](./Serenity.Web/LocalTextPermissionModel/Permissions.md), so that the access of a user can be represented as a boolean per permission. |
| class [LocalTextPermissionOptions](./Serenity.Web/LocalTextPermissionOptions.md) | Options for filtering the local texts sent to the client by the permissions of the current user. |
| class [LocalTextScript](./Serenity.Web/LocalTextScript.md) | Local text dynamic script. |
| abstract class [LookupScript](./Serenity.Web/LookupScript.md) | Dynamic script type for lookup scripts. |
| class [LookupScriptRegistration](./Serenity.Web/LookupScriptRegistration.md) | Contains helper methods for lookup script registration. |
| class [NodeScriptRunner](./Serenity.Web/NodeScriptRunner.md) | Executes the `script` entries defined in a `package.json` file, capturing any output written to stdio. |
| class [NuglifyMinifier](./Serenity.Web/NuglifyMinifier.md) | Default implementation of [`IScriptMinifier`](./Serenity.Web/IScriptMinifier.md) and [`ICssMinifier`](./Serenity.Web/ICssMinifier.md) using the Nuglify library. |
| class [PageAuthorizeAttribute](./Serenity.Web/PageAuthorizeAttribute.md) | Authorizes access to a controller action. Optionally checks the permission provided as the first argument. Use special permission key `?` to check for logged-in users, and `*` to allow anyone including anonymous access. |
| static class [PagerTexts](./Serenity.Web/PagerTexts.md) |  |
| class [PreCompressedFileProvider](./Serenity.Web/PreCompressedFileProvider.md) | A file provider that serves the pre-compressed (.br or .gz) variant of a file, which a publish creates, to the browsers that accept it |
| class [PreCompressedFileProviderOptions](./Serenity.Web/PreCompressedFileProviderOptions.md) | Options for the [`PreCompressedFileProvider`](./Serenity.Web/PreCompressedFileProvider.md). |
| class [PrefixedFileProvider](./Serenity.Web/PrefixedFileProvider.md) | A file provider that exposes the contents of another file provider under a path prefix, e.g. files of a package's wwwroot under "/Serenity.Corelib". |
| static class [PropertyGridTexts](./Serenity.Web/PropertyGridTexts.md) |  |
| class [PropertyItemsScriptOptions](./Serenity.Web/PropertyItemsScriptOptions.md) | Options for form and columns scripts permissions. |
| static class [QuickFilterBarTexts](./Serenity.Web/QuickFilterBarTexts.md) |  |
| static class [QuickSearchTexts](./Serenity.Web/QuickSearchTexts.md) |  |
| class [RecaptchaPropertyProcessor](./Serenity.Web/RecaptchaPropertyProcessor.md) | Property processor that passes the recaptcha site key to the client side. |
| static class [RecaptchaValidation](./Serenity.Web/RecaptchaValidation.md) | Recaptcha validation extensions. This was written for a very old version of Google Recaptcha and might not work properly. |
| class [RegisteredScripts](./Serenity.Web/RegisteredScripts.md) | A dynamic script type for registered scripts. |
| class [RowLookupScript&lt;TRow&gt;](./Serenity.Web/RowLookupScript-1.md) | Generic lookup script type for rows. For a row with a SharedLocalizationAttribute or a LocalizationRowAttribute whose `LocalizeListByDefault` is true, the localizable fields it selects are translated to the language of the user, like the list, so a lookup is generated and cached for each language. |
| class [ScriptBundleBuilder](./Serenity.Web/ScriptBundleBuilder.md) | Default implementation of [`IScriptBundleBuilder`](./Serenity.Web/IScriptBundleBuilder.md). |
| class [ScriptBundleManager](./Serenity.Web/ScriptBundleManager.md) | Default implementation of [`IScriptBundleManager`](./Serenity.Web/IScriptBundleManager.md). |
| class [ScriptBundlingOptions](./Serenity.Web/ScriptBundlingOptions.md) | Options for script bundling. |
| class [ScriptContent](./Serenity.Web/ScriptContent.md) | Default implementation of IScriptContent. |
| class [ScriptMinifyOptions](./Serenity.Web/ScriptMinifyOptions.md) | Set of options for script minifying. |
| class [ScriptMinifyResult](./Serenity.Web/ScriptMinifyResult.md) | Result returned from a script minifier. |
| static class [SelectEditorTexts](./Serenity.Web/SelectEditorTexts.md) |  |
| static class [SerenityStaticAssets](./Serenity.Web/SerenityStaticAssets.md) | Serves static assets of packages that don't use the static web assets SDK (e.g. Serenity.Corelib) while running from the build output. The build writes a manifest named "[ApplicationName].serenitystaticassets.json" next to the application assembly, which lists the asset folders (project wwwroot or package staticwebassets folders) and their base paths. A published application has these files under its wwwroot, and no manifest. |
| class [StaticAssetPatternFilter](./Serenity.Web/StaticAssetPatternFilter.md) | Decides which files of a static asset folder (e.g. a project's wwwroot) are served, using the same include / exclude patterns that are used to select the files to publish / pack, so that a file that would not be published is not served while running from the build output either. Patterns are relative to the asset folder (e.g. **/*.tmp), as in the manifest. When a folder is passed, patterns are MSBuild style and relative to the project folder instead (e.g. wwwroot\**, wwwroot\**\*.tmp, **\node_modules\**), and converted to be relative to the asset folder: patterns that start with the folder (wwwroot\) lose that prefix, patterns that start with **\ are kept, others can't match files under the folder and are ignored. |
| static class [TemplateHelper](./Serenity.Web/TemplateHelper.md) | Helper methods for CSHTML templating. |
| static class [UploadResponseHelper](./Serenity.Web/UploadResponseHelper.md) | Creates the response for a file read via `/upload/path`. It is shared by [`IUploadFileResponder`](./Serenity.Web/IUploadFileResponder.md) implementations so that all of them serve uploaded files with the same content type and security headers. |
| static class [VirtualPathUtility](./Serenity.Web/VirtualPathUtility.md) | Extension methods providing partial compatibility with the legacy `VirtualPathUtility`. |
| class [WebRootFileWatcher](./Serenity.Web/WebRootFileWatcher.md) | Default implementation of [`IWebRootFileWatcher`](./Serenity.Web/IWebRootFileWatcher.md). It reuses physical file providers rooted at `wwwroot` / `staticwebassets` so that watching multiple files in the same directory does not create a new provider each time. Watching is only done in development. |
| static class [WebTexts](./Serenity.Web/WebTexts.md) |  |
| class [WebTypeSource](./Serenity.Web/WebTypeSource.md) | Base type source for apps using the Serenity.Web assembly and its reference chain. |

## Serenity.Web.Middleware namespace

| public type | description |
| --- | --- |
| class [DynamicScriptMiddleware](./Serenity.Web.Middleware/DynamicScriptMiddleware.md) | Dynamic script middleware that handles `/DynJS.axd/` and `/DynamicData/` paths. |
| class [EsmAccessMiddleware](./Serenity.Web.Middleware/EsmAccessMiddleware.md) | Middleware that serves the files under `esm` folders only to users who may load them, see [`EsmAccessControlOptions`](./Serenity.Web/EsmAccessControlOptions.md). It must be placed before the static files middleware. Denied files get a 404 response, so that it does not tell whether the file exists. |

## Serenity.Web.Providers namespace

| public type | description |
| --- | --- |
| static class [SiteMembershipProvider](./Serenity.Web.Providers/SiteMembershipProvider.md) | Used to be a membership provider but now only contains a SHA512 helper. |