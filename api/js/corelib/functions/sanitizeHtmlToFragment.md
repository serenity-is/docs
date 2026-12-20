[@serenity-is/corelib](../README.md) / sanitizeHtmlToFragment

# Function: sanitizeHtmlToFragment()

> **sanitizeHtmlToFragment**(`dirtyHtml`): `DocumentFragment`

Defined in: [src/base/html-fragment.ts:63](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/html-fragment.ts#L63)

Sanitizes an HTML string with [sanitizeHtml](sanitizeHtml.md), and returns its content as a fragment that can be appended to the
page, returned from a formatter, or used as a child in JSX. Use it to show HTML written by users, e.g. with an HTML editor.

Unlike setting the result of `sanitizeHtml` as `innerHTML`, inline styles also work under a content security policy that
blocks them, and don't log errors, as they are set by script. Only the styles of formatted text are kept, e.g. colors,
alignment, fonts, margins and borders, but not `position`. The content of `style` elements is removed. Wide content can
still overflow, so set `overflow` for its container where that matters.

## Parameters

### dirtyHtml

`string`

Untrusted HTML markup. The fragment is empty if it is null or empty.

## Returns

`DocumentFragment`

A new fragment. Like any other fragment, it is empty after it is appended to an element.
