[@serenity-is/domwise](../README.md) / ComponentClass

# Interface: ComponentClass\<P, T\>

Defined in: [types/components.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/types/components.d.ts)

A class-based JSX component. Extend `Component` or implement this interface
and override `render` to return a `JSXElement`.

## Type Parameters

### P

`P` = \{ \}

The type of the component's props.

### T

`T` *extends* `Node` = [`JSXElement`](../type-aliases/JSXElement.md)

The type of the DOM node the component renders.

## Constructors

### Constructor

> **new ComponentClass**(`props`): [`ComponentInstance`](ComponentInstance.md)\<`P`, `T`\>

Constructs the component with the given props.

#### Parameters

##### props

`P`

Props including optional `children`.

#### Returns

[`ComponentInstance`](ComponentInstance.md)\<`P`, `T`\>

## Properties

### defaultProps?

> `optional` **defaultProps**: `Partial`\<`P`\>

Optional default prop values merged in by the JSX factory before construction.

***

### displayName?

> `optional` **displayName**: `string`

Optional display name used in devtools / error messages.
