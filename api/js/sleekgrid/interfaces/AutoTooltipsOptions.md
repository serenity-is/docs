[@serenity-is/sleekgrid](../README.md) / AutoTooltipsOptions

# Interface: AutoTooltipsOptions

Defined in: [src/plugins/autotooltips.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/autotooltips.ts)

Options for [AutoTooltips](../classes/AutoTooltips.md).

## Properties

### enableForCells?

> `optional` **enableForCells**: `boolean`

Auto-assign tooltips for body cells when text overflows. Defaults to `true`.

***

### enableForHeaderCells?

> `optional` **enableForHeaderCells**: `boolean`

Auto-assign tooltips for header cells when text overflows. Defaults to `false`.

***

### maxToolTipLength?

> `optional` **maxToolTipLength**: `number`

Maximum tooltip length before truncation with `"..."`; `null` means no limit.

***

### replaceExisting?

> `optional` **replaceExisting**: `boolean`

When `true`, overwrites existing `title` attributes.
