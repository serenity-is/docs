[@serenity-is/corelib](../README.md) / DataChangeInfo

# Interface: DataChangeInfo

Defined in: [src/types/datachangeinfo.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/datachangeinfo.ts)

Event payload broadcast when an entity is inserted / updated / deleted via a dialog or grid.
Listen via bubbled `datachange` events or [SubDialogHelper](../@serenity-is/namespaces/SubDialogHelper/README.md).

## Extends

- `Event`

## Properties

### entity

> **entity**: `any`

Full entity payload, if available.

***

### entityId

> **entityId**: `any`

Primary key of the affected entity, if available.

***

### operationType

> **operationType**: `string`

Operation that triggered the event (e.g. insert / update / delete).
