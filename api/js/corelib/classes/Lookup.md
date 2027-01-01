[@serenity-is/corelib](../README.md) / Lookup

# Class: Lookup\<TItem\>

Defined in: [src/base/lookup.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts)

Concrete implementation of the [Lookup](Lookup.md) interface for client-side use.
Maintains `items` and a `itemById` index synchronized via [Lookup.update](#update).

## Example

```ts
const lookup = new Lookup<{ id: number; name: string }>({ idField: "id", textField: "name" }, items);
lookup.itemById["5"] // item with id 5
```

## Type Parameters

### TItem

`TItem`

Type of the lookup items.

## Constructors

### Constructor

> **new Lookup**\<`TItem`\>(`options`, `items?`): `Lookup`\<`TItem`\>

Creates a new lookup instance.

#### Parameters

##### options

[`LookupOptions`](../interfaces/LookupOptions.md)\<`TItem`\>

Field mapping for id/parent/text. Pass `null`/`undefined` for an empty configuration (fields remain `undefined`).

##### items?

`TItem`[]

Optional initial item array. If provided, [update](#update) is called immediately to populate `items` and `itemById`.

#### Returns

`Lookup`\<`TItem`\>

## Properties

### cssClassField

> **cssClassField**: `string`

Name of the field that holds the CSS class of an item (from constructor options).

***

### iconField

> **iconField**: `string`

Name of the field that holds the icon for an item (from constructor options).

***

### idField

> **idField**: `string`

Name of the ID field (from constructor options).

***

### itemById

> **itemById**: \{ \[`key`: `string`\]: `TItem`; \}

Dictionary mapping stringified ID values to items, rebuilt on every [update](#update).

***

### items

> **items**: `TItem`[]

Flat array of all lookup items.

***

### parentIdField

> **parentIdField**: `string`

Name of the parent-ID field for hierarchical lookups (from constructor options).

***

### textField

> **textField**: `string`

Name of the display-text field (from constructor options).

***

### textKeyField

> **textKeyField**: `string`

Name of the field that holds the local text key of an item (from constructor options).

## Methods

### update()?

> `optional` **update**(`value`): `void`

Replaces the lookup contents and rebuilds the `itemById` index.

#### Parameters

##### value

`TItem`[]

New item array. `null`/`undefined` clears the lookup. Primitive values (e.g. `string` numbers from a distinct query) are auto-wrapped as `{ [idField]: value, [textField]: value }`.

#### Returns

`void`

#### Remarks

Re-initializes both [Lookup.items](#items) and [Lookup.itemById](#itembyid). The method is declared optional (`update?`) on the interface for compatibility with plain-object lookups, but is always present on this class.
