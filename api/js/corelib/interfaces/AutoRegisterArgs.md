[@serenity-is/corelib](../README.md) / AutoRegisterArgs

# Interface: AutoRegisterArgs\<P, T\>

Defined in: [src/ui/datagrid/datagrid-autoregisterargs.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/datagrid-autoregisterargs.tsx)

Arguments for auto register callback

## Type Parameters

### P

`P` = `any`

### T

`T` = `any`

## Properties

### cancel

> **cancel**: `boolean`

Set to true to cancel the auto register process for this grid / dataGrid

***

### dataGrid?

> `optional` **dataGrid**: [`DataGrid`](../classes/DataGrid.md)\<`any`, [`DataGridOptions`](DataGridOptions.md)\>

The data grid instance if available

***

### options

> **options**: `Partial`\<`P`\>

Options that can be modified by the callback, which are passed to the plugin/mixin constructor.
Note that the options set here only applies to the auto registered instance and 
not to any manually created instance.

***

### pluginType()

> **pluginType**: (`props`) => `T`

#### Parameters

##### props

`P`

#### Returns

`T`

***

### sleekGrid?

> `optional` **sleekGrid**: `ISleekGrid`

The ISleekGrid instance
