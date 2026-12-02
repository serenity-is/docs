[@serenity-is/corelib](../README.md) / SettingStorage

# Interface: SettingStorage

Defined in: [src/ui/datagrid/datagrid-persistence.ts:17](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L17)

Minimal storage abstraction used for grid persistence.
Implementations may be synchronous (localStorage) or asynchronous.

## Methods

### getItem()

> **getItem**(`key`): `string` \| `Promise`\<`string`\>

Defined in: [src/ui/datagrid/datagrid-persistence.ts:23](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L23)

Retrieves a stored value by key.

#### Parameters

##### key

`string`

Storage key.

#### Returns

`string` \| `Promise`\<`string`\>

Stored value or a promise that resolves to it.

***

### removeItem()?

> `optional` **removeItem**(`key`): `void` \| `Promise`\<`void`\>

Defined in: [src/ui/datagrid/datagrid-persistence.ts:37](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L37)

Removes the value of the given key, e.g. when the settings of a grid are reset, see DataGrid.resetSettings. A
storage without it gets a null value, which it may delete, and which a grid does not restore.

#### Parameters

##### key

`string`

Storage key.

#### Returns

`void` \| `Promise`\<`void`\>

Void or a promise that resolves when the removal completes.

***

### setItem()

> **setItem**(`key`, `value`): `void` \| `Promise`\<`void`\>

Defined in: [src/ui/datagrid/datagrid-persistence.ts:30](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-persistence.ts#L30)

Persists a value under the given key.

#### Parameters

##### key

`string`

Storage key.

##### value

`string`

Value to store.

#### Returns

`void` \| `Promise`\<`void`\>

Void or a promise that resolves when the write completes.
