[@serenity-is/corelib](../README.md) / ToolButtonType

# Type Alias: ToolButtonType

> **ToolButtonType** = `"button"` \| `"menu"` \| `"split"` \| `"toggle"` \| `"switch"` \| `"segmented"` \| `"stepper"`

Defined in: [src/ui/widgets/toolbar.tsx:118](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L118)

The type of a toolbar button, see `ToolButton.type`: a `button`, a `menu` that opens a dropdown of its items, a
`split` button, whose main part is a button and whose arrow opens a dropdown of its items, a `toggle` button that
stays pressed until it is clicked again, a `switch`, or a `segmented` control, which is a row of joined buttons one
of which is on, or a `stepper`, which is a previous and a next button joined with a text between them, e.g. "3 of 120".
