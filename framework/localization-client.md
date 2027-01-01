# Localization and Text (Client-Side)

Serenity uses a global localization table to resolve localized strings on the client. Text keys are looked up in this table, which is populated from server-side localization scripts.

## The Localization Table

Localized strings are stored in a global table keyed by text keys (e.g. `"Dialogs.YesButton"`). The table is populated from server-side localization scripts and can be extended at runtime with `addLocalText`.

Keys are grouped by their first segment, e.g. `Dialogs.`, `Forms.`, `Db.`, `Site.`, or `Pages.` for the pages of feature
assemblies, and the server decides which of them a user receives, see [Text Key Roots and Packages](localization.md#text-key-roots-and-packages).

## Resolving Text

### localText

`localText(key, defaultText?)` returns the localized string for a key, falling back to `defaultText` or the key itself:

```ts
import { localText } from "@serenity-is/corelib";

localText("Dialogs.YesButton");          // "Yes" if registered, otherwise "Dialogs.YesButton"
localText("Missing.Key", "Fallback");    // "Fallback"
```

### text

`text` is an alias for `localText`:

```ts
import { text } from "@serenity-is/corelib";

text("Dialogs.YesButton");
```

### tryGetText

`tryGetText(key)` returns the localized string or `undefined` (unlike `localText`, it does not fall back to the key):

```ts
import { tryGetText } from "@serenity-is/corelib";

const value = tryGetText("Some.Key"); // string | undefined
```

## Adding Text at Runtime

`addLocalText` adds entries to the localization table:

```ts
import { addLocalText } from "@serenity-is/corelib";

// Single entry
addLocalText("Db.Northwind.CustomerName", "Customer Name");

// Nested object (flattened with dots)
addLocalText({ Customer: { Name: "Name" } }, "Db.Northwind.");
// registers "Db.Northwind.Customer.Name"
```

## Text Proxies

Generated text classes (in the module barrels or `ServerTypes/Texts.ts`) use `proxyTexts` to provide strongly-typed access to text keys. For example:

```ts
import { UserPermissionDialogTexts } from "../../ServerTypes/Administration";

UserPermissionDialogTexts.DialogTitle; // resolves the text key
```

The proxy supports `.asKey()` (returns the key) and `.asTry()` (returns `undefined` when missing).

The type of a generated text class is an object literal on its constant, not a `namespace texts` of the file:

```ts
export const UserPermissionDialogTexts: {
    asKey(): typeof UserPermissionDialogTexts;
    asTry(): typeof UserPermissionDialogTexts;
    readonly DialogTitle: string;
    // ...
} = /*#__PURE__*/ proxyTexts({}, 'Site.UserPermissionDialog.', {}) as any;
```

- `asKey()` and `asTry()` of a branch return the type of that branch, e.g. `typeof UserPermissionDialogTexts` for the root,
  so `UserPermissionDialogTexts.asKey()` is typed as the constant itself.
- The leaf texts are `readonly` properties, and a text whose name is a JavaScript keyword, which was left out before, is a
  member now.
- Nothing else changed: the exports, their members and their runtime behavior are the same. What is gone is the `namespace`
  that a declaration bundler had to rename in every file but one of a package, whose bundled `index.d.ts` was full of
  `texts2`, `texts31` and so on.

> **Breaking change:** code that used the namespace type of a generated file, e.g. a parameter typed
> `texts.Site.UserPermissionDialog`, needs the type of the constant instead, e.g. `typeof UserPermissionDialogTexts` or
> `typeof UserPermissionDialogTexts.DialogTitle`.

### Where the Generated Texts Live

The server typings generator writes one file per `[NestedLocalTexts]` class, in the folder of its namespace (e.g.
`Administration/UserDialogTexts.ts`, re-exported by the module barrel), or to `ServerTypes/Texts/<Name>.ts` for the root
namespace, and a `<Module>DbTexts` file for the `Db.<Module>.` keys that no class covers. This lets the bundler put each set
of texts into the chunk of the pages that use it, instead of the whole texts tree into the chunk of any page that imports
`ServerTypes/Texts` (e.g. the login page).

The `ServerTypings:TextsMode` option of `sergen.json` decides what `ServerTypes/Texts.ts` contains: `Compat` (the default) keeps
it re-exporting everything, while `Remaining` generates it only for a `Texts` class, with the keys that no other file covers.
The `defaults@10.8.0` package of the templates selects `Remaining`, so import the texts from the module barrels or from
`ServerTypes/Texts/<Name>` rather than from `ServerTypes/Texts` when you upgrade.

> **Breaking change:** with `Remaining`, the texts that used to be re-exported by `ServerTypes/Texts` may now live in another
> generated file. The module barrels re-export them, so an import from a module barrel keeps working.

## Shared Button Texts

The labels of the buttons that many pages and dialogs have are shared texts, translated once, under
`Controls.Buttons.`: `ButtonTexts` of corelib, and the class of the same name of `Serenity.Web` on the server.

```tsx
<button type="button" class="btn btn-primary" onClick={() => this.save()}>{ButtonTexts.Save}</button>
```

They are `Clear`, `ClearFilters`, `Close`, `CopyLink`, `Delete`, `Discard` (*Discard changes*), `Edit`, `ExportCsv`,
`MoreActions`, `Open`, `Refresh`, `Retry` and `Save`. A page uses its own text only when it means something else, e.g. a
*Delete…* that asks first. The OK, Cancel, Yes and No buttons of the dialogs are `DialogTexts`.

## Formatting Dates and Numbers

The formats come from the culture of the request. Date pickers start the week with `Culture.firstDayOfWeek`, and decimal
editors use `Culture.groupSeparator` between the thousands, e.g. a space for French.

In StartSharp, each user can also choose the format of dates and numbers apart from the language, see
[Date and Number Formats](../startsharp/features/translations-languages.md#date-and-number-formats).

The server sends the names of the months and the days (`monthNames`, `shortMonthNames`, `dayNames`, `shortDayNames`,
`minimizedDayNames`), the AM / PM designators, the time separator and the first day of the week of its current culture in
`ScriptCulture`. `formatDate` therefore writes localized names for `MMM`, `MMMM`, `ddd` and `dddd` instead of the English
ones, and `Culture.firstDayOfWeek` is the one of the culture (e.g. the *This Week* range of a date range editor starts on
Monday where the week does).

For languages whose month names take another form next to a day number, e.g. Polish "17 listopada", the genitive names are
sent too (`monthGenitiveNames`, `shortMonthGenitiveNames`, only when they differ), and `formatDate` uses them when its format
has a day number (`d` or `dd`), as .NET does.

The short date and date time formats (`d`, `g`, `G`, `t`) only follow the order of the day, month and year of the culture,
with numbers. For the forms with words, whose order differs by language, the server also sends the long date, month day
and year month patterns of the culture (`longDateFormat`, `monthDayFormat`, `yearMonthFormat`), which the `D`, `M` and `Y`
formats use, like .NET:

```ts
formatDate(date, "D"); // "Tuesday, December 8, 2026" in en-US, "8 Aralık 2026 Salı" in tr-TR
formatDate(date, "M"); // "December 8", "8 Aralık"
formatDate(date, "Y"); // "December 2026", "Aralık 2026"
```

Prefer these to `toLocaleDateString()` and `Intl.DateTimeFormat`, which use the language of the browser unless they are
given one, and do not follow the culture of the application. A page without a `ScriptCulture`, or a locale that does not
define one of these patterns, falls back to the day-first English ones, e.g. "Tuesday, 8 December 2026". As in .NET, a
single `M` is the month and day, so use `%M` for the month number alone.

## Localization in Widgets

Widgets and grids use localized text for titles, buttons, and messages. For example, `EntityGrid` resolves its title from the entity's plural display name:

```ts
protected getDisplayName(): string {
    return localText(this.getLocalTextDbPrefix() + 'EntityPlural', this.getEntityType());
}
```

## See Also

- [localText (API reference)](../api/js/corelib/functions/localText.md) — resolve a localized string.
- [tryGetText (API reference)](../api/js/corelib/functions/tryGetText.md) — resolve without key fallback.
- [addLocalText (API reference)](../api/js/corelib/functions/addLocalText.md) — add text at runtime.
- [proxyTexts (API reference)](../api/js/corelib/functions/proxyTexts.md) — text proxies.
- [Localization](../framework/localization.md) — server-side localization.
- [Frontend Framework Overview](ui/readme.md) — the three client-side packages and how they fit together.