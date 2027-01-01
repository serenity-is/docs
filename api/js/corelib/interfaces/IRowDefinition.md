[@serenity-is/corelib](../README.md) / IRowDefinition

# Interface: IRowDefinition

Defined in: [src/ui/datagrid/irowdefinition.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/irowdefinition.ts)

Metadata that describes a row type for grid and dialog integration.
Implementations are resolved from the row type registry and used for
permissions, identity and display name resolution.

## Properties

### concurrencyVersionProperty?

> `readonly` `optional` **concurrencyVersionProperty**: `string`

Name of the property that holds the optimistic concurrency version, if any.

***

### deletePermission?

> `readonly` `optional` **deletePermission**: `string`

Permission required to delete rows.

***

### idProperty?

> `readonly` `optional` **idProperty**: `string`

Name of the identity / primary key property.

***

### insertPermission?

> `readonly` `optional` **insertPermission**: `string`

Permission required to insert rows.

***

### isActiveProperty?

> `readonly` `optional` **isActiveProperty**: `string`

Name of the boolean property that marks a row as active.

***

### isDeletedProperty?

> `readonly` `optional` **isDeletedProperty**: `string`

Name of the boolean property that marks a row as soft-deleted.

***

### localTextPrefix?

> `readonly` `optional` **localTextPrefix**: `string`

Local text prefix for entity texts (display names, dialogs).

***

### nameProperty?

> `readonly` `optional` **nameProperty**: `string`

Name of the property used as the display / name field.

***

### readPermission?

> `readonly` `optional` **readPermission**: `string`

Permission required to read rows.

***

### undeletePermission?

> `readonly` `optional` **undeletePermission**: `string`

Permission required to undelete rows.

***

### updatePermission?

> `readonly` `optional` **updatePermission**: `string`

Permission required to update rows.
