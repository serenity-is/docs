[@serenity-is/corelib](../README.md) / ToolbarOptions

# Interface: ToolbarOptions

Defined in: [src/ui/widgets/toolbar.tsx:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L94)

Options for configuring a [Toolbar](../classes/Toolbar.md).

## Properties

### buttonElement()?

> `optional` **buttonElement**: (`button`, `tb`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:104](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L104)

Called with each button the toolbar creates, before it is added to the toolbar, so it can be placed somewhere
else, e.g. the add button of a grid in the header of its page. A button the callback appends to another element
stays there and the toolbar still finds, updates and destroys it; one it leaves detached goes into the toolbar.

#### Parameters

##### button

`HTMLElement`

##### tb

[`ToolButton`](ToolButton.md)

#### Returns

`void`

***

### buttons?

> `optional` **buttons**: [`ToolButton`](ToolButton.md)[]

Defined in: [src/ui/widgets/toolbar.tsx:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L96)

The buttons to render in the toolbar.

***

### hotkeyContext?

> `optional` **hotkeyContext**: `any`

Defined in: [src/ui/widgets/toolbar.tsx:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L98)

Optional default context element for hotkey bindings.
