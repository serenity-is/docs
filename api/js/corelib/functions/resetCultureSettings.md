[@serenity-is/corelib](../README.md) / resetCultureSettings

# Function: resetCultureSettings()

> **resetCultureSettings**(): `void`

Defined in: [src/base/formatting.ts:141](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/formatting.ts#L141)

Resets [Culture](../variables/Culture.md) to its default values derived from [Invariant](../variables/Invariant.md).

## Returns

`void`

## Remarks

- Sets `dateOrder` to `"dmy"`, `dateFormat` to `"dd/MM/yyyy"`, the long date, month day and year month patterns to the matching day-first ones (`"dddd, d MMMM yyyy"`, `"d MMMM"`, `"MMMM yyyy"`), and installs a `stringCompare` based on `String.prototype.localeCompare` with `document.documentElement.lang` when available.
- If a `<script id="ScriptCulture">` JSON block exists, its properties override the defaults (with special handling for `DecimalSeparator` / `GroupSeparator`).
- Exports in `vite8-symbol-typeinfo-workaround.md` note that no `Symbol.typeInfo` side-effects occur here.
