[@serenity-is/corelib](../README.md) / LookupOptions

# Interface: LookupOptions\<TItem\>

Defined in: [src/base/lookup.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts)

Options used to construct a [Lookup](../classes/Lookup.md).

## Type Parameters

### TItem

`TItem`

Type of the lookup items.

## Properties

### cssClassField?

> `optional` **cssClassField**: `string`

Name of the field that holds the CSS class of an item, e.g. "text-danger".

***

### iconField?

> `optional` **iconField**: `string`

Name of the field that holds the icon for an item.

***

### idField?

> `optional` **idField**: `string`

Name of the field that holds the unique identifier for an item. Used as the key in [Lookup.itemById](../classes/Lookup.md#itembyid).

***

### parentIdField?

> `optional` **parentIdField**: `string`

Name of the field that holds the parent identifier (for hierarchical lookups).

***

### textField?

> `optional` **textField**: `string`

Name of the field that holds the human-readable display text for an item.

***

### textKeyField?

> `optional` **textKeyField**: `string`

Name of the field that holds the local text key of an item, e.g. of a table that keeps its texts as keys.
