[@serenity-is/domwise](../README.md) / ComponentChild

# Type Alias: ComponentChild

> **ComponentChild** = `string` \| `number` \| `Iterable`\<`ComponentChild`\> \| `Array`\<`ComponentChild`\> \| `object` \| [`JSXElement`](JSXElement.md) \| `NodeList` \| `ChildNode` \| `HTMLCollection` \| [`ShadowRootContainer`](ShadowRootContainer.md) \| `DocumentFragment` \| `Text` \| `Comment` \| `Node` \| `boolean` \| `null` \| `undefined`

Defined in: [types/jsx-namespace.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/types/jsx-namespace.d.ts)

A single child that can be rendered inside a JSX element.

Includes primitives (`string`/`number`), DOM nodes, iterables/arrays of
children, signal-like wrappers, shadow root containers, and the ignorable
`boolean`/`null`/`undefined` values (filtered similarly to React).

## Properties

### peek()

> **peek**: () => `ComponentChild`

#### Returns

`ComponentChild`

***

### subscribe()

> **subscribe**: (`cb`) => `void`

#### Parameters

##### cb

(`newValue`) => `void`

#### Returns

`void`

***

### value

> **value**: `ComponentChild`
