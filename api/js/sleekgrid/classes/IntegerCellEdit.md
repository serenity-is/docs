[@serenity-is/sleekgrid](../README.md) / IntegerCellEdit

# Class: IntegerCellEdit

Defined in: [src/editors/editors.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/editors/editors.tsx)

Integer editor extending [TextCellEdit](TextCellEdit.md). Serializes to `number` and
validates that the input is a valid integer.

## Extends

- [`TextCellEdit`](TextCellEdit.md)

## Extended by

- [`PercentCompleteCellEdit`](PercentCompleteCellEdit.md)

## Properties

### AllowEmptyValue

> `static` **AllowEmptyValue**: `boolean` = `false`

When `true`, empty input is valid, and serializes to empty string rather than `0`.

***

### parse()

> `static` **parse**: (`text`) => `number` = `parseWholeNumber`

Reads the text of the editor. Returns `NaN` for a text that isn't a number.

#### Parameters

##### text

`string`

#### Returns

`number`

## Methods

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

From [`TextCellEdit`](TextCellEdit.md): [`_args`](TextCellEdit.md#_args), [`_defaultValue`](TextCellEdit.md#_defaultvalue), [`_input`](TextCellEdit.md#_input), [`applyValue`](TextCellEdit.md#applyvalue), [`constructor`](TextCellEdit.md#constructor), [`destroy`](TextCellEdit.md#destroy), [`focus`](TextCellEdit.md#focus), [`getValue`](TextCellEdit.md#getvalue), [`init`](TextCellEdit.md#init), [`isValueChanged`](TextCellEdit.md#isvaluechanged), [`loadValue`](TextCellEdit.md#loadvalue), [`setValue`](TextCellEdit.md#setvalue)
