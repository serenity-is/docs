[@serenity-is/sleekgrid](../README.md) / CheckboxCellEdit

# Class: CheckboxCellEdit

Defined in: [src/editors/editors.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/editors/editors.tsx)

Checkbox editor backed by `<input type="checkbox">`. Supports `preClick` to
toggle on the click that activates the editor.

## Extends

- `BaseCellEdit`

## Constructors

### Constructor

> **new CheckboxCellEdit**(`args`): `CheckboxCellEdit`

#### Parameters

##### args

[`EditorOptions`](../interfaces/EditorOptions.md)

#### Returns

`CheckboxCellEdit`

#### Inherited from

`BaseCellEdit.constructor`

## Properties

### \_args

> `protected` **\_args**: [`EditorOptions`](../interfaces/EditorOptions.md)

#### Inherited from

`BaseCellEdit._args`

***

### \_defaultValue

> `protected` **\_defaultValue**: `any`

#### Inherited from

`BaseCellEdit._defaultValue`

***

### \_input

> **\_input**: `HTMLInputElement`

#### Overrides

`BaseCellEdit._input`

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

Value returned by [BaseCellEdit.serializeValue](TextCellEdit.md#serializevalue).

#### Returns

`void`

#### Overrides

`BaseCellEdit.applyValue`

***

### destroy()

> **destroy**(): `void`

Removes the editor input from the DOM.

#### Returns

`void`

#### Inherited from

`BaseCellEdit.destroy`

***

### focus()

> **focus**(): `void`

Focuses the editor's input element.

#### Returns

`void`

#### Inherited from

`BaseCellEdit.focus`

***

### getValue()

> **getValue**(): `string`

Reads the current input value as a string.

#### Returns

`string`

Raw string value from the input.

#### Inherited from

`BaseCellEdit.getValue`

***

### init()

> **init**(): `void`

Creates and attaches the editor DOM; called by the constructor.

#### Returns

`void`

#### Overrides

`BaseCellEdit.init`

***

### isValueChanged()

> **isValueChanged**(): `boolean`

Tests whether the editor content differs from the loaded default.

#### Returns

`boolean`

`true` if the value has changed.

#### Overrides

`BaseCellEdit.isValueChanged`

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

#### Overrides

`BaseCellEdit.loadValue`

***

### preClick()

> **preClick**(): `void`

#### Returns

`void`

***

### serializeValue()

> **serializeValue**(): `any`

Serializes the current input value for commit.

#### Returns

`any`

String content of the input.

#### Overrides

`BaseCellEdit.serializeValue`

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

#### Inherited from

`BaseCellEdit.setValue`

***

### validate()

> **validate**(): `object`

Validates the current value using the column's `validator`, if any.

#### Returns

`object`

Validation result; always valid when no validator is configured.

##### msg

> **msg**: `string`

##### valid

> **valid**: `boolean` = `true`

#### Overrides

`BaseCellEdit.validate`
