[@serenity-is/sleekgrid](../README.md) / LayoutEngine

# Interface: LayoutEngine

Defined in: [src/layouts/layout-engine.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/layouts/layout-engine.ts)

Pluggable layout strategy responsible for creating DOM panes and responding
to grid option changes. The grid instantiates one engine (typically
[BasicLayout](../classes/BasicLayout.md) or [FrozenLayout](../classes/FrozenLayout.md)).

## Properties

### layoutName

> **layoutName**: `string`

Human-readable layout name (e.g. `"BasicLayout"`).

***

### supportFrozenBottom?

> `optional` **supportFrozenBottom**: `boolean`

Whether the engine supports bottom-frozen rows.

***

### supportFrozenRows?

> `optional` **supportFrozenRows**: `boolean`

Whether the engine supports top-frozen rows.

***

### supportPinnedCols?

> `optional` **supportPinnedCols**: `boolean`

Whether the engine supports pinned (frozen) columns.

***

### supportPinnedEnd?

> `optional` **supportPinnedEnd**: `boolean`

Whether the engine supports end-pinned columns.

## Methods

### adjustFrozenRowsOption()?

> `optional` **adjustFrozenRowsOption**(): `void`

Adjusts the frozen-row refs from the current grid options without a
full re-layout. Called when `frozenRows` / `frozenBottom` change.

#### Returns

`void`

***

### afterSetOptions()

> **afterSetOptions**(`args`): `void`

Called after `grid.setOptions(args)` merges new options.

#### Parameters

##### args

[`GridOptions`](GridOptions.md)

Options delta passed to `setOptions`.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Tears down DOM and listeners created by [LayoutEngine.init](#init).

#### Returns

`void`

***

### init()

> **init**(`host`): `void`

Initializes the layout, creating DOM inside `host.getContainerNode()`.

#### Parameters

##### host

[`LayoutHost`](LayoutHost.md)

Layout host providing grid state, signals and refs.

#### Returns

`void`

***

### reorderViewColumns()?

> `optional` **reorderViewColumns**(`viewCols`, `refs`): [`Column`](Column.md)\<`any`\>[]

Optionally reorders the visible columns before they are laid out.
May be called before [LayoutEngine.init](#init) during early option setup.

#### Parameters

##### viewCols

[`Column`](Column.md)\<`any`\>[]

Current visible columns in display order.

##### refs

[`GridLayoutRefs`](../type-aliases/GridLayoutRefs.md)

Mutable layout refs whose config may be updated.

#### Returns

[`Column`](Column.md)\<`any`\>[]

Reordered columns, or `null` when no reorder is needed.
