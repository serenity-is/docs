[@serenity-is/corelib](../README.md) / GridRowSelectionMixin

# Class: GridRowSelectionMixin

Defined in: [src/ui/helpers/gridrowselectionmixin.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridrowselectionmixin.tsx)

A mixin that adds multi (checkbox) row selection behavior to a data grid,
including a select-all header checkbox.

## Constructors

### Constructor

> **new GridRowSelectionMixin**(`grid`, `options?`): `GridRowSelectionMixin`

Creates a new GridRowSelectionMixin for the given grid.

#### Parameters

##### grid

[`IDataGrid`](../interfaces/IDataGrid.md)

The data grid to attach the mixin to.

##### options?

[`GridRowSelectionMixinOptions`](../interfaces/GridRowSelectionMixinOptions.md)

Optional mixin options.

#### Returns

`GridRowSelectionMixin`

## Properties

### onSelectionChanged

> **onSelectionChanged**: [`PubSub`](PubSub.md)\<[`GridRowSelectionState`](../interfaces/GridRowSelectionState.md)\>

Notified with the state of the checked rows, after every change of them, e.g. to enable or disable
the actions of a bar that acts on them. A mixin that replaces another one for the same grid keeps the
subscribers of it, as the rows are the same ones, so a widget that was given the one before it goes
on being told about them.

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

***

### checkedRowClass

> `readonly` `static` **checkedRowClass**: `"checked-row"` = `"checked-row"`

The css class of the rows that are checked, which is not the one the selection models of the grid
add to the cells of a selection range, so the two can be styled apart.

## Accessors

### selectColumnId

#### Get Signature

> **get** `static` **selectColumnId**(): `string`

The id of the column that shows the checkboxes of the rows, which the mixin creates.

##### Returns

`string`

## Methods

### canSelectItem()

> **canSelectItem**(`item`): `boolean`

Whether the row of an item can be checked: a data row that the `selectable` option of the mixin allows.

#### Parameters

##### item

`any`

The item of the row.

#### Returns

`boolean`

***

### clear()

> **clear**(): `void`

Clears the checked rows, and repaints the rows, so that the check boxes and the rows that are told
apart by [checkedRowClass](#checkedrowclass) are shown unchecked right away.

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

> **getSelectedAsInt32**(): `number`[]

Returns the selected keys parsed as 32-bit integers.

#### Returns

`number`[]

The selected keys as int32 values.

***

### getSelectedAsInt64()

> **getSelectedAsInt64**(): `number`[]

Returns the selected keys parsed as 64-bit integers.

#### Returns

`number`[]

The selected keys as int64 values.

***

### getSelectedKeys()

> **getSelectedKeys**(): `string`[]

Returns the keys of the currently selected items.

#### Returns

`string`[]

The selected keys.

***

### getSelectionState()

> **getSelectionState**(): [`GridRowSelectionState`](../interfaces/GridRowSelectionState.md)

Returns the state of the checked rows, including the ones the page the grid shows does not have.

#### Returns

[`GridRowSelectionState`](../interfaces/GridRowSelectionState.md)

***

### isItemSelected()

> **isItemSelected**(`item`): `boolean`

Whether the row of an item is checked.

#### Parameters

##### item

`any`

The item of the row.

#### Returns

`boolean`

***

### resetCheckedAndRefresh()

> **resetCheckedAndRefresh**(): `void`

Clears the checked rows, and refreshes the grid view, e.g. after the rows are changed, so that the
groups and the filters of the view are applied again, as well as the check boxes of the rows.

#### Returns

`void`

***

### selectKeys()

> **selectKeys**(`keys`): `void`

Selects the items with the given keys, keeping any existing selection.

#### Parameters

##### keys

`string`[]

The keys of the items to select.

#### Returns

`void`

***

### setItemSelected()

> **setItemSelected**(`item`, `selected`): `boolean`

Checks or unchecks the row of an item, repaints the rows and tells the subscribers of the checked rows, as a
click on its checkbox does. It is for another view of the rows that has checkboxes of its own, e.g. the cards
of a card view.

#### Parameters

##### item

`any`

The item of the row.

##### selected

`boolean`

Whether it is checked.

#### Returns

`boolean`

Whether the checked rows changed.

***

### setSelectedKeys()

> **setSelectedKeys**(`keys`): `void`

Replaces the current selection with the items having the given keys.

#### Parameters

##### keys

`string`[]

The keys of the items to select.

#### Returns

`void`

***

### toggleSelectAll()

> **toggleSelectAll**(): `void`

Does what a click on the select all button in the header of the checkboxes does: unchecks all the rows when
some are checked, and otherwise checks the rows of the page that can be checked. It is for another view of
the rows that has a select all of its own, e.g. the cards of a card view.

#### Returns

`void`

***

### updateSelectAll()

> **updateSelectAll**(): `void`

Updates the checked state of the select-all header button based on the
current selection, and tells the subscribers of its change.

#### Returns

`void`

***

### createSelectColumn()

#### Call Signature

> `static` **createSelectColumn**(`columnOptions?`): `Column`

Creates a checkbox select column for the grid, including a select-all header.

##### Parameters

###### columnOptions?

`Partial`\<`Column`\>

Optional column options to merge into the select column, when the first
argument is the function that returns the mixin.

##### Returns

`Column`

The select column definition.

#### Call Signature

> `static` **createSelectColumn**(`getMixin?`, `columnOptions?`): `Column`

Creates a checkbox select column for the grid, including a select-all header.

##### Parameters

###### getMixin?

() => `GridRowSelectionMixin`

###### columnOptions?

`Partial`\<`Column`\>

Optional column options to merge into the select column, when the first
argument is the function that returns the mixin.

##### Returns

`Column`

The select column definition.

***

### formatSelectItem()

> `static` **formatSelectItem**(`ctx`): `FormatterResult`

Formats a cell of the column of the checkboxes that select the rows, and is also what tells that
column apart from the others, see [isSelectColumn](#isselectcolumn). It is a static method, instead of a closure
of [createSelectColumn](#createselectcolumn), so that the same function is the format of every such column, and the
column can be found whatever its id is.

#### Parameters

##### ctx

`FormatterContext`

The formatter context.

#### Returns

`FormatterResult`

The check box of the row, or an empty string for a row that has none.

***

### isSelectColumn()

> `static` **isSelectColumn**(`column`): `boolean`

Whether a column is the column of the checkboxes that select the rows of this mixin, which is a
utility column of the grid and not a data column, e.g. for the column picker or an export that leaves
it out. The column is told apart by its format function, which [formatSelectItem](#formatselectitem) sets, rather
than by its id, as a columns class can declare it with a `RowSelectionColumn` attribute of the server.
A column of the radio buttons of [GridRadioSelectionMixin](GridRadioSelectionMixin.md) has an id of its own, so it is not
taken for this one.

#### Parameters

##### column

`Column`

The column to check.

#### Returns

`boolean`

***

### tryGetInstance()

> `static` **tryGetInstance**(`grid`): `GridRowSelectionMixin` \| `null`

Returns the mixin attached to a grid, if it has one, e.g. for the column that shows the checkboxes,
or for a widget that acts on the checked rows.

#### Parameters

##### grid

[`IDataGrid`](../interfaces/IDataGrid.md) \| `ISleekGrid`

The data grid, or the sleek grid of it.

#### Returns

`GridRowSelectionMixin` \| `null`

The mixin, or `null` when the grid has none.
