[@serenity-is/corelib](../README.md) / ServiceError

# Interface: ServiceError

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Error payload returned by Serenity service endpoints inside a [ServiceResponse](ServiceResponse.md).
The server populates at least `Code` or `Message`; other fields are optional and
depend on the handler / validation layer.

## Properties

### Arguments?

> `optional` **Arguments**: `string`

Optional comma-separated or serialized arguments that parameterize the error message (e.g. field names).

***

### Code?

> `optional` **Code**: `string`

Machine-readable error code (e.g. `"NotLoggedIn"`, `"ValidationError"`, `"AccessDenied"`).

***

### Details?

> `optional` **Details**: `string`

Detailed / technical information (e.g. stack trace or inner exception) — only when diagnostics are enabled.

***

### ErrorId?

> `optional` **ErrorId**: `string`

Correlation / error ID assigned server-side for log lookup.

***

### Message?

> `optional` **Message**: `string`

Human-readable, possibly localized, error message suitable for display.
