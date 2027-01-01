[@serenity-is/sleekgrid](../README.md) / Editor

# Interface: Editor

Defined in: [src/core/editing.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/editing.ts)

Contract that all cell editors must implement.

## Properties

### keyCaptureList?

> `optional` **keyCaptureList**: `number`[]

Key codes the editor captures even when the grid also handles them.

## Methods

### applyValue()

> **applyValue**(`item`, `value`): `void`

Writes the edited value back to the data item.

#### Parameters

##### item

`any`

Row item to mutate.

##### value

`any`

Serialized value from [Editor.serializeValue](#serializevalue).

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Tears down DOM and listeners created by the editor.

#### Returns

`void`

***

### focus()

> **focus**(): `void`

Focuses the editor's input element.

#### Returns

`void`

***

### hide()?

> `optional` **hide**(): `void`

Hides the editor without destroying it.

#### Returns

`void`

***

### isValueChanged()

> **isValueChanged**(`args`): `boolean`

Checks whether the current editor value differs from the original.

#### Parameters

##### args

`object`

Flags influencing the check (e.g. whether a commit is in progress).

###### commitEdit?

`boolean`

#### Returns

`boolean`

`true` if the value has changed.

***

### loadValue()

> **loadValue**(`value`): `void`

Loads an existing cell value into the editor.

#### Parameters

##### value

`any`

The value to load.

#### Returns

`void`

***

### position()?

> `optional` **position**(`pos`): `void`

Repositions the editor overlay.

#### Parameters

##### pos

[`Position`](Position.md)

New pixel bounds.

#### Returns

`void`

***

### preClick()?

> `optional` **preClick**(): `void`

Hook invoked when the cell received a pre-click; editors may skip selection.

#### Returns

`void`

***

### serializeValue()

> **serializeValue**(): `any`

Serializes the current editor value for commit.

#### Returns

`any`

***

### show()?

> `optional` **show**(): `void`

Shows a previously hidden editor.

#### Returns

`void`

***

### validate()?

> `optional` **validate**(): [`ValidationResult`](ValidationResult.md)

Validates the current value.

#### Returns

[`ValidationResult`](ValidationResult.md)

Validation result.
