[@serenity-is/corelib](../README.md) / Dictionary

# Type Alias: ~~Dictionary\<TItem\>~~

> **Dictionary**\<`TItem`\> = \{ \[`key`: `string`\]: `TItem`; \}

Defined in: [src/compat/system-compat.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/system-compat.ts)

A plain-object dictionary mapping string keys to values of type `TItem`.

## Deprecated

Prefer Record`<string, TItem>` or Map`<string, TItem>` over this legacy alias.

## Type Parameters

### TItem

`TItem`

The type of each dictionary value.

## Indexable

\[`key`: `string`\]: `TItem`
