[@serenity-is/corelib](../README.md) / Lookup

# Class: Lookup\<TItem\>

Defined in: [src/base/lookup.ts:25](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L25)

Concrete implementation of the Lookup interface for client-side use.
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

Defined in: [src/base/lookup.ts:77](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L77)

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

Defined in: [src/base/lookup.ts:41](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L41)

Name of the CSS class field (copied from [LookupOptions.cssClassField](../interfaces/LookupOptions.md#cssclassfield)).

***

### iconField

> **iconField**: `string`

Defined in: [src/base/lookup.ts:37](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L37)

Name of the icon field (copied from [LookupOptions.iconField](../interfaces/LookupOptions.md#iconfield)).

***

### idField

> **idField**: `string`

Defined in: [src/base/lookup.ts:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L31)

Name of the ID field (copied from [LookupOptions.idField](../interfaces/LookupOptions.md#idfield)).

***

### itemById

> **itemById**: `object`

Defined in: [src/base/lookup.ts:29](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L29)

Dictionary mapping stringified [LookupOptions.idField](../interfaces/LookupOptions.md#idfield) values to their corresponding items.

#### Index Signature

\[`key`: `string`\]: `TItem`

***

### items

> **items**: `TItem`[]

Defined in: [src/base/lookup.ts:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L27)

Flat array of all lookup items.

***

### parentIdField

> **parentIdField**: `string`

Defined in: [src/base/lookup.ts:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L33)

Name of the parent-ID field for hierarchical lookups (copied from [LookupOptions.parentIdField](../interfaces/LookupOptions.md#parentidfield)).

***

### textField

> **textField**: `string`

Defined in: [src/base/lookup.ts:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L35)

Name of the display-text field (copied from [LookupOptions.textField](../interfaces/LookupOptions.md#textfield)).

***

### textKeyField

> **textKeyField**: `string`

Defined in: [src/base/lookup.ts:39](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L39)

Name of the text key field (copied from [LookupOptions.textKeyField](../interfaces/LookupOptions.md#textkeyfield)).

## Methods

### update()?

> `optional` **update**(`value`): `void`

Defined in: [src/base/lookup.ts:97](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/lookup.ts#L97)

Replaces the lookup contents and rebuilds the `itemById` index.

#### Parameters

##### value

`TItem`[]

New item array. `null`/`undefined` clears the lookup. Primitive values (e.g. `string` numbers from a distinct query) are auto-wrapped as `{ [idField]: value, [textField]: value }`.

#### Returns

`void`

#### Remarks

Re-initializes both [Lookup.items](#items) and [Lookup.itemById](#itembyid). The method is declared optional (`update?`) on the interface for compatibility with plain-object lookups, but is always present on this class.
