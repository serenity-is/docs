[@serenity-is/corelib](../README.md) / GridRadioSelectionMixin

# Class: GridRadioSelectionMixin

Defined in: [src/ui/helpers/gridradioselectionmixin.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridradioselectionmixin.tsx)

A mixin that adds single (radio) row selection behavior to a data grid.

## Constructors

### Constructor

> **new GridRadioSelectionMixin**(`grid`, `options?`): `GridRadioSelectionMixin`

Creates a new GridRadioSelectionMixin for the given grid.

#### Parameters

##### grid

[`IDataGrid`](../interfaces/IDataGrid.md)

The data grid to attach the mixin to.

##### options?

[`GridRadioSelectionMixinOptions`](../interfaces/GridRadioSelectionMixinOptions.md)

Optional mixin options.

#### Returns

`GridRadioSelectionMixin`

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

## Accessors

### radioColumnId

#### Get Signature

> **get** `static` **radioColumnId**(): `string`

The id of the column that shows the radio buttons of the rows, which the mixin creates.

##### Returns

`string`

## Methods

### clear()

> **clear**(): `void`

Clears the current selection.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Detaches the mixin from the grid and cleans up event subscriptions.

#### Returns

`void`

***

### getSelectedAsInt32()

> **getSelectedAsInt32**(): `number` \| `null`

Returns the selected key parsed as a 32-bit integer, or null if none is selected.

#### Returns

`number` \| `null`

The selected key as an int32, or null.

***

### getSelectedAsInt64()

> **getSelectedAsInt64**(): `number` \| `null`

Returns the selected key parsed as a 64-bit integer, or null if none is selected.

#### Returns

`number` \| `null`

The selected key as an int64, or null.

***

### getSelectedKey()

> **getSelectedKey**(): `string`

Returns the key of the currently selected item, or null if none is selected.

#### Returns

`string`

The selected key, or null.

***

### resetCheckedAndRefresh()

> **resetCheckedAndRefresh**(): `void`

Clears the current selection and refreshes the grid view.

#### Returns

`void`

***

### setSelectedKey()

> **setSelectedKey**(`key`): `void`

Selects the item with the given key, clearing any previous selection.

#### Parameters

##### key

`string`

The key of the item to select.

#### Returns

`void`

***

### createSelectColumn()

> `static` **createSelectColumn**(`getMixin`, `columnOptions?`): `Column`

Creates a radio select column for the grid.

#### Parameters

##### getMixin

() => `GridRadioSelectionMixin`

A function that returns the mixin instance.

##### columnOptions?

`Partial`\<`Column`\>

Optional column options to merge into the select column.

#### Returns

`Column`

The select column definition.

***

### formatRadioItem()

> `static` **formatRadioItem**(`ctx`): `FormatterResult`

Formats a cell of the column of the radio buttons that select a row, and is also what tells that
column apart from the column of the check boxes, see [GridRowSelectionMixin.formatSelectItem](GridRowSelectionMixin.md#formatselectitem),
which has an id of its own, `__select__`, as this one has [radioColumnId](#radiocolumnid).

#### Parameters

##### ctx

`FormatterContext`

The formatter context.

#### Returns

`FormatterResult`

The radio button of the row, or an empty string for a row that has none.

***

### tryGetInstance()

> `static` **tryGetInstance**(`grid`): `GridRadioSelectionMixin` \| `null`

Returns the mixin attached to a grid, if it has one.

#### Parameters

##### grid

[`IDataGrid`](../interfaces/IDataGrid.md) \| `ISleekGrid`

The data grid, or the sleek grid of it.

#### Returns

`GridRadioSelectionMixin` \| `null`

The mixin, or `null` when the grid has none.
