[@serenity-is/corelib](../README.md) / CheckboxFormatter

# Class: CheckboxFormatter

Defined in: [src/ui/formatters/checkboxformatter.tsx:10](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/checkboxformatter.tsx#L10)

Renders a boolean as a checkbox in the cells that can be edited, and elsewhere as a check mark for `true` and nothing
for `false`, so that a cell doesn't look like it can be changed (with optional text). In a header filter and the title
of a group it is the text.

## Implements

- [`Formatter`](../interfaces/Formatter.md)

## Constructors

### Constructor

> **new CheckboxFormatter**(`props`): `CheckboxFormatter`

Defined in: [src/ui/formatters/checkboxformatter.tsx:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/checkboxformatter.tsx#L27)

Creates a new CheckboxFormatter.

#### Parameters

##### props

Formatter options.

###### falseIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

Icon for `false`.

###### falseText?

`string`

Text for `false`.

###### nullIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

Icon for `null`.

###### nullText?

`string`

Text for `null`.

###### showCheckbox?

`boolean`

`true` for a checkbox in all the cells, e.g. when a click handler changes the value without
an editor, and `false` for none. By default, only the cells that can be edited have it.

###### showHint?

`boolean`

Whether to surface text as `title` hint.

###### showText?

`boolean`

Whether to show text (defaults to `true`, or `false` in grid cells).

###### trueIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

Icon for `true`.

###### trueText?

`string`

Text for `true`.

#### Returns

`CheckboxFormatter`

## Properties

### props

> `readonly` **props**: `object` = `{}`

Defined in: [src/ui/formatters/checkboxformatter.tsx:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/checkboxformatter.tsx#L27)

Formatter options.

#### falseIcon?

> `optional` **falseIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

#### falseText?

> `optional` **falseText**: `string`

#### nullIcon?

> `optional` **nullIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

#### nullText?

> `optional` **nullText**: `string`

#### showCheckbox?

> `optional` **showCheckbox**: `boolean`

#### showHint?

> `optional` **showHint**: `boolean`

#### showText?

> `optional` **showText**: `boolean`

#### trueIcon?

> `optional` **trueIcon**: [`IconClassName`](../type-aliases/IconClassName.md)

#### trueText?

> `optional` **trueText**: `string`

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`FormatterTypeInfo`](../type-aliases/FormatterTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/formatters/checkboxformatter.tsx:11](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/checkboxformatter.tsx#L11)

## Methods

### format()

> **format**(`ctx`): `FormatterResult`

Defined in: [src/ui/formatters/checkboxformatter.tsx:46](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/checkboxformatter.tsx#L46)

Formats the boolean value as a checkbox, a check mark or icon/text markup.

#### Parameters

##### ctx

`FormatterContext`

Formatter context containing the cell value.

#### Returns

`FormatterResult`

Checkbox, check mark, icon, or text markup for the cell.

#### Implementation of

[`Formatter`](../interfaces/Formatter.md).[`format`](../interfaces/Formatter.md#format)
