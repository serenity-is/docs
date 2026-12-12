[@serenity-is/corelib](../README.md) / ToolButtonInActionsMenu

# Type Alias: ToolButtonInActionsMenu

> **ToolButtonInActionsMenu** = `boolean` \| `"sm"` \| `"md"` \| `"lg"` \| `"xl"` \| `"xxl"` \| `number` \| `"narrow"`

Defined in: [src/ui/widgets/toolbar.tsx:128](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L128)

Whether a toolbar button goes into the actions menu of its toolbar, see `ToolButton.inActionsMenu`: true for
always, or the width of the toolbar it goes into the menu below, as one of the Bootstrap breakpoints (`sm` 576,
`md` 768, `lg` 992, `xl` 1200, `xxl` 1400) or in pixels. `narrow` leaves it to the style sheet: the button has the
`in-menu-when-narrow` class and its item `tool-item-when-narrow`, and the theme shows the one or the other, e.g. by
a container query on the title bar of a dialog, which is what the toolbars of the dialogs with their buttons in the
title bar use.
