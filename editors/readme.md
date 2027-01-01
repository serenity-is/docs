# Editors

Editors are the input widgets used in Serenity forms. They are created by the `PropertyGrid` based on the editor type specified in the form metadata (via editor attributes on the server side), and they implement standard value interfaces so the form can read and write their values.

## The EditorWidget Base

Most editors derive from `EditorWidget`, which extends `Widget` and adds editor-specific props and read-only handling:

```ts
type EditorProps<T> = WidgetProps<T> & {
    initialValue?: any;
    maxLength?: number;
    name?: string;
    placeholder?: string;
    required?: boolean;
    readOnly?: boolean;
}
```

`EditorWidget` provides a `readOnly` property that sets/gets the read-only state of the editor's element.

## Value Interfaces

Editors implement value interfaces that let the form (and other code) interact with them generically:

| Interface | Purpose |
| --- | --- |
| `IStringValue` | `get_value()` / `set_value()` for string editors. |
| `IDoubleValue` | `get_value()` / `set_value()` for numeric editors. |
| `IBooleanValue` | `get_value()` / `set_value()` for boolean editors. |
| `IGetEditValue` | `getEditValue(property, target)` — writes the editor value into a target object. |
| `ISetEditValue` | `setEditValue(source, property)` — populates the editor from a source object. |
| `IReadOnly` | Marks a widget as supporting read-only state. |
| `IValidateRequired` | Marks an editor that participates in required validation. |

The `PropertyGrid` uses these interfaces to load entity values into editors and to collect edited values back into the entity.

## Editors by Task

### Text Editors

| Editor | Description |
| --- | --- |
| [StringEditor](../api/js/corelib/classes/StringEditor.md) | Single-line text input. |
| [TextAreaEditor](../api/js/corelib/classes/TextAreaEditor.md) | Multi-line text area. |
| [EmailEditor](../api/js/corelib/classes/EmailEditor.md) | Email input with validation. |
| [EmailAddressEditor](../api/js/corelib/classes/EmailAddressEditor.md) | Email address input. |
| [PasswordEditor](../api/js/corelib/classes/PasswordEditor.md) | Password input. |
| [URLEditor](../api/js/corelib/classes/URLEditor.md) | URL input. |
| [MaskedEditor](../api/js/corelib/classes/MaskedEditor.md) | Masked input. |

### Numeric Editors

| Editor | Description |
| --- | --- |
| [IntegerEditor](../api/js/corelib/classes/IntegerEditor.md) | Integer input. |
| [Int64Editor](../api/js/corelib/classes/Int64Editor.md) | Int64/long input, preserving values beyond `Number.MAX_SAFE_INTEGER` as `bigint` or strings. |
| [DecimalEditor](../api/js/corelib/classes/DecimalEditor.md) | Decimal input. |
| [AutoNumeric](../api/js/corelib/classes/AutoNumeric.md) | Numeric input with formatting. |

A number outside `minValue` and `maxValue` stays in the input, and the user sees a message. A record can still be saved if it already had such
a number and the user doesn't change it.

`DecimalEditor` has as many decimals as its limits, e.g. one for `99.9`. If the limits are whole numbers, it uses the scale of the field, or
two decimals if there is no field. Set `Decimals` to choose them yourself.

### Date and Time Editors

| Editor | Description |
| --- | --- |
| [DateEditor](../api/js/corelib/classes/DateEditor.md) | Date picker. |
| [DateTimeEditor](../api/js/corelib/classes/DateTimeEditor.md) | Date-time picker. |
| [DateYearEditor](../api/js/corelib/classes/DateYearEditor.md) | Year picker. |
| [TimeEditor](../api/js/corelib/classes/TimeEditor.md) | Time picker. |

Users can type a date in short, e.g. `050624`, `5/6/24` or `5/6/24 9:30`, and `5/6` for the current year. A text that isn't a date stays in the
input with a message. In `DateTimeEditor`, a `minValue` or `maxValue` without a time counts for the whole day.

With `useUtc: true`, `DateTimeEditor` also sends a value set through `valueAsDate` with its UTC offset. The server
reads such a value as UTC, so it gets the date that was set, not that date shifted by the offset of the browser.

### Selection Editors

| Editor | Description |
| --- | --- |
| [SelectEditor](../api/js/corelib/classes/SelectEditor.md) | Dropdown from a static list; `setItems(items)` replaces the items at runtime, keeping the value only while it is one of the new items. |
| [EnumEditor](../api/js/corelib/classes/EnumEditor.md) | Dropdown from an enum or a `StringEnum`; the `flags` option stores the OR of the selected members. |
| [ComboboxEditor](../api/js/corelib/classes/ComboboxEditor.md) | Combobox with search, the base of the select, enum, lookup and service lookup editors. |
| [RadioButtonEditor](../api/js/corelib/classes/RadioButtonEditor.md) | Radio button group; `segmented: true` renders joined buttons for the same value. |
| [BooleanEditor](../api/js/corelib/classes/BooleanEditor.md) | Checkbox; the `labelPosition` option places the caption after it (`start`, `end`, `endAligned`), and `switch` shows a switch instead. |
| [CheckTreeEditor](../api/js/corelib/classes/CheckTreeEditor.md) | Checkbox tree. |

### Segmented Controls

For a standalone choice outside a form, corelib exports `Segmented`, a radio group styled as joined buttons:

```ts
import { Segmented } from "@serenity-is/corelib";

const control = Segmented({
    name: "status", label: "Status", value: "all",
    items: [
        { value: "all", text: "All" },
        { value: "open", text: "Open", count: 3, countColor: "danger" }
    ],
    onChange: value => filterByStatus(value)
});
```

Items also accept an icon, hint and disabled state. `SegmentedOption` and `setSegmentedCount` are available for code
building or updating individual items. The PageKit version remains as a small variant. A form can use
`RadioButtonEditor` with `segmented: true`; a toolbar has a [segmented button](../grids/toolbar.md#button-types-and-appearance).

### Combobox Options

The combobox based editors (select, enum, lookup and service lookup) share the options of
[ComboboxCommonOptions](../api/js/corelib/interfaces/ComboboxCommonOptions.md):

| Option | Meaning |
| --- | --- |
| `checkList` | Shows a multiple editor as a checklist instead of one choice per selected item: the results get check boxes, the first item selects all the shown results (or clears them, see `selectAll`), and the selection is a summary (`maxSummaryItems`). Implies `multiple`, see [Forms & Editors](../framework/forms-editors.md#checklists). |
| `placeholderIcon` | The icon shown when nothing is selected. |
| `autoComplete` | Lets the user enter a value that is not one of the items, e.g. a free text on a `SelectEditor`. Any combobox editor takes it; before 10.9.0 only the in-place add options declared it. |
| `textKeyField` | The field of an item that holds its local text key (or `"text"` when the text is its key), so the editor localizes it. |
| `cssClassField` | The field of an item that holds its CSS class, e.g. `text-danger`. |
| `dropdownAutoWidth` | Sizes the dropdown to its widest item, up to a `max-width` from the styles, instead of the control. On by default for a checklist, and for the comboboxes that quick filters create, so long results are not clipped. |
| `maxSummaryItems` | How many of the selected items the summary of a checklist names: `-1` names them all with the count after them, a positive number names that many and counts the rest (`A, B, C +2`), and `0` shows only the count (`4 selected`). |
| `keepUnlistedValues` | Keeps a value that is not one of the items, see [Values That Are Not in the List](#values-that-are-not-in-the-list). |
| `itemFilter` | Narrows the items an editor with in-place items offers, e.g. by the value of another field (`editor.itemFilter = item => ...`). The current value keeps showing even when it does not pass, and it does not apply to editors that search on the server. |

The defaults for a whole application are in `ComboboxEditor.defaults` (`emptyItemText`, `maxSummaryItems`, ...), which can be
set once in its script initialization. The empty item of an editor no longer has a text by default, so a select shows only its
placeholder icon unless the editor or the defaults give it a text.

### Values That Are Not in the List

A record may have a value that is not one of the items of its editor, e.g. a product that is not active anymore. By default, the editor clears
it when the dialog loads the record. This counts as an unsaved change, and saving then stores an empty field.

The editor can keep the value instead. It shows the value as it is, with an exclamation icon that tells it is not in the list:

```ts
ComboboxEditor.defaults.keepUnlistedValues = true;
```

New StartSharp projects have this line in `script-init/comboboxeditor-init.ts`. To turn it on or off for one field, set `KeepUnlistedValues` on
its lookup, service lookup or enum editor attribute:

```cs
[LookupEditor(typeof(ProductRow), KeepUnlistedValues = true)]
public int? ProductID { get; set; }
```

There is no selected item for such a value, so check for that in code that reads `selectedItem`.

The editor still clears the value when its cascade or filter value changes. Quick filters and dashboard filters never keep such values.

### Lookup Editors

| Editor | Description |
| --- | --- |
| [LookupEditor](../api/js/corelib/classes/LookupEditor.md) | Dropdown from a lookup script. |
| [ServiceLookupEditor](../api/js/corelib/classes/ServiceLookupEditor.md) | Dropdown from a service lookup. |
| [CheckLookupEditor](../api/js/corelib/classes/CheckLookupEditor.md) | Checkbox list from a lookup. |

See [Lookup Editors](lookup-editors.md) for details.

### File Editors

The upload editors have no toolbar by default. While they have no file, they show a drop box that says "Drop a file here or
click to choose" ("Drop files here or click to choose" for the multiple ones), which opens the file chooser when clicked and is highlighted while
files are dragged over it (see [Uploads](../services/upload.md)).

| Editor | Description |
| --- | --- |
| [FileUploadEditor](../api/js/corelib/classes/FileUploadEditor.md) | Single file upload. |
| [MultipleFileUploadEditor](../api/js/corelib/classes/MultipleFileUploadEditor.md) | Multiple file upload. |
| [ImageUploadEditor](../api/js/corelib/classes/ImageUploadEditor.md) | Single image upload. |
| [MultipleImageUploadEditor](../api/js/corelib/classes/MultipleImageUploadEditor.md) | Multiple image upload. |

- Without the toolbar, a file editor shows a menu on the corner of each of its files to replace or remove it, and a multiple
  one a tile after its files that adds more. Replacing a file keeps its place in the list; the chooser of a replacement is a
  separate file input, so a cancelled one does not replace the file that is added next, and the file is kept when it can't be
  replaced (the editor is read-only, the file is removed, or the new file is not valid). A subclass can override
  `renderFileMenu(index)`, or call `replaceFile(index)` and `removeFile(index)` of `MultipleFileUploadEditor`.
- Custom styles that target the delete link of these editors should use `.file-remove`, the item of the menu, except for the
  editors with their toolbar, which still have the `a.delete` link.
- The `toolbar` option brings back the toolbar with the select file and delete buttons, for one editor, or for all of them
  with `FileUploadEditor.defaults.toolbar` and `MultipleFileUploadEditor.defaults.toolbar`. It is also kept for an editor
  whose `getToolButtons` adds buttons of its own. Override `useToolbar` to decide it in code.
- `dropHint` and `dropHintDetail` change the text of the drop box, as a text or a local text key, and add a line under it.
- The editors ignore files dropped or pasted while they are read-only, and a file that finishes uploading after they became
  read-only. They raise the change event when a file is uploaded, removed, replaced or deleted, so a form that tracks unsaved
  changes notices it; setting the value in code does not raise it.
- A required file field is validated: the editors keep a hidden input in their element, which the form validation checks.

### Rich Text Editors

| Editor | Description |
| --- | --- |
| [HtmlContentEditor](../api/js/corelib/classes/HtmlContentEditor.md) | Rich HTML editor. |
| [HtmlNoteContentEditor](../api/js/corelib/classes/HtmlNoteContentEditor.md) | Rich HTML editor for notes. |
| [HtmlReportContentEditor](../api/js/corelib/classes/HtmlReportContentEditor.md) | Rich HTML editor for reports. |

With Tiptap, the toolbar of `HtmlContentEditor` has buttons for links and for bullet and numbered lists. The link
button adds a link, changes the link at the cursor, or removes it. A typed address like `serenity.is` or
`someone@example.com` becomes a web or mail link. Invalid addresses, e.g. a `javascript:` URL, are refused. A
click on a link no longer opens it while editing; in a read-only editor, links still open.

Return `link: true` or `listOptions: true` from `getTiptapToolbarHidden()` in a subclass to hide these buttons:

```ts
protected override getTiptapToolbarHidden(editor: any) {
    return { link: true, listOptions: true };
}
```

The editor returns the value that was set, not the HTML the rich text editor made of it, until the content is
edited. Opening a form therefore does not mark it changed when nothing was edited. Clicking into the editor also no
longer adds an empty paragraph after a list or a table to its value. A text that only has an image or a horizontal
rule counts as content, so a required field does not reject it as empty.

> Tiptap keeps only the parts of a text that its extensions know. If you switch from CKEditor, tables, text colors, font sizes and centered
> `div` elements of your existing texts are removed as soon as a user changes such a text. Keep CKEditor for the fields that need them, or
> add the extensions to your own Tiptap module.

### Showing HTML Written by Users

Use [`sanitizeHtmlToFragment`](../api/js/corelib/functions/sanitizeHtmlToFragment.md) from corelib to show HTML
written by users, e.g. in a formatter or in JSX,
instead of setting it as `innerHTML`:

```tsx
<div>{sanitizeHtmlToFragment(html)}</div>
```

It sanitizes the HTML and returns a fragment you can append. Inline styles are set by script, so text alignment also
works under a content security policy that blocks inline styles, without an error in the console for each style.
Only styles for formatted text are kept, e.g. colors, alignment and fonts. Layout styles like `position` are
dropped, so content cannot cover the page. Content of `style` elements is removed, and links that open in another window (with a `target`) get
`rel="noopener noreferrer"`. `form` elements are replaced with their content.

Classes are kept, so set `contain: paint` in the CSS of the element that shows the HTML. A class of the page, e.g. `position-fixed`,
then can't put the content over the rest of the page.

`StaticTextBlock` and `PromptDialog` show their HTML with this function. Put layout styles for them in CSS classes
instead of a `style` attribute.

### Other Editors

| Editor | Description |
| --- | --- |
| [Recaptcha](../api/js/corelib/classes/Recaptcha.md) | reCAPTCHA widget. |
| [CascadedWidgetLink](../api/js/corelib/classes/CascadedWidgetLink.md) | Links a parent editor to a child editor (cascading). |

> `ColorEditor` (with a `ColorPickerPanel` popover), `DateRangeEditor` (with predefined ranges), `IconEditor` and
> `TimeZoneEditor` are part of StartSharp's pro extensions, not of corelib.

### Typing a Date Range (StartSharp)

`DateRangeEditor` picks a range from a calendar, with ranges such as *Last 30 Days* next to it, and a range can be typed too:

| Typed | Range |
| --- | --- |
| `Last Month`, `lm`, `tq`, `ty`, `last 14 days`, `l6m` | A range that follows the current date, saved by its name. |
| `2025` | The days of the year. |
| `Q2 2025`, `2025-Q2` | The days of the quarter. |
| `2025-05`, `05/2025`, `May 2025`, `Oct. 2025`, `2025 October` | The days of the month, its name in the language of the user or in English. |
| `2024 - 2025`, `Jan 2025 - Mar 2025` | From the first day of one to the last day of the other, also when typed the other way around. |
| `2025-01-05 - 2025-01-10`, `2025-01-05 -` | Two dates, in the format of the culture or as `yyyy-MM-dd`, or an open end. |

A year, a quarter or a month is read once into its dates, which the editor then shows and saves, so it stays the same days. A filter
that a grid saved with two date editors before, as dates and times, loads as the days they are in the time zone of the browser.
Only the whole text is read as a period, so `foo 2025` is not a date range. A form with such a text shows a message and isn't saved.

A range that is picked from the list keeps its name. For days that are picked in the calendar, the editor uses the name of a range
that has the same days, if there is one.

In your code, `parseDatePeriod(text)` reads a typed year, quarter or month. It returns its first and last day, or
`null` when the text is none of those.

For a date and time field, use `DateRangeEditor.dateTimeQuickFilter(field, title, useUtc)` to make a quick filter
that edits a range of days in this editor. With `useUtc`, the days go to the server in UTC, for a field stored in
UTC.

### Choosing an Icon or a Permission (StartSharp)

`[IconEditor]` lists the icons that the style sheets of the page have, with the icons themselves. It saves the classes, e.g. `fa fa-users`. Classes that are not in
the list can be typed too.

`[PermissionKeyEditor]` lists the permissions and the roles, for records whose permission is chosen by the users. The list comes from an action of
your own endpoint, so you decide who can see it:

```cs
[DisplayText("Permission"), Size(100), PermissionKeyEditor(typeof(MyEndpoint))]
public partial string? Permission { get; set; }
```

```cs
[HttpPost, ServiceAuthorize("MyModule:Management"), ListRequestCapabilities(ListRequestCapabilities.SourceAdapter)]
public ListResponse<PermissionKeyItem> ListPermissions(ListRequest request,
    [FromServices] IListRequestSourceAdapter<PermissionKeyItem> sourceAdapter,
    [FromServices] IPermissionKeyLister permissionKeyLister)
{
    return PermissionKeyItem.List(request, sourceAdapter, permissionKeyLister);
}
```

Use `PermissionKeyItem.ListWithSpecialKeys` to also offer *logged-in users*, *public* and *nobody*.

### Choosing a Time Zone (StartSharp)

`[TimeZoneEditor]` saves a time zone by its IANA ID, e.g. `Europe/Istanbul`. It is a text input whose known time
zones the browser suggests while typing, so a Windows ID like `Turkey Standard Time` can be entered too. The
`placeholder` option shows what an empty value means.

The browser doesn't know all of the IDs, so add `[ValidateTimeZone]` to the property too. It checks on the server, when the
value is saved, whether there is such a time zone.

## How Editors Are Selected

On the server side, a form property specifies its editor via an editor attribute:

```cs
[LookupEditor(typeof(CustomerRow))]
public string CustomerID { get; set; }
```

The attribute sets the editor type key (e.g. `"Lookup"`) and editor options. The generated `PropertyItem` carries this to the client, where the `PropertyGrid` looks up the editor type in the `EditorTypeRegistry` and creates it with the given options.

## Custom Editors

To create a custom editor, extend `Widget` (or `EditorWidget`), implement the value interfaces you need, and register it with `registerEditor`:

```ts
export class MyEditor extends Widget<MyEditorOptions> {
    static override [Symbol.typeInfo] = this.registerEditor("MyApp.MyEditor", [IGetEditValue, ISetEditValue]);
    // ...
}
```

See [Custom Editors](custom-editors.md) for details.

## See Also

- [EditorWidget (API reference)](../api/js/corelib/classes/EditorWidget.md) — the editor base class.
- [IStringValue](../api/js/corelib/classes/IStringValue.md), [IDoubleValue](../api/js/corelib/classes/IDoubleValue.md), [IBooleanValue](../api/js/corelib/classes/IBooleanValue.md) — value interfaces.
- [IGetEditValue](../api/js/corelib/classes/IGetEditValue.md), [ISetEditValue](../api/js/corelib/classes/ISetEditValue.md) — edit value interfaces.
- [Lookup Editors](lookup-editors.md) — lookup and service lookup editors.
- [PropertyGrid and Forms](propertygrid.md) — how forms are built from metadata.
- [Custom Editors](custom-editors.md) — creating custom editors.
- [Type Registration](../framework/ui/type-registration.md) — registering editor types.
- [Frontend Framework Overview](../framework/ui/readme.md) — the three client-side packages and how they fit together.