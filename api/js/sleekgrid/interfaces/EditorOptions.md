[@serenity-is/sleekgrid](../README.md) / EditorOptions

# Interface: EditorOptions

Defined in: [src/core/editing.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/editing.ts)

Options passed to every editor instance on construction.

## Properties

### cancelChanges()?

> `optional` **cancelChanges**: () => `void`

Callback to cancel pending editor changes.

#### Returns

`void`

***

### column?

> `optional` **column**: [`Column`](Column.md)

Column definition for the cell being edited.

***

### columnMetaData?

> `optional` **columnMetaData**: [`ColumnMetadata`](ColumnMetadata.md)\<`any`\>

Metadata overrides for the column/row being edited.

***

### commitChanges()?

> `optional` **commitChanges**: () => `void`

Callback to commit pending editor changes.

#### Returns

`void`

***

### compositeEditorOptions?

> `optional` **compositeEditorOptions**: [`CompositeEditorOptions`](CompositeEditorOptions.md)

Options from a parent composite editor, if any.

***

### container?

> `optional` **container**: `HTMLElement`

DOM container the editor should render into.

***

### editorCellNavOnLRKeys?

> `optional` **editorCellNavOnLRKeys**: `boolean`

Whether left/right arrow keys should navigate between cells while editing.

***

### event?

> `optional` **event**: [`EventData`](../type-aliases/EventData.md)

Event that triggered the edit, if available.

***

### grid

> **grid**: [`EditorHost`](EditorHost.md)

Host grid instance the editor operates within.

***

### gridPosition?

> `optional` **gridPosition**: [`Position`](Position.md)

Bounds of the entire grid container in viewport coordinates.

***

### item?

> `optional` **item**: `any`

Data item (row) being edited.

***

### position?

> `optional` **position**: [`Position`](Position.md)

Bounds of the target cell where the editor should be positioned.
