[@serenity-is/sleekgrid](../README.md) / GridPlugin

# Interface: GridPlugin

Defined in: [src/core/grid-plugin.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/grid-plugin.ts)

Contract for grid plugins (e.g. selection models, overlays).

## Extended by

- [`IPlugin`](IPlugin.md)
- [`SelectionModel`](SelectionModel.md)

## Properties

### destroy()?

> `optional` **destroy**: () => `void`

Optional teardown hook; called when the grid or plugin is unregistered.

#### Returns

`void`

***

### pluginName?

> `optional` **pluginName**: `string`

Optional unique name used by [GridPluginHost.getPluginByName](GridPluginHost.md#getpluginbyname) for lookup.

## Methods

### init()

> **init**(`grid`): `void`

Called by the grid when the plugin is registered.

#### Parameters

##### grid

[`ISleekGrid`](ISleekGrid.md)

Host grid instance the plugin attaches to.

#### Returns

`void`
