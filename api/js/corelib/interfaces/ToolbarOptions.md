[@serenity-is/corelib](../README.md) / ToolbarOptions

# Interface: ToolbarOptions

Defined in: [src/ui/widgets/toolbar.tsx:736](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L736)

Options for configuring a [Toolbar](../classes/Toolbar.md).

## Properties

### actionsMenuButton?

> `optional` **actionsMenuButton**: `Partial`\<[`ToolButton`](ToolButton.md)\>

Defined in: [src/ui/widgets/toolbar.tsx:757](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L757)

Changes the button of the actions menu, e.g. its `icon`, which is `commonIcons.moreActions`, its `hint` or
`title`, or its `kind`.

***

### buttonElement()?

> `optional` **buttonElement**: (`button`, `tb`) => `void`

Defined in: [src/ui/widgets/toolbar.tsx:746](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L746)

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

Defined in: [src/ui/widgets/toolbar.tsx:738](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L738)

The buttons to render in the toolbar.

***

### hotkeyContext?

> `optional` **hotkeyContext**: `any`

Defined in: [src/ui/widgets/toolbar.tsx:740](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L740)

Optional default context element for hotkey bindings.

***

### inActionsMenu()?

> `optional` **inActionsMenu**: (`tb`) => [`ToolButtonInActionsMenu`](../type-aliases/ToolButtonInActionsMenu.md)

Defined in: [src/ui/widgets/toolbar.tsx:752](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/toolbar.tsx#L752)

Tells which buttons go into the actions menu of the toolbar, instead of the `inActionsMenu` of each button,
e.g. for the dialogs of an application to have their delete, clone and localization buttons there. What it
returns is used unless it is undefined, which leaves it to the button.

#### Parameters

##### tb

[`ToolButton`](ToolButton.md)

#### Returns

[`ToolButtonInActionsMenu`](../type-aliases/ToolButtonInActionsMenu.md)
