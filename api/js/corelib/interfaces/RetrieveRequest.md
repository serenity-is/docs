[@serenity-is/corelib](../README.md) / RetrieveRequest

# Interface: RetrieveRequest

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Request DTO for `Retrieve` handlers (single-entity fetch).

## Extends

- [`ServiceRequest`](ServiceRequest.md)

## Properties

### ColumnSelection?

> `optional` **ColumnSelection**: [`RetrieveColumnSelection`](../enumerations/RetrieveColumnSelection.md)

Preset that controls which columns are returned. See [RetrieveColumnSelection](../enumerations/RetrieveColumnSelection.md).

***

### EntityId?

> `optional` **EntityId**: `any`

Primary key of the entity to retrieve.

***

### ExcludeColumns?

> `optional` **ExcludeColumns**: `string`[]

Explicit deny-list of columns to exclude.

***

### IncludeColumns?

> `optional` **IncludeColumns**: `string`[]

Explicit allow-list of columns to include.
