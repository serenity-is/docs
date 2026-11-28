[@serenity-is/corelib](../README.md) / ServiceErrorRecovery

# Type Alias: ServiceErrorRecovery()

> **ServiceErrorRecovery** = (`error`, `options`) => `PromiseLike`\<`boolean`\> \| `undefined`

Defined in: [src/base/services.ts:15](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/services.ts#L15)

Tries to fix the error of a service call, e.g. by asking the user to confirm the password for an action that needs it,
see [addServiceErrorRecovery](../functions/addServiceErrorRecovery.md).

## Parameters

### error

[`ServiceError`](../interfaces/ServiceError.md)

The error of the service.

### options

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<`any`\>

The options of the call.

## Returns

`PromiseLike`\<`boolean`\> \| `undefined`

Undefined for an error it does not handle, else a promise that resolves to true when the call should be made
again, or false when the user gave up, e.g. closed a dialog, in which case the error is not shown.
