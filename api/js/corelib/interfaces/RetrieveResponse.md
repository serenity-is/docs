[@serenity-is/corelib](../README.md) / RetrieveResponse

# Interface: RetrieveResponse\<TEntity\>

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Response DTO for `Retrieve` handlers.

## Extends

- [`ServiceResponse`](ServiceResponse.md)

## Type Parameters

### TEntity

`TEntity`

Row / entity type.

## Properties

### Entity?

> `optional` **Entity**: `TEntity`

The retrieved entity, or `undefined` if not found (depending on handler).

***

### Localizations?

> `optional` **Localizations**: \{ \[`languageId`: `string`\]: `Partial`\<`TEntity`\>; \}

Per-language values for localizable fields, keyed by language ID.

## Inherited Members

From [`ServiceResponse`](ServiceResponse.md): [`Error`](ServiceResponse.md#error)
