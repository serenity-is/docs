[@serenity-is/sleekgrid](../README.md) / BasicLayout

# Class: BasicLayout

Defined in: [src/layouts/basic-layout.tsx](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/layouts/basic-layout.tsx)

Default single-pane layout. Renders header, header row, top panel, body
viewport and footer row in the main band without pinning or frozen panes.

## Implements

- [`LayoutEngine`](../interfaces/LayoutEngine.md)

## Constructors

### Constructor

> **new BasicLayout**(): `BasicLayout`

#### Returns

`BasicLayout`

## Properties

### host

> `protected` **host**: [`LayoutHost`](../interfaces/LayoutHost.md)

Host provided during [BasicLayout.init](#init).

***

### layoutName

> `readonly` **layoutName**: `"BasicLayout"` = `"BasicLayout"`

Layout identifier.

#### Implementation of

[`LayoutEngine`](../interfaces/LayoutEngine.md).[`layoutName`](../interfaces/LayoutEngine.md#layoutname)

***

### refs

> `protected` **refs**: [`GridLayoutRefs`](../type-aliases/GridLayoutRefs.md)

Refs snapshot provided during [BasicLayout.init](#init).

## Methods

### afterSetOptions()

> **afterSetOptions**(): `void`

No-op for the basic layout; options require no layout-specific handling.

#### Returns

`void`

#### Implementation of

[`LayoutEngine`](../interfaces/LayoutEngine.md).[`afterSetOptions`](../interfaces/LayoutEngine.md#aftersetoptions)

***

### destroy()

> **destroy**(): `void`

Clears host and refs references.

#### Returns

`void`

#### Implementation of

[`LayoutEngine`](../interfaces/LayoutEngine.md).[`destroy`](../interfaces/LayoutEngine.md#destroy)

***

### init()

> **init**(`host`): `void`

Builds the basic layout DOM inside `host.getContainerNode()`.

#### Parameters

##### host

[`LayoutHost`](../interfaces/LayoutHost.md)

Layout host.

#### Returns

`void`

#### Implementation of

[`LayoutEngine`](../interfaces/LayoutEngine.md).[`init`](../interfaces/LayoutEngine.md#init)
