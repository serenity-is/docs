[@serenity-is/corelib](../README.md) / SaveResponse

# Interface: SaveResponse

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Response DTO for `Create` / `Update` handlers.

## Extends

- [`ServiceResponse`](ServiceResponse.md)

## Properties

### EntityId?

> `optional` **EntityId**: `any`

Primary key of the created / updated entity as assigned / confirmed by the server.

***

### Error?

> `optional` **Error**: [`ServiceError`](ServiceError.md)

Error information when the request failed; `undefined` on success.

#### Inherited from

[`ServiceResponse`](ServiceResponse.md).[`Error`](ServiceResponse.md#error)
