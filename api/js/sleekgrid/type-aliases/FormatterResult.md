[@serenity-is/sleekgrid](../README.md) / FormatterResult

# Type Alias: FormatterResult

> **FormatterResult** = `string` \| `HTMLElement` \| `SVGElement` \| `MathMLElement` \| `DocumentFragment`

Defined in: [src/core/formatting.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/formatting.ts)

Value returned by a formatter. Strings are treated as text or HTML depending on
`enableHtmlRendering`; DOM nodes are appended directly.
