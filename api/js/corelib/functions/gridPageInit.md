[@serenity-is/corelib](../README.md) / gridPageInit

# Function: gridPageInit()

Defined in: [src/compat/layout.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/layout.ts)

## Call Signature

> **gridPageInit**\<`TGrid`, `P`\>(`grid`): `TGrid`

Initializes a Serenity grid page that fills the available viewport height.
Compat shim for the legacy `gridPageInit` / `Serenity.gridPageInit` API. Accepts either an existing widget instance or a widget class + props.

### Type Parameters

#### TGrid

`TGrid` *extends* [`Widget`](../classes/Widget.md)\<`P`\>

#### P

`P`

### Parameters

#### grid

`TGrid` & `object`

An existing grid widget instance (must expose `domNode`).

##### domNode

`HTMLElement`

### Returns

`TGrid`

The same grid widget after full-height layout initialization.

## Call Signature

> **gridPageInit**\<`TGrid`, `P`\>(`type`, `props?`): `TGrid`

Initializes a Serenity grid page that fills the available viewport height.

### Type Parameters

#### TGrid

`TGrid` *extends* [`Widget`](../classes/Widget.md)\<`P`\>

#### P

`P`

### Parameters

#### type

[`CreateWidgetParams`](../interfaces/CreateWidgetParams.md)\<`TGrid`, `P`\>\[`"type"`\]

Grid widget class to instantiate.

#### props?

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Optional widget properties (supports `element` as selector or callback).

### Returns

`TGrid`

The newly created and initialized grid widget.
