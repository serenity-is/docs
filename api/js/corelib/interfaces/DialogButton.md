[@serenity-is/corelib](../README.md) / DialogButton

# Interface: DialogButton

Defined in: [src/base/dialogs.tsx:19](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L19)

Options that describe a single button rendered in a [Dialog](../classes/Dialog.md) footer.

## Remarks

Buttons are rendered as Bootstrap `btn` or jQuery UI button elements depending
on the active dialog provider. When [DialogButton.result](#result) is set and the
click handler does not cancel the event, the dialog automatically closes with
that result code.

## Properties

### click()?

> `optional` **click**: (`e`) => `false` \| `void` \| `Promise`\<`false` \| `void`\>

Defined in: [src/base/dialogs.tsx:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L31)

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

Defined in: [src/base/dialogs.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L33)

Additional CSS class(es) added to the button element (e.g. `"btn-primary"`, `"btn-danger"`).

***

### default?

> `optional` **default**: `boolean`

Defined in: [src/base/dialogs.tsx:46](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L46)

Whether this is the default button of the dialog, which has the focus when the dialog opens, so that Enter or
Space presses it. The first button that has it set is the one. The message dialogs, e.g. `alertDialog` and
`confirmDialog`, make their first button the default when none of their buttons has it set; for a confirmation
of something that can't be undone, see [ConfirmDialogOptions.defaultButton](ConfirmDialogOptions.md#defaultbutton).

***

### hint?

> `optional` **hint**: `string`

Defined in: [src/base/dialogs.tsx:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L23)

Tooltip / `title` attribute shown on hover.

***

### icon?

> `optional` **icon**: [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/base/dialogs.tsx:25](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L25)

Optional icon displayed before the text; resolved via [iconClassName](../functions/iconClassName.md).

***

### result?

> `optional` **result**: `string`

Defined in: [src/base/dialogs.tsx:39](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L39)

Result code assigned to the dialog when this button is clicked.
The value is stored in `dataset.dialogResult` and passed to `onClose` handlers.
If set and the click handler does not call `preventDefault()` / return `false`, the dialog closes automatically.

***

### text?

> `optional` **text**: `string`

Defined in: [src/base/dialogs.tsx:21](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/dialogs.tsx#L21)

Visible caption rendered inside the button. Defaults to a localized value when created via helper factories.
