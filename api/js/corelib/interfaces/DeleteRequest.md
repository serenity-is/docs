[@serenity-is/corelib](../README.md) / DeleteRequest

# Interface: DeleteRequest

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Request DTO for `Delete` handlers (soft or hard delete depending on row / handler).

## Extends

- [`ServiceRequest`](ServiceRequest.md)

## Properties

### EntityId?

> `optional` **EntityId**: `any`

Primary key of the entity to delete.
