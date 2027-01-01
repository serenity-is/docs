[@serenity-is/corelib](../README.md) / ColumnPickerDialogOptions

# Interface: ColumnPickerDialogOptions

Defined in: [src/ui/datagrid/columnpickerdialog.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/columnpickerdialog.tsx)

Options for the [ColumnPickerDialog](../classes/ColumnPickerDialog.md).

## Properties

### columns?

> `optional` **columns**: `Column`\<`any`\>[] \| () => `Column`\<`any`\>[]

Columns to display in the picker, or a function returning them.

***

### dataGrid?

> `optional` **dataGrid**: [`IDataGrid`](IDataGrid.md)

Data grid the picker is associated with.

***

### defaultOrder?

> `optional` **defaultOrder**: `string`[] \| () => `string`[]

Default column order, or a function returning it.

***

### defaultVisible?

> `optional` **defaultVisible**: `string`[] \| () => `string`[]

Default visible column ids, or a function returning them.

***

### onChange()?

> `optional` **onChange**: (`args`) => `Promise`\<`any`\>

Callback invoked when the picker state changes.

#### Parameters

##### args

[`ColumnPickerChangeArgs`](../type-aliases/ColumnPickerChangeArgs.md)

#### Returns

`Promise`\<`any`\>

***

### reorderColumns()?

> `optional` **reorderColumns**: (`columnIds`, `setVisible?`) => `boolean`

Custom handler for reordering columns.

#### Parameters

##### columnIds

`string`[]

##### setVisible?

`string`[]

#### Returns

`boolean`

***

### sleekGrid?

> `optional` **sleekGrid**: `ISleekGrid`

SleekGrid instance the picker operates on.

***

### toggleColumns()?

> `optional` **toggleColumns**: (`columnIds`, `show?`) => `Column`\<`any`\>[]

Custom handler for toggling column visibility.

#### Parameters

##### columnIds

`string`[]

##### show?

`boolean`

#### Returns

`Column`\<`any`\>[]
