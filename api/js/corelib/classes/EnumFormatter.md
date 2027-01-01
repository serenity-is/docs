[@serenity-is/corelib](../README.md) / EnumFormatter

# Class: EnumFormatter

Defined in: [src/ui/formatters/enumformatter.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/enumformatter.ts)

Renders enum values as localized text via `Enums.<EnumKey>.<Name>`.

## Implements

- [`Formatter`](../interfaces/Formatter.md)

## Constructors

### Constructor

> **new EnumFormatter**(`props?`): `EnumFormatter`

Creates a new EnumFormatter.

#### Parameters

##### props?

`object` = `{}`

Formatter options.

###### enumKey?

`string`

Full enum key (e.g. `"MyProject.MyEnum"`). Resolved via [EnumTypeRegistry](../variables/EnumTypeRegistry.md).

#### Returns

`EnumFormatter`

## Properties

### props

> `readonly` **props**: `object` = `{}`

Formatter options.

#### Type Declaration

##### enumKey?

`string`

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`FormatterTypeInfo`](../type-aliases/FormatterTypeInfo.md)\<`"Serenity."`\>

## Accessors

### enumKey

#### Get Signature

> **get** **enumKey**(): `string`

Gets the enum key used to resolve the enum type.

##### Returns

`string`

The enum key.

#### Set Signature

> **set** **enumKey**(`value`): `void`

Sets the enum key used to resolve the enum type.

##### Parameters

###### value

`string`

The enum key.

## Methods

### format()

> **format**(`ctx`): `FormatterResult`

Formats the enum value as localized text.

#### Parameters

##### ctx

`FormatterContext`

Formatter context containing the enum value.

#### Returns

`FormatterResult`

Localized enum text or a placeholder element when the enum type loads asynchronously.

#### Implementation of

[`Formatter`](../interfaces/Formatter.md).[`format`](../interfaces/Formatter.md#format)

***

### format()

> `static` **format**(`enumType`, `value`): `string`

Formats an enum value given an enum type.

#### Parameters

##### enumType

`any`

Registered enum object.

##### value

`any`

Enum value, numeric or string.

#### Returns

`string`

Localized display text.

***

### getName()

> `static` **getName**(`enumType`, `value`): `string`

Gets the member name for a value.

#### Parameters

##### enumType

`any`

Enum object.

##### value

`any`

Numeric value.

#### Returns

`string`

Enum member name or empty string.

***

### getText()

> `static` **getText**(`enumKey`, `name`): `string`

Gets localized text for an enum name.

#### Parameters

##### enumKey

`string`

Enum key (e.g. `"MyEnum"`).

##### name

`string`

Member name.

#### Returns

`string`

Localized string (falls back to name).

***

### toText()

> `static` **toText**(`enumType`, `value`): `string`

Returns the localized text of an enum value as plain text, e.g. for the content of an element, unlike
[format](#format), which encodes it to be a part of HTML.

#### Parameters

##### enumType

`any`

The enum type.

##### value

`any`

The enum value.

#### Returns

`string`

The localized text, or an empty string when the value is null.
