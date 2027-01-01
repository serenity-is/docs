[@serenity-is/corelib](../README.md) / RequestErrorInfo

# Interface: RequestErrorInfo

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

HTTP-level error details supplied to [ServiceOptions.onError](ServiceOptions.md#onerror) alongside the service error payload.

## Properties

### responseText?

> `optional` **responseText**: `string`

Raw response body text when the response could not be parsed as JSON.

***

### status?

> `optional` **status**: `number`

HTTP status code (e.g. `403`, `500`).

***

### statusText?

> `optional` **statusText**: `string`

HTTP status text (e.g. `"Forbidden"`).
