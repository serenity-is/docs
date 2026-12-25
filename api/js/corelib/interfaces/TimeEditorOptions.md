[@serenity-is/corelib](../README.md) / TimeEditorOptions

# Interface: TimeEditorOptions

Defined in: [src/ui/editors/timeeditor.ts:175](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L175)

Options for the [TimeEditor](../classes/TimeEditor.md).

## Extends

- [`TimeEditorBaseOptions`](TimeEditorBaseOptions.md)

## Properties

### endHour?

> `optional` **endHour**: `any`

Defined in: [src/ui/editors/timeeditor.ts:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L16)

Ending hour for the hour select.

#### Inherited from

[`TimeEditorBaseOptions`](TimeEditorBaseOptions.md).[`endHour`](TimeEditorBaseOptions.md#endhour)

***

### intervalMinutes?

> `optional` **intervalMinutes**: `any`

Defined in: [src/ui/editors/timeeditor.ts:18](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L18)

Interval in minutes between minute options.

#### Inherited from

[`TimeEditorBaseOptions`](TimeEditorBaseOptions.md).[`intervalMinutes`](TimeEditorBaseOptions.md#intervalminutes)

***

### multiplier?

> `optional` **multiplier**: `number`

Defined in: [src/ui/editors/timeeditor.ts:177](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L177)

Default is 1. Set to 60 to store seconds, 60000 to store ms in an integer field

***

### noEmptyOption?

> `optional` **noEmptyOption**: `boolean`

Defined in: [src/ui/editors/timeeditor.ts:12](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L12)

Whether to omit the empty option.

#### Inherited from

[`TimeEditorBaseOptions`](TimeEditorBaseOptions.md).[`noEmptyOption`](TimeEditorBaseOptions.md#noemptyoption)

***

### startHour?

> `optional` **startHour**: `any`

Defined in: [src/ui/editors/timeeditor.ts:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/timeeditor.ts#L14)

Starting hour for the hour select.

#### Inherited from

[`TimeEditorBaseOptions`](TimeEditorBaseOptions.md).[`startHour`](TimeEditorBaseOptions.md#starthour)
