[@serenity-is/corelib](../README.md) / LookupOptions

# Interface: LookupOptions\<TItem\>

Defined in: [src/base/lookup.ts:5](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L5)

Options used to construct a [Lookup](../classes/Lookup.md).

## Type Parameters

### TItem

`TItem`

Type of the lookup items.

## Properties

### cssClassField?

> `optional` **cssClassField**: `string`

Defined in: [src/base/lookup.ts:17](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L17)

Name of the field that holds the CSS class of an item, e.g. "text-danger".

***

### iconField?

> `optional` **iconField**: `string`

Defined in: [src/base/lookup.ts:13](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L13)

Name of the field that holds the icon for an item.

***

### idField?

> `optional` **idField**: `string`

Defined in: [src/base/lookup.ts:7](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L7)

Name of the field that holds the unique identifier for an item. Used as the key in [Lookup.itemById](../classes/Lookup.md#itembyid).

***

### parentIdField?

> `optional` **parentIdField**: `string`

Defined in: [src/base/lookup.ts:9](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L9)

Name of the field that holds the parent identifier (for hierarchical lookups).

***

### textField?

> `optional` **textField**: `string`

Defined in: [src/base/lookup.ts:11](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L11)

Name of the field that holds the human-readable display text for an item.

***

### textKeyField?

> `optional` **textKeyField**: `string`

Defined in: [src/base/lookup.ts:15](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L15)

Name of the field that holds the local text key of an item, e.g. of a table that keeps its texts as keys.
