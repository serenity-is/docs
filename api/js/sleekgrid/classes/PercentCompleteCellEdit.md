[@serenity-is/sleekgrid](../README.md) / PercentCompleteCellEdit

# Class: PercentCompleteCellEdit

Defined in: [src/editors/editors.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/editors/editors.tsx)

Percent-complete editor combining [IntegerCellEdit](IntegerCellEdit.md) with a vertical
jQuery UI slider and preset buttons (0/50/100%).

## Extends

- [`IntegerCellEdit`](IntegerCellEdit.md)

## Constructors

### Constructor

> **new PercentCompleteCellEdit**(`args`): `PercentCompleteCellEdit`

#### Parameters

##### args

[`EditorOptions`](../interfaces/EditorOptions.md)

#### Returns

`PercentCompleteCellEdit`

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`constructor`](IntegerCellEdit.md#constructor)

## Properties

### \_args

> `protected` **\_args**: [`EditorOptions`](../interfaces/EditorOptions.md)

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`_args`](IntegerCellEdit.md#_args)

***

### \_defaultValue

> `protected` **\_defaultValue**: `any`

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`_defaultValue`](IntegerCellEdit.md#_defaultvalue)

***

### \_input

> **\_input**: `HTMLInputElement`

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`_input`](IntegerCellEdit.md#_input)

***

### \_picker

> `protected` **\_picker**: `HTMLDivElement`

***

### \_slider

> `protected` **\_slider**: `HTMLDivElement`

***

### AllowEmptyValue

> `static` **AllowEmptyValue**: `boolean` = `false`

When `true`, empty input is valid, and serializes to empty string rather than `0`.

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`AllowEmptyValue`](IntegerCellEdit.md#allowemptyvalue)

***

### parse()

> `static` **parse**: (`text`) => `number` = `parseWholeNumber`

Reads the text of the editor. Returns `NaN` for a text that isn't a number.

#### Parameters

##### text

`string`

#### Returns

`number`

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`parse`](IntegerCellEdit.md#parse)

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

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`applyValue`](IntegerCellEdit.md#applyvalue)

***

### destroy()

> **destroy**(): `void`

Removes the editor input from the DOM.

#### Returns

`void`

#### Overrides

[`IntegerCellEdit`](IntegerCellEdit.md).[`destroy`](IntegerCellEdit.md#destroy)

***

### focus()

> **focus**(): `void`

Focuses the editor's input element.

#### Returns

`void`

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`focus`](IntegerCellEdit.md#focus)

***

### getValue()

> **getValue**(): `string`

Reads the current input value as a string.

#### Returns

`string`

Raw string value from the input.

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`getValue`](IntegerCellEdit.md#getvalue)

***

### init()

> **init**(): `void`

Creates and attaches the editor DOM; called by the constructor.

#### Returns

`void`

#### Overrides

[`IntegerCellEdit`](IntegerCellEdit.md).[`init`](IntegerCellEdit.md#init)

***

### isValueChanged()

> **isValueChanged**(): `boolean`

Tests whether the editor content differs from the loaded default.

#### Returns

`boolean`

`true` if the value has changed.

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`isValueChanged`](IntegerCellEdit.md#isvaluechanged)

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

[`IntegerCellEdit`](IntegerCellEdit.md).[`loadValue`](IntegerCellEdit.md#loadvalue)

***

### serializeValue()

> **serializeValue**(): `any`

Serializes the current input value for commit.

#### Returns

`any`

String content of the input.

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`serializeValue`](IntegerCellEdit.md#serializevalue)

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

[`IntegerCellEdit`](IntegerCellEdit.md).[`setValue`](IntegerCellEdit.md#setvalue)

***

### validate()

> **validate**(): [`ValidationResult`](../interfaces/ValidationResult.md)

Validates the current value using the column's `validator`, if any.

#### Returns

[`ValidationResult`](../interfaces/ValidationResult.md)

Validation result; always valid when no validator is configured.

#### Inherited from

[`IntegerCellEdit`](IntegerCellEdit.md).[`validate`](IntegerCellEdit.md#validate)
