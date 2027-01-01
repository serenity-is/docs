[@serenity-is/corelib](../README.md) / PostToServiceOptions

# Interface: PostToServiceOptions

Defined in: [src/compat/services-compat.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/services-compat.tsx)

Options for posting data to a Serenity service endpoint via a hidden form.
Compat shim for the legacy `PostToServiceOptions` type.

## Properties

### request

> **request**: `any`

Request payload that will be JSON-stringified into a hidden `request` field.

***

### service?

> `optional` **service**: `string`

Service identifier (e.g., `"Administration/User/List"`) resolved via `resolveServiceUrl` when [url](#url) is not provided.

***

### target?

> `optional` **target**: `string`

Form `target` attribute (e.g., `"_blank"` or a frame name). When omitted the form posts in the current window.

***

### url?

> `optional` **url**: `string`

Absolute or app-relative URL to post to. When provided, takes precedence over [service](#service). Resolved via `resolveUrl`.
