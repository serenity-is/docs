[@serenity-is/sleekgrid](../README.md) / LayoutHost

# Interface: LayoutHost

Defined in: [src/layouts/layout-host.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/layouts/layout-host.ts)

Minimal host surface exposed to [LayoutEngine](LayoutEngine.md) implementations.
Narrower than [ISleekGrid](ISleekGrid.md); only what layouts need is exposed.

## Extends

- `Pick`\<[`ISleekGrid`](ISleekGrid.md), `"getAllColumns"` \| `"getColumns"` \| `"getOptions"` \| `"getContainerNode"` \| `"getDataLength"` \| `"onAfterInit"`\>
- [`GridPluginHost`](GridPluginHost.md)

## Properties

### refs

> `readonly` **refs**: [`GridLayoutRefs`](../type-aliases/GridLayoutRefs.md)

Mutable refs tracking per-band DOM nodes and pinning/frozen state.

## Methods

### getSignals()

> **getSignals**(): [`GridSignals`](GridSignals.md)

Returns the shared reactive signals controlling visibility/pinning.

#### Returns

[`GridSignals`](GridSignals.md)

Grid signals object.

***

### getViewportInfo()

> **getViewportInfo**(): [`ViewportInfo`](ViewportInfo.md)

Returns computed viewport metrics (dimensions, scroll flags, heights).

#### Returns

[`ViewportInfo`](ViewportInfo.md)

Current [ViewportInfo](ViewportInfo.md).

***

### removeNode()

> **removeNode**(`node`): `void`

Removes a DOM node via the grid's configured sanitizer/custom remover.

#### Parameters

##### node

`HTMLElement`

Element to remove.

#### Returns

`void`

## Inherited Members

From [`GridPluginHost`](GridPluginHost.md): [`getPluginByName`](GridPluginHost.md#getpluginbyname), [`registerPlugin`](GridPluginHost.md#registerplugin), [`unregisterPlugin`](GridPluginHost.md#unregisterplugin)

From `Pick`\<[`ISleekGrid`](ISleekGrid.md), `"getAllColumns"` \| `"getColumns"` \| `"getOptions"` \| `"getContainerNode"` \| `"getDataLength"` \| `"onAfterInit"`\>: [`getAllColumns`](ISleekGrid.md#getallcolumns), [`getColumns`](ISleekGrid.md#getcolumns), [`getContainerNode`](ISleekGrid.md#getcontainernode), [`getDataLength`](ISleekGrid.md#getdatalength), [`getOptions`](ISleekGrid.md#getoptions), [`onAfterInit`](ISleekGrid.md#onafterinit)
