[@serenity-is/domwise](../README.md) / Component

# Class: Component\<T\>

Defined in: [src/component.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/src/component.ts)

Base class for class-based JSX components.

Extend this class and override [render](#render) to return a [JSXElement](../type-aliases/JSXElement.md).
Props (including optional `children` and `ref`) are available via [props](#props).

## Example

```tsx
class Greeting extends Component<{ name: string }> {
  render() {
    return <div>Hello, {this.props.name}!</div>;
  }
}
// usage: <Greeting name="World" />
```

## Type Parameters

### T

`T` = `any`

The type of the component's props (excluding `children` and `ref` which are added automatically).

## Constructors

### Constructor

> **new Component**\<`T`\>(`props`): `Component`\<`T`\>

Creates a component instance.

#### Parameters

##### props

`T` & `object`

Props passed to the component, including optional `children` and `ref`.

###### children?

[`ComponentChildren`](../type-aliases/ComponentChildren.md)

###### ref?

[`Ref`](../type-aliases/Ref.md)\<`any`\>

#### Returns

`Component`\<`T`\>

## Properties

### props

> `readonly` **props**: `T` & `object`

Props passed to this component instance, including optional `children` and `ref`.

#### Type Declaration

##### children?

[`ComponentChildren`](../type-aliases/ComponentChildren.md)

##### ref?

[`Ref`](../type-aliases/Ref.md)\<`any`\>

***

### isComponent

> `static` **isComponent**: `boolean` = `true`

Marker used by the JSX factory to distinguish class components from function components.
Do not modify.

## Methods

### render()

> **render**(): [`JSXElement`](../type-aliases/JSXElement.md) \| `null`

Renders the component's output.
Override in subclasses to return a DOM node, fragment, or `null`.

#### Returns

[`JSXElement`](../type-aliases/JSXElement.md) \| `null`

The rendered [JSXElement](../type-aliases/JSXElement.md), or `null` to render nothing.
