[@serenity-is/sleekgrid](../README.md) / TextCellEdit

# Class: TextCellEdit

Defined in: [src/editors/editors.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/editors/editors.tsx)

Text editor backed by an `<input type="text">`. Honors `editorCellNavOnLRKeys`
for arrow-key navigation between cells.

## Extends

- `BaseCellEdit`

## Extended by

- [`DateCellEdit`](DateCellEdit.md)
- [`FloatCellEdit`](FloatCellEdit.md)
- [`IntegerCellEdit`](IntegerCellEdit.md)

## Constructors

### Constructor

> **new TextCellEdit**(`args`): `TextCellEdit`

#### Parameters

##### args

[`EditorOptions`](../interfaces/EditorOptions.md)

#### Returns

`TextCellEdit`

## Properties

### \_args

> `protected` **\_args**: [`EditorOptions`](../interfaces/EditorOptions.md)

***

### \_defaultValue

> `protected` **\_defaultValue**: `any`

***

### \_input

> **\_input**: `HTMLInputElement`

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

### validate()

> **validate**(): [`ValidationResult`](../interfaces/ValidationResult.md)

Validates the current value using the column's `validator`, if any.

#### Returns

[`ValidationResult`](../interfaces/ValidationResult.md)

Validation result; always valid when no validator is configured.
