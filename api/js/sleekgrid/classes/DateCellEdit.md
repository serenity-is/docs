[@serenity-is/sleekgrid](../README.md) / DateCellEdit

# Class: DateCellEdit

Defined in: [src/editors/editors.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/editors/editors.tsx)

Date editor extending [TextCellEdit](TextCellEdit.md) with a jQuery UI datepicker.
Manages calendar open/close and repositions via [DateCellEdit.position](#position).

## Extends

- [`TextCellEdit`](TextCellEdit.md)

## Methods

### destroy()

> **destroy**(): `void`

Removes the editor input from the DOM.

#### Returns

`void`

#### Overrides

[`TextCellEdit`](TextCellEdit.md).[`destroy`](TextCellEdit.md#destroy)

***

### hide()

> **hide**(): `void`

#### Returns

`void`

***

### init()

> **init**(): `void`

Creates and attaches the editor DOM; called by the constructor.

#### Returns

`void`

#### Overrides

[`TextCellEdit`](TextCellEdit.md).[`init`](TextCellEdit.md#init)

***

### position()

> **position**(`position`): `void`

#### Parameters

##### position

[`Position`](../interfaces/Position.md)

#### Returns

`void`

***

### show()

> **show**(): `void`

#### Returns

`void`

## Inherited Members

From [`TextCellEdit`](TextCellEdit.md): [`_args`](TextCellEdit.md#_args), [`_defaultValue`](TextCellEdit.md#_defaultvalue), [`_input`](TextCellEdit.md#_input), [`applyValue`](TextCellEdit.md#applyvalue), [`constructor`](TextCellEdit.md#constructor), [`focus`](TextCellEdit.md#focus), [`getValue`](TextCellEdit.md#getvalue), [`isValueChanged`](TextCellEdit.md#isvaluechanged), [`loadValue`](TextCellEdit.md#loadvalue), [`serializeValue`](TextCellEdit.md#serializevalue), [`setValue`](TextCellEdit.md#setvalue), [`validate`](TextCellEdit.md#validate)
