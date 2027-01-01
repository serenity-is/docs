[@serenity-is/corelib](../README.md) / SaveRequest

# Interface: SaveRequest\<TEntity\>

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Request DTO for `Create` / `Update` service handlers.

## Extends

- [`ServiceRequest`](ServiceRequest.md)

## Type Parameters

### TEntity

`TEntity`

Row / entity type being saved.

## Properties

### Entity?

> `optional` **Entity**: `TEntity`

Entity fields to persist. For updates only modified fields need to be sent, depending on handler.

***

### EntityId?

> `optional` **EntityId**: `any`

Primary key of the entity to update; omit for inserts (server generates the key).

***

### Localizations?

> `optional` **Localizations**: `object`

Per-language patches for localizable rows, keyed by language ID (e.g. `{ "en": { Name: "Hello" } }`).

#### Index Signature

\[`languageId`: `string`\]: `Partial`\<`TEntity`\>
