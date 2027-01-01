[@serenity-is/sleekgrid](../README.md) / AutoTooltips

# Class: AutoTooltips

Defined in: [src/plugins/autotooltips.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/plugins/autotooltips.ts)

Grid plugin that automatically sets `title` tooltips for truncated cell content.
Handles overflow detection via `clientWidth < scrollWidth` and optional truncation.

## Implements

- [`GridPlugin`](../interfaces/GridPlugin.md)

## Constructors

### Constructor

> **new AutoTooltips**(`options?`): `AutoTooltips`

Creates the plugin.

#### Parameters

##### options?

[`AutoTooltipsOptions`](../interfaces/AutoTooltipsOptions.md)

Partial options merged with [AutoTooltips.defaults](#defaults).

#### Returns

`AutoTooltips`

## Properties

### pluginName

> **pluginName**: `string` = `"AutoTooltips"`

Plugin name for lookup via `grid.getPluginByName()`.

#### Implementation of

[`GridPlugin`](../interfaces/GridPlugin.md).[`pluginName`](../interfaces/GridPlugin.md#pluginname)

***

### defaults

> `readonly` `static` **defaults**: [`AutoTooltipsOptions`](../interfaces/AutoTooltipsOptions.md)

Default option values.

## Methods

### destroy()

> **destroy**(): `void`

Detaches handlers installed by [AutoTooltips.init](#init).

#### Returns

`void`

#### Implementation of

[`GridPlugin`](../interfaces/GridPlugin.md).[`destroy`](../interfaces/GridPlugin.md#destroy)

***

### init()

> **init**(`grid`): `void`

Attaches overflow-tooltip handlers based on current options.

#### Parameters

##### grid

[`ISleekGrid`](../interfaces/ISleekGrid.md)

Host grid instance.

#### Returns

`void`

#### Implementation of

[`GridPlugin`](../interfaces/GridPlugin.md).[`init`](../interfaces/GridPlugin.md#init)
