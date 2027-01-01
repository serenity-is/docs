[@serenity-is/corelib](../README.md) / UndeleteRequest

# Interface: UndeleteRequest

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Request DTO for `Undelete` handlers (restores a soft-deleted row).

## Extends

- [`ServiceRequest`](ServiceRequest.md)

## Properties

### EntityId?

> `optional` **EntityId**: `any`

Primary key of the entity to undelete.
