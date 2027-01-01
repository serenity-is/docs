[@serenity-is/domwise](../README.md) / CustomDomAttributes

# Interface: CustomDomAttributes\<T\>

Defined in: [types/custom-attributes.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/types/custom-attributes.d.ts)

Custom DOM attributes supported by DomWise on all elements.
Includes `children`, `ref`, `dangerouslySetInnerHTML`, and jsx-dom/react-compatible
`on` / `onCapture` event maps.

## Extended by

- [`ElementAttributes`](ElementAttributes.md)

## Type Parameters

### T

`T`

The type of the DOM element.

## Properties

### children?

> `optional` **children**: [`ComponentChildren`](../type-aliases/ComponentChildren.md)

Child nodes / JSX children for the element.

***

### dangerouslySetInnerHTML?

> `optional` **dangerouslySetInnerHTML**: `object`

Raw HTML to assign via `innerHTML`. Use with caution — content is not escaped.

#### Type Declaration

##### \_\_html

`string`

***

### on?

> `optional` **on**: `Record`\<`string`, `Function`\>

Compatibility event map for `on*` handlers (jsx-dom / React style).

***

### onCapture?

> `optional` **onCapture**: `Record`\<`string`, `Function`\>

Compatibility event map for capture-phase handlers.

***

### ref?

> `optional` **ref**: [`Ref`](../type-aliases/Ref.md)\<`T`\>

Ref object or callback that receives the created DOM node.
