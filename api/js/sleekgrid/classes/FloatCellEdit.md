[@serenity-is/sleekgrid](../README.md) / FloatCellEdit

# Class: FloatCellEdit

Defined in: [src/editors/editors.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/editors/editors.tsx)

Float/decimal editor extending [TextCellEdit](TextCellEdit.md). Supports fixed decimal
places via `column.editorFixedDecimalPlaces` or [FloatCellEdit.DefaultDecimalPlaces](#defaultdecimalplaces).

## Extends

- [`TextCellEdit`](TextCellEdit.md)

## Properties

### AllowEmptyValue

> `static` **AllowEmptyValue**: `boolean` = `false`

When `true`, empty input is valid, and serializes to empty string rather than `0`.

***

### DefaultDecimalPlaces

> `static` **DefaultDecimalPlaces**: `number` = `null`

Default number of fixed decimal places when the column does not specify `editorFixedDecimalPlaces`. `null` means no rounding.

***

### format()

> `static` **format**: (`value`, `decimalPlaces`) => `string`

Shows a number in the editor, e.g. `1.5`.

#### Parameters

##### value

`number`

##### decimalPlaces

`number` \| `null`

#### Returns

`string`

***

### parse()

> `static` **parse**: (`text`) => `number` = `parseWholeNumber`

Reads the text of the editor. Returns `NaN` for a text that isn't a number. If you set it to read numbers in the
format of a language, also set [FloatCellEdit.format](#format), as the editor shows the value with it.

#### Parameters

##### text

`string`

#### Returns

`number`

## Methods

### getDecimalPlaces()

> **getDecimalPlaces**(): `number`

Resolves the number of fixed decimal places to use.

#### Returns

`number`

Number of places, or `null` when none is configured.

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

***

### serializeValue()

> **serializeValue**(): `any`

Serializes the current input value for commit.

#### Returns

`any`

String content of the input.

#### Overrides

[`TextCellEdit`](TextCellEdit.md).[`serializeValue`](TextCellEdit.md#serializevalue)

***

### validate()

> **validate**(): [`ValidationResult`](../interfaces/ValidationResult.md)

Validates the current value using the column's `validator`, if any.

#### Returns

[`ValidationResult`](../interfaces/ValidationResult.md)

Validation result; always valid when no validator is configured.

#### Overrides

[`TextCellEdit`](TextCellEdit.md).[`validate`](TextCellEdit.md#validate)

## Inherited Members

From [`TextCellEdit`](TextCellEdit.md): [`_args`](TextCellEdit.md#_args), [`_defaultValue`](TextCellEdit.md#_defaultvalue), [`_input`](TextCellEdit.md#_input), [`applyValue`](TextCellEdit.md#applyvalue), [`constructor`](TextCellEdit.md#constructor), [`destroy`](TextCellEdit.md#destroy), [`focus`](TextCellEdit.md#focus), [`getValue`](TextCellEdit.md#getvalue), [`init`](TextCellEdit.md#init), [`isValueChanged`](TextCellEdit.md#isvaluechanged), [`setValue`](TextCellEdit.md#setvalue)
