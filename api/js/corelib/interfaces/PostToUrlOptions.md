[@serenity-is/corelib](../README.md) / PostToUrlOptions

# Interface: PostToUrlOptions

Defined in: [src/compat/services-compat.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/services-compat.tsx)

Options for posting arbitrary parameters to a URL via a hidden form.
Compat shim for the legacy `PostToUrlOptions` type.
Prefer `fetch` or standard form handling. Kept for legacy file-export / report post flows.

## Properties

### params

> **params**: `any`

Map of form field names to values; each entry becomes a hidden `<input>` in the posted form.

***

### target?

> `optional` **target**: `string`

Form `target` attribute (e.g., `"_blank"`).

***

### url?

> `optional` **url**: `string`

Target URL to post to (app-relative or absolute). Resolved via `resolveUrl`.
