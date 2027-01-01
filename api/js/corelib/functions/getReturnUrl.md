[@serenity-is/corelib](../README.md) / getReturnUrl

# Function: getReturnUrl()

> **getReturnUrl**(`opt?`): `string`

Defined in: [src/base/html.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/html.ts)

Retrieves the `returnUrl` from the current query string, falling back to application config. The hash of the address is
added to one from the query string, unless it has its own, as a redirect to the login page keeps the hash of a link.

## Parameters

### opt?

`object`

Options controlling lookup behavior.

#### ignoreUnsafe?

`boolean`

Whether to ignore unsafe URLs. If false or null (default), the function will only return safe URLs.

When `true`, unsafe URLs are returned as-is; otherwise unsafe values are discarded (`null`).

#### purpose?

`string`

The purpose of the return URL. This can be used to determine the default return URL if none is found in the query string.

Purpose key forwarded to `Config.defaultReturnUrl` when no query-string value is found.

#### queryOnly?

`boolean`

Whether to only consider the query string. If true, the function will not check the default return URL.

When `true`, only the query string is checked; skips [Config.defaultReturnUrl](../variables/Config.md#defaultreturnurl).

## Returns

`string`

The validated return URL, the configured default, or `null`/`undefined` if none is available or the query value is unsafe.
