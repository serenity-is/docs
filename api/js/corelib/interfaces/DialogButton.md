[@serenity-is/corelib](../README.md) / DialogButton

# Interface: DialogButton

Defined in: [src/base/dialogs.tsx:18](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L18)

Options that describe a single button rendered in a [Dialog](../classes/Dialog.md) footer.

## Remarks

Buttons are rendered as Bootstrap `btn` or jQuery UI button elements depending
on the active dialog provider. When [DialogButton.result](#result) is set and the
click handler does not cancel the event, the dialog automatically closes with
that result code.

## Properties

### click()?

> `optional` **click**: (`e`) => `false` \| `void` \| `Promise`\<`false` \| `void`\>

Defined in: [src/base/dialogs.tsx:30](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L30)

Click handler invoked when the button is activated.

#### Parameters

##### e

`MouseEvent`

The originating mouse event.

#### Returns

`false` \| `void` \| `Promise`\<`false` \| `void`\>

`false` to prevent the automatic close, or a `Promise` that resolves to `false` to cancel asynchronously.

***

### cssClass?

> `optional` **cssClass**: `string`

Defined in: [src/base/dialogs.tsx:32](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L32)

Additional CSS class(es) added to the button element (e.g. `"btn-primary"`, `"btn-danger"`).

***

### default?

> `optional` **default**: `boolean`

Defined in: [src/base/dialogs.tsx:45](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L45)

Whether this is the default button of the dialog, which has the focus when the dialog opens, so that Enter or
Space presses it. The first button that has it set is the one. The message dialogs, e.g. `alertDialog` and
`confirmDialog`, make their first button the default when none of their buttons has it set; for a confirmation
of something that can't be undone, see [ConfirmDialogOptions.defaultButton](ConfirmDialogOptions.md#defaultbutton).

***

### hint?

> `optional` **hint**: `string`

Defined in: [src/base/dialogs.tsx:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L22)

Tooltip / `title` attribute shown on hover.

***

### icon?

> `optional` **icon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/base/dialogs.tsx:24](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L24)

Optional icon displayed before the text; resolved via [iconClassName](../functions/iconClassName.md).

***

### result?

> `optional` **result**: `string`

Defined in: [src/base/dialogs.tsx:38](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L38)

Result code assigned to the dialog when this button is clicked.
The value is stored in `dataset.dialogResult` and passed to `onClose` handlers.
If set and the click handler does not call `preventDefault()` / return `false`, the dialog closes automatically.

***

### text?

> `optional` **text**: `string`

Defined in: [src/base/dialogs.tsx:20](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L20)

Visible caption rendered inside the button. Defaults to a localized value when created via helper factories.
