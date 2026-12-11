[@serenity-is/corelib](../README.md) / DialogAddon

# Interface: DialogAddon

Defined in: [src/ui/dialogs/dialogaddons.tsx:26](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L26)

Something that a feature adds to the dialogs of an entity type: a tab, e.g. the history of the record or a dashboard,
or a toolbar button or menu item, e.g. a link to a page with the record in its address. The addons of an entity type
come from the sources (see [DialogAddons.addSource](../@serenity-is/namespaces/DialogAddons/functions/addSource.md)), e.g. the providers of the server, and the components of
the tabs from [DialogAddons.registerComponent](../@serenity-is/namespaces/DialogAddons/functions/registerComponent.md).

The texts of `Title`, `Url` and `Options` may have placeholders of the fields of the record, e.g.
"~/Dashboards/customer?f.Customer={CustomerID}", which are filled from the record as it is edited, URL-encoded in the
address. An addon whose placeholder has no value, e.g. as no customer is chosen yet, is not shown until it has one.

## Properties

### Component?

> `optional` **Component**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:40](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L40)

The key of the component that a tab shows, or that a button or a menu item opens in a dialog.

***

### Hint?

> `optional` **Hint**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:36](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L36)

The hint of a button or a menu item.

***

### Icon?

> `optional` **Icon**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:34](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L34)

The icon, e.g. "fa fa-history".

***

### Key

> **Key**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:28](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L28)

The key of the addon, unique in a dialog, e.g. "History", which is the key of its tab.

***

### Options?

> `optional` **Options**: `Record`\<`string`, `any`\>

Defined in: [src/ui/dialogs/dialogaddons.tsx:50](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L50)

The options of the component.

***

### Order?

> `optional` **Order**: `number`

Defined in: [src/ui/dialogs/dialogaddons.tsx:38](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L38)

The order of the addon among the others, lower first.

***

### Placement?

> `optional` **Placement**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:30](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L30)

Where it is placed, a tab by default.

***

### ShowForNew?

> `optional` **ShowForNew**: `boolean`

Defined in: [src/ui/dialogs/dialogaddons.tsx:48](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L48)

Whether it is shown for a new record too, false by default.

***

### Target?

> `optional` **Target**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:44](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L44)

The target of the address, e.g. "_blank".

***

### Title?

> `optional` **Title**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:32](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L32)

The title of the tab, the button or the menu item, which may be a local text key.

***

### Url?

> `optional` **Url**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:42](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L42)

The address that a button or a menu item opens, instead of a component.

***

### VisibleOnTab?

> `optional` **VisibleOnTab**: `string`

Defined in: [src/ui/dialogs/dialogaddons.tsx:46](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/dialogaddons.tsx#L46)

The key of the tab of the form that a button or a menu item is shown on only.
