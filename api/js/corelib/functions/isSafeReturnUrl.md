[@serenity-is/corelib](../README.md) / isSafeReturnUrl

# Function: isSafeReturnUrl()

> **isSafeReturnUrl**(`url`): `boolean`

Defined in: [src/base/html.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/html.ts)

Checks whether a return URL is safe for redirects.
A safe URL is an address of this site that starts with exactly one `/`. It can't have backslashes, spaces, control characters, quotes, `<`, `>`, or `//` after the leading slash.

## Parameters

### url

`string`

Candidate return URL to validate.

## Returns

`boolean`

`true` if the URL is safe to use as a redirect target, `false` otherwise.
