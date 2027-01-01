[@serenity-is/corelib](../README.md) / CaptureOperationType

# Enumeration: CaptureOperationType

Defined in: [src/types/captureoperationtype.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/captureoperationtype.ts)

Operation type for data change capture (used by history / audit features).

## Enumeration Members

### Before

> **Before**: `0`

Fired before the operation; allows cancellation or modification.

***

### Delete

> **Delete**: `1`

Entity deletion.

***

### Insert

> **Insert**: `2`

Entity insertion.

***

### Update

> **Update**: `3`

Entity update.
