[@serenity-is/corelib](../README.md) / ListResponse

# Interface: ListResponse\<TEntity\>

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Response DTO for `List` handlers.

## Extends

- [`ServiceResponse`](ServiceResponse.md)

## Type Parameters

### TEntity

`TEntity`

Row / entity type of the listed records.

## Properties

### Aggregates?

> `optional` **Aggregates**: [`AggregateGroup`](AggregateGroup.md)

The aggregates of all the rows the request matches, and of their groups, when requested. Not set when the handler
doesn't support aggregates, in which case they can only be calculated from the returned entities.

***

### Entities?

> `optional` **Entities**: `TEntity`[]

Page of entities matching the request.

***

### Error?

> `optional` **Error**: [`ServiceError`](ServiceError.md)

Error information when the request failed; `undefined` on success.

#### Inherited from

[`ServiceResponse`](ServiceResponse.md).[`Error`](ServiceResponse.md#error)

***

### More?

> `optional` **More**: `boolean`

Whether more records are available beyond the returned page, when requested.

***

### Skip?

> `optional` **Skip**: `number`

Echo of `Skip` from the request.

***

### Take?

> `optional` **Take**: `number`

Echo of `Take` from the request.

***

### TotalCount?

> `optional` **TotalCount**: `number`

Total number of records matching the filter (before paging), unless `ExcludeTotalCount` was set.

***

### Values?

> `optional` **Values**: `any`[]

Alternative `Values` array used by some handlers that return raw values instead of entities.
