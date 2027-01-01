[@serenity-is/corelib](../README.md) / BooleanFormatter

# Class: BooleanFormatter

Defined in: [src/ui/formatters/booleanformatter.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/booleanformatter.tsx)

Renders a boolean value as localized text and/or an icon.
Falls back to `DialogTexts.YesButton` / `NoButton` when no explicit texts are provided.

## Implements

- [`Formatter`](../interfaces/Formatter.md)

## Constructors

### Constructor

> **new BooleanFormatter**(`props?`): `BooleanFormatter`

Creates a new BooleanFormatter.

#### Parameters

##### props?

`object` = `{}`

Formatter options.

###### falseIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

Icon class for `false` values.

###### falseText?

`string`

Text for `false` values.

###### nullIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

Icon class for `null` values.

###### nullText?

`string`

Text for `null` values.

###### showHint?

`boolean`

Whether to show text as `title` hint.

###### showText?

`boolean`

Whether to show text alongside icon (default `true`).

###### trueIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

Icon class for `true` values.

###### trueText?

`string`

Text for `true` values.

#### Returns

`BooleanFormatter`

## Properties

### props

> `readonly` **props**: `object` = `{}`

Formatter options.

#### Type Declaration

##### falseIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

##### falseText?

`string`

##### nullIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

##### nullText?

`string`

##### showHint?

`boolean`

##### showText?

`boolean`

##### trueIcon?

[`IconClassName`](../type-aliases/IconClassName.md)

##### trueText?

`string`

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`FormatterTypeInfo`](../type-aliases/FormatterTypeInfo.md)\<`"Serenity."`\>

## Accessors

### falseText

#### Get Signature

> **get** **falseText**(): `string`

Gets the text for `false` values.

##### Returns

`string`

The false text.

#### Set Signature

> **set** **falseText**(`value`): `void`

Sets the text for `false` values.

##### Parameters

###### value

`string`

The false text.

***

### trueText

#### Get Signature

> **get** **trueText**(): `string`

Gets the text for `true` values.

##### Returns

`string`

The true text.

#### Set Signature

> **set** **trueText**(`value`): `void`

Sets the text for `true` values.

##### Parameters

###### value

`string`

The true text.

## Methods

### format()

> **format**(`ctx`): `FormatterResult`

Formats the boolean value for display.

#### Parameters

##### ctx

`FormatterContext`

Formatter context with value/item/column.

#### Returns

`FormatterResult`

Text, icon, or combined span per `props`.

#### Implementation of

[`Formatter`](../interfaces/Formatter.md).[`format`](../interfaces/Formatter.md#format)
