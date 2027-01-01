[@serenity-is/sleekgrid](../README.md) / PercentCompleteCellEdit

# Class: PercentCompleteCellEdit

Defined in: [src/editors/editors.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/editors/editors.tsx)

Percent-complete editor combining [IntegerCellEdit](IntegerCellEdit.md) with a vertical
jQuery UI slider and preset buttons (0/50/100%).

## Extends

- [`IntegerCellEdit`](IntegerCellEdit.md)

## Properties

### \_picker

> `protected` **\_picker**: `HTMLDivElement`

***

### \_slider

> `protected` **\_slider**: `HTMLDivElement`

## Methods

### destroy()

> **destroy**(): `void`

Removes the editor input from the DOM.

#### Returns

`void`

#### Overrides

[`TextCellEdit`](TextCellEdit.md).[`destroy`](TextCellEdit.md#destroy)

***

### init()

> **init**(): `void`

Creates and attaches the editor DOM; called by the constructor.

#### Returns

`void`

#### Overrides

[`TextCellEdit`](TextCellEdit.md).[`init`](TextCellEdit.md#init)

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

[`TextCellEdit`](TextCellEdit.md).[`loadValue`](TextCellEdit.md#loadvalue)

## Inherited Members

From [`IntegerCellEdit`](IntegerCellEdit.md): [`serializeValue`](IntegerCellEdit.md#serializevalue), [`validate`](IntegerCellEdit.md#validate), [`AllowEmptyValue`](IntegerCellEdit.md#allowemptyvalue), [`parse`](IntegerCellEdit.md#parse)

From [`TextCellEdit`](TextCellEdit.md): [`_args`](TextCellEdit.md#_args), [`_defaultValue`](TextCellEdit.md#_defaultvalue), [`_input`](TextCellEdit.md#_input), [`applyValue`](TextCellEdit.md#applyvalue), [`constructor`](TextCellEdit.md#constructor), [`focus`](TextCellEdit.md#focus), [`getValue`](TextCellEdit.md#getvalue), [`isValueChanged`](TextCellEdit.md#isvaluechanged), [`setValue`](TextCellEdit.md#setvalue)
