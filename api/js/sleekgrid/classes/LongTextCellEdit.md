[@serenity-is/sleekgrid](../README.md) / LongTextCellEdit

# Class: LongTextCellEdit

Defined in: [src/editors/editors.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/editors/editors.tsx)

Detached multi-line text editor using a floating `<textarea>` overlay.
Renders attached to `document.body` (or inline for composite editors) and
implements `show`/`hide`/`position` for the overlay lifecycle.

## Extends

- `BaseCellEdit`

## Constructors

### Constructor

> **new LongTextCellEdit**(`args`): `LongTextCellEdit`

#### Parameters

##### args

[`EditorOptions`](../interfaces/EditorOptions.md)

#### Returns

`LongTextCellEdit`

## Properties

### \_args

> `protected` **\_args**: [`EditorOptions`](../interfaces/EditorOptions.md)

***

### \_container

> `protected` **\_container**: `HTMLElement`

***

### \_defaultValue

> `protected` **\_defaultValue**: `any`

***

### \_input

> **\_input**: `HTMLTextAreaElement`

***

### \_wrapper

> `protected` **\_wrapper**: `HTMLDivElement`

## Methods

### applyValue()

> **applyValue**(`item`, `state`): `void`

Writes the serialized value back to the data item's field.

#### Parameters

##### item

`any`

Row data item to mutate.

##### state

`any`

Value returned by BaseCellEdit.serializeValue.

#### Returns

`void`

***

### cancel()

> **cancel**(): `void`

Cancels editing, restoring the default value and notifying the grid.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Removes the editor input from the DOM.

#### Returns

`void`

***

### focus()

> **focus**(): `void`

Focuses the editor's input element.

#### Returns

`void`

***

### getValue()

> **getValue**(): `string`

Reads the current input value as a string.

#### Returns

`string`

Raw string value from the input.

***

### handleKeyDown()

> **handleKeyDown**(`e`): `void`

Handles overlay-specific keys: Ctrl+Enter to save, Esc to cancel, Tab/Shift+Tab
to navigate cells, and optionally Left/Right to navigate when at string bounds.

#### Parameters

##### e

`KeyboardEvent`

Keyboard event from the textarea.

#### Returns

`void`

***

### hide()

> **hide**(): `void`

Hides the detached overlay wrapper.

#### Returns

`void`

***

### init()

> **init**(): `void`

Creates and attaches the editor DOM; called by the constructor.

#### Returns

`void`

***

### isValueChanged()

> **isValueChanged**(): `boolean`

Tests whether the editor content differs from the loaded default.

#### Returns

`boolean`

`true` if the value has changed.

***

### loadValue()

> **loadValue**(`item`): `void`

Loads the item's field value into the editor and selects it.

#### Parameters

##### item

`any`

Row data item whose field is being edited.

#### Returns

`void`

***

### position()

> **position**(`position`): `void`

Positions the detached overlay relative to the cell bounds.

#### Parameters

##### position

[`Position`](../interfaces/Position.md)

Pixel bounds of the target cell.

#### Returns

`void`

***

### save()

> **save**(): `void`

Commits the current textarea value via the grid.

#### Returns

`void`

***

### serializeValue()

> **serializeValue**(): `any`

Serializes the current input value for commit.

#### Returns

`any`

String content of the input.

***

### setValue()

> **setValue**(`val`): `void`

Writes a string value into the input.

#### Parameters

##### val

`string`

Value to set; `null`/`undefined` becomes empty string.

#### Returns

`void`

***

### show()

> **show**(): `void`

Shows the detached overlay wrapper.

#### Returns

`void`

***

### validate()

> **validate**(): [`ValidationResult`](../interfaces/ValidationResult.md)

Validates the current value using the column's `validator`, if any.

#### Returns

[`ValidationResult`](../interfaces/ValidationResult.md)

Validation result; always valid when no validator is configured.
