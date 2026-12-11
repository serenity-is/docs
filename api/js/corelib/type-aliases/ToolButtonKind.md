[@serenity-is/corelib](../README.md) / ToolButtonKind

# Type Alias: ToolButtonKind

> **ToolButtonKind** = [`ToolButtonKindColor`](ToolButtonKindColor.md) \| `` `outline-${ToolButtonKindColor}` `` \| `"outline"` \| `"link"`

Defined in: [src/ui/widgets/toolbar.tsx:72](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L72)

The look of a toolbar button that is a Bootstrap button, see `ToolButton.kind`: one of the theme colors, e.g.
`primary` for the main action or `danger`, one of them with an `outline-` prefix, `outline` for a button with a
border that takes the color of whatever it is on, or `link`.
