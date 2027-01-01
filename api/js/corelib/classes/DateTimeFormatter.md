[@serenity-is/corelib](../README.md) / DateTimeFormatter

# Class: DateTimeFormatter

Defined in: [src/ui/formatters/datetimeformatter.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/formatters/datetimeformatter.ts)

Variant of [DateFormatter](DateFormatter.md) that defaults to `Culture.dateTimeFormat`.

## Extends

- [`DateFormatter`](DateFormatter.md)

## Constructors

### Constructor

> **new DateTimeFormatter**(`props?`): `DateTimeFormatter`

Creates a new DateTimeFormatter.

#### Parameters

##### props?

`object` = `{}`

Formatter options.

###### displayFormat?

`string`

Date-time format string (default `Culture.dateTimeFormat`).

#### Returns

`DateTimeFormatter`

#### Overrides

[`DateFormatter`](DateFormatter.md).[`constructor`](DateFormatter.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`FormatterTypeInfo`](../type-aliases/FormatterTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`DateFormatter`](DateFormatter.md).[`[Symbol.typeInfo]`](DateFormatter.md#symboltypeinfo)

## Inherited Members

From [`DateFormatter`](DateFormatter.md): [`displayFormat`](DateFormatter.md#displayformat), [`format`](DateFormatter.md#format), [`props`](DateFormatter.md#props), [`format`](DateFormatter.md#format-1)
