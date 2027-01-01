[@serenity-is/corelib](../README.md) / IRowDefinition

# Interface: IRowDefinition

Defined in: [src/ui/datagrid/irowdefinition.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/irowdefinition.ts)

Metadata that describes a row type for grid and dialog integration.
Implementations are resolved from the row type registry and used for
permissions, identity and display name resolution.

## Properties

### concurrencyVersionProperty?

> `optional` `readonly` **concurrencyVersionProperty**: `string`

Name of the property that holds the optimistic concurrency version, if any.

***

### deletePermission?

> `optional` `readonly` **deletePermission**: `string`

Permission required to delete rows.

***

### idProperty?

> `optional` `readonly` **idProperty**: `string`

Name of the identity / primary key property.

***

### insertPermission?

> `optional` `readonly` **insertPermission**: `string`

Permission required to insert rows.

***

### isActiveProperty?

> `optional` `readonly` **isActiveProperty**: `string`

Name of the boolean property that marks a row as active.

***

### isDeletedProperty?

> `optional` `readonly` **isDeletedProperty**: `string`

Name of the boolean property that marks a row as soft-deleted.

***

### localTextPrefix?

> `optional` `readonly` **localTextPrefix**: `string`

Local text prefix for entity texts (display names, dialogs).

***

### nameProperty?

> `optional` `readonly` **nameProperty**: `string`

Name of the property used as the display / name field.

***

### readPermission?

> `optional` `readonly` **readPermission**: `string`

Permission required to read rows.

***

### undeletePermission?

> `optional` `readonly` **undeletePermission**: `string`

Permission required to undelete rows.

***

### updatePermission?

> `optional` `readonly` **updatePermission**: `string`

Permission required to update rows.
