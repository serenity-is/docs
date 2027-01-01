[@serenity-is/corelib](../README.md) / TimeEditorOptions

# Interface: TimeEditorOptions

Defined in: [src/ui/editors/timeeditor.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts)

Options for the [TimeEditor](../classes/TimeEditor.md).

## Extends

- [`TimeEditorBaseOptions`](TimeEditorBaseOptions.md)

## Properties

### endHour?

> `optional` **endHour**: `any`

Ending hour for the hour select.

#### Inherited from

[`TimeEditorBaseOptions`](TimeEditorBaseOptions.md).[`endHour`](TimeEditorBaseOptions.md#endhour)

***

### intervalMinutes?

> `optional` **intervalMinutes**: `any`

Interval in minutes between minute options.

#### Inherited from

[`TimeEditorBaseOptions`](TimeEditorBaseOptions.md).[`intervalMinutes`](TimeEditorBaseOptions.md#intervalminutes)

***

### multiplier?

> `optional` **multiplier**: `number`

Default is 1. Set to 60 to store seconds, 60000 to store ms in an integer field

***

### noEmptyOption?

> `optional` **noEmptyOption**: `boolean`

Whether to omit the empty option.

#### Inherited from

[`TimeEditorBaseOptions`](TimeEditorBaseOptions.md).[`noEmptyOption`](TimeEditorBaseOptions.md#noemptyoption)

***

### startHour?

> `optional` **startHour**: `any`

Starting hour for the hour select.

#### Inherited from

[`TimeEditorBaseOptions`](TimeEditorBaseOptions.md).[`startHour`](TimeEditorBaseOptions.md#starthour)
