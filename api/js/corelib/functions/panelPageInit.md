[@serenity-is/corelib](../README.md) / panelPageInit

# Function: panelPageInit()

## Call Signature

> **panelPageInit**\<`TGrid`, `P`\>(`panel`): `TGrid`

Defined in: [src/compat/layout.ts:142](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/layout.ts#L142)

Initializes a Serenity panel page. It resolves the hash route on load only when the panel has a route handler, e.g. an entity grid.
Compat shim for the legacy `panelPageInit` / `Serenity.panelPageInit` API. Accepts either an existing panel instance or a widget class + props.

### Type Parameters

#### TGrid

`TGrid` *extends* [`Widget`](../classes/Widget.md)\<`P`\>

#### P

`P`

### Parameters

#### panel

`TGrid` & `object`

An existing panel widget instance (must expose `domNode`).

### Returns

`TGrid`

The same panel widget after layout initialization.

## Call Signature

> **panelPageInit**\<`TGrid`, `P`\>(`type`, `props?`): `TGrid`

Defined in: [src/compat/layout.ts:149](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/layout.ts#L149)

Initializes a Serenity panel page. It resolves the hash route on load only when the panel has a route handler, e.g. an entity grid.

### Type Parameters

#### TGrid

`TGrid` *extends* [`Widget`](../classes/Widget.md)\<`P`\>

#### P

`P`

### Parameters

#### type

\{(`options?`): `TGrid`; `prototype`: `TGrid`; \}

Panel widget class to instantiate.

##### prototype

`TGrid`

#### props?

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Optional widget properties.

### Returns

`TGrid`

The newly created and initialized panel widget.
