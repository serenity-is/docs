# Frontend Troubleshooting

This page covers common client-side issues in Serene/StartSharp applications and how to fix them.

## Type Registration Failures

### "The editor class 'X' was not found"

This error appears when the `EditorTypeRegistry` cannot find an editor type by its key. The error message itself suggests the fix:

```
The editor class "MyProject.MyModule.MyEditor" was not found.

Ensure that the editor type includes a line similar to the following (using the correct full name):
static [Symbol.typeInfo] = this.registerEditor("MyProject.MyModule.MyEditor");

Also, side-effect import this editor class from the current page.ts, grid.ts, or dialog.ts file. For example:
import "./path/to/MyEditor.ts";

After applying the fixes, build the project by running "npm run build" from the project folder.
```

Common causes:

- The editor is not registered with `registerEditor` (or `formatterTypeInfo` for formatters).
- The editor module is not **side-effect imported** — the class must be imported somewhere so its `static { registerType(this) }` block runs.
- The type name doesn't match the key used in the form/column metadata.

### "The element already has widget 'X'!"

Only one widget of the same class can be attached to an element. If you create a second widget of the same class on the same element, this error is thrown. Use a different element, or destroy the existing widget first.

## Missing Grid Refreshes

If a grid doesn't refresh after a dialog saves:

- The dialog must notify the grid via `SubDialogHelper.bindToDataChange` (EntityGrid does this automatically).
- Check that the dialog's `onSaveSuccess` runs and that the grid's `subDialogDataChange()` is called.
- If you open a dialog manually, bind it to the grid yourself:

```ts
SubDialogHelper.bindToDataChange(dialog, this, () => {
    this.refresh();
});
```

## Widget Is Not Initialized Yet

A widget that defers its initialization (see [Deferred Initialization](../widgets/deferred_initialization.md)) has no form,
columns or elements of its own until it is initialized, so the code that reads them in a constructor, or in a callback
that runs before it, meets one of these:

- Reading an editor of the form throws `MyApp.CustomerDialog is not initialized yet, so it has no 'Name' editor. Use it in
deferredInit(), after "await super.deferredInit()", or after "await widget.initAsync()" in the code that creates the
widget.` This needs a form created with the widget (`new CustomerForm(this)`); a form that finds its fields by an id
prefix throws the usual error about a field that is not in the form.
- `this.byId("Some")` returns an empty result, and an event bound to it never fires. In development (see
`ErrorHandling.isDevelopmentMode`), `byId` and `findById` warn in the console that the initialization has not started.
- A hand-written event that is wired in the constructor to an element the widget creates later does nothing, e.g.
`this.byId("Save").on("click", ...)`.

Move the code to `deferredInit()`, after `await super.deferredInit()`, or after `await widget.initAsync()` in the code that
creates the widget. A class whose constructor has to do it, e.g. one that is created before its form can load, has
`Attributes.deferInit(false)`.

The same applies to the elements of a panel that loads its form asynchronously, e.g. a membership page: its panel is not
initialized when its constructor returns.

## Binding Issues

### Editor value not loading/saving

- The editor must implement the value interfaces the form expects (`IGetEditValue`/`ISetEditValue`, or `IStringValue`/`IDoubleValue`/`IBooleanValue`).
- Check that the editor is registered with the correct interfaces:

```ts
static override[Symbol.typeInfo] = this.registerEditor("MyApp.MyEditor", [IGetEditValue, ISetEditValue]);
```

- For custom editors, verify `get_value`/`set_value` (or `getEditValue`/`setEditValue`) are implemented correctly.

## Signal Updates Not Reflecting

If a signal-driven DOM update doesn't appear:

- Make sure the signal is actually being read inside the JSX (e.g. `{count}` or `class={sig}`), not just assigned once.
- Check that the signal is being mutated via `.value = ...`, not reassigned.
- If the element was removed and re-added, the signal subscription may have been disposed — re-render the element.

## Validation Not Working

- Validation rules are attached with `addValidationRule` and run on form submit.
- A rule returns `null`/empty for valid, a string for invalid.
- If a field isn't validated, check that it has a `name` attribute and is inside the form.
- Rules the server declared for a field (`PropertyItem.validationRules`) are attached by the `PropertyGrid` through the
  `ValidationRuleTypeRegistry`, and skipped for read-only and hidden fields — if a field's server rule isn't applied, make
  sure the rule class is registered by its type key (`static override [Symbol.typeInfo] = this.registerRule("MyApp.")`) and,
  for a rule implementing `LazyLoadInclude`, that the layout head includes `@Html.LazyTypes()`.
- A lazily loaded editor can't save its value until its widget exists: wait for `PropertyGrid.getEditorsLoading()` before
  saving.
- A field hidden by a `visibleWhen` condition is not validated (and is not required) — see
  [Conditional Fields](../editors/propertygrid.md#conditional-fields).
- If code that looks up a field's editor finds a select2 container instead, it is targeting the container, which now carries
  `editor-like` rather than `editor`.

## Service Errors

### "NotAuthorized" / session expired

- The user's session expired. Configure `Config.notLoggedInHandler` to redirect to login:

```ts
Config.notLoggedInHandler = () => window.location.href = "/Account/Login";
```

### Service call fails with a validation error

- The server returned a `ServiceError`. Handle it with `try/catch` or `onError`:

```ts
try {
    await MyService.Save(request);
}
catch (e) {
    notifyError(e.Message);
}
```

### "TooManyRequests" on an account action

The account rate limiter rejected the request (HTTP 429) because too many POST requests came from the same IP address to
login, forgot/reset password, sign up or elevate. The page shows the localized `Validation.TooManyRequests` message, and the
response has a `Retry-After` header. Raise `AccountRateLimit:PermitLimit` or `WindowSeconds`, or turn a path off with
`PermitLimit: 0`, see [Account Rate Limiting](../framework/security.md#account-rate-limiting).

## Scripts and Modules Not Loading

### A form or grid is empty, with an access denied error

Form and columns scripts can require a permission, so the client does not receive the metadata of the ones the user cannot
open. A form that anonymous users need must declare `Permission = "*"`, and one that any logged-in user needs `"?"`; otherwise
the script follows the `ReadPermission` of its `[BasedOnRow]` row when `PropertyItemsScripts:PublicByDefault` is `false` (the
templates set it). A script the user cannot access is left out of the form/columns bundle, and reading it directly is denied.
See [Property item scripts](../framework/dynamic-scripts/readme.md#property-item-scripts-in-detail).

### A page module returns 404

With the ESM access control on, the modules under the `esm` folders are served only to users allowed to load an entry point
(e.g. a page) that imports them. A 404 means the user lacks the permission of the page that reaches the module, or the
module is not in the `build.esm-manifest` (e.g. the build did not run tsbuild, or the file is not imported by any entry point).
A page that loads the modules of another page (e.g. to open its dialog) also needs the permission of that module for the
user. See [ESM Access Control](../framework/static-assets.md#esm-access-control).

### Texts are missing from a page

When `LocalTextPermissions:Enabled` is on, the client receives only the texts the current user may see: row texts follow the
`ReadPermission` of the row, form and columns texts the permission of their script, enum texts the permission of the enum, and
`Permission.` texts `PermissionTextsPermission`. A text that is missing for a user who should see it can be opted out with
`AlwaysInclude`, or protected differently with `Restrict`, see
[Filtering Local Texts by Permission](../framework/localization.md#filtering-local-texts-by-permission).

## Upload Editors

### There is no select or delete button on a file field

Since 10.9.0 the upload editors have no toolbar by default: while the field is empty they show a drop box that opens the file
chooser when clicked, and a single file editor with a file shows a menu on the corner of the file to replace or remove it. Do
not look for the old buttons; to bring the toolbar back, set the `toolbar` option of the editor (or of the field,
`[ImageUploadEditor(Toolbar = true)]`), or set `FileUploadEditor.defaults.toolbar` /
`MultipleFileUploadEditor.defaults.toolbar` in a script init file for all of them. See
[Editors](../editors/readme.md#file-editors).

### A file dropped on a read-only editor is ignored

The editors check their read-only state when a file is dropped or pasted, and also ignore a file that finishes uploading
after they became read-only, so that a disabled editor can't change its value.

## See Also

- [Frontend Patterns Cookbook](frontend-patterns-cookbook.md) — complete working examples.
- [Type Registration](../framework/ui/type-registration.md) — registering types.
- [Data Binding](../framework/data-binding.md) — binding and change events.
- [Signals and Reactivity](../framework/ui/signals.md) — reactive updates.
- [Custom Editors](../editors/custom-editors.md) — validation and custom editors.
- [Type-Safe Service Calls](../framework/service-calls.md) — service errors.
- [Frontend Framework Overview](../framework/ui/readme.md) — the three client-side packages and how they fit together.