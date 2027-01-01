[@serenity-is/corelib](../README.md) / jsx

# Function: jsx()

Defined in: [../domwise/dist/index.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/dist/index.d.ts)

## Call Signature

> **jsx**\<`THtmlTag`, `TElement`\>(`type`, `props?`): `TElement`

Creates a JSX element. This is the automatic JSX factory used by the
compiler (imported as `jsx` and `jsxs`). Handles HTML/SVG/MathML elements
and custom function or class components.

When `type` is a string, a real DOM element is created (with namespace
auto-detection for SVG/MathML), props are assigned via `assignProps`, and
children are appended. `select[value]` signals are resolved and applied.
When `type` is a function/class, it is invoked or instantiated as a
component and the resulting node is returned. `defaultProps` are respected
and `ref` is forwarded via [setRef](setRef.md).

Unlike [createElement](createElement.md) / `h`, children are expected inside `props`
(`props.children`) rather than as rest arguments.

### Type Parameters

#### THtmlTag

`THtmlTag` *extends* keyof `HTMLElementTagNameMap` & keyof [`HTMLElementTags`](../interfaces/HTMLElementTags.md)

#### TElement

`TElement` *extends* `HTMLElementTagNameMap`\[`THtmlTag`\]

### Parameters

#### type

`THtmlTag`

HTML/SVG/MathML tag name or a component function/class.

#### props?

([`HTMLElementTags`](../interfaces/HTMLElementTags.md)\[`THtmlTag`\] & `Record`\<`DataKeys`, `string` \| `number`\>) \| `null`

Attributes/props for the element. Children are read from `props.children`; may be `null`.

### Returns

`TElement`

The created DOM node (or component render result).

## Call Signature

> **jsx**\<`TSVGTag`, `TElement`\>(`type`, `props?`): `TElement`

Creates a JSX element. This is the automatic JSX factory used by the
compiler (imported as `jsx` and `jsxs`). Handles HTML/SVG/MathML elements
and custom function or class components.

When `type` is a string, a real DOM element is created (with namespace
auto-detection for SVG/MathML), props are assigned via `assignProps`, and
children are appended. `select[value]` signals are resolved and applied.
When `type` is a function/class, it is invoked or instantiated as a
component and the resulting node is returned. `defaultProps` are respected
and `ref` is forwarded via [setRef](setRef.md).

Unlike [createElement](createElement.md) / `h`, children are expected inside `props`
(`props.children`) rather than as rest arguments.

### Type Parameters

#### TSVGTag

`TSVGTag` *extends* keyof `SVGElementTagNameMap` & keyof [`SVGElementTags`](../interfaces/SVGElementTags.md)

#### TElement

`TElement` *extends* `SVGElementTagNameMap`\[`TSVGTag`\]

### Parameters

#### type

`TSVGTag`

HTML/SVG/MathML tag name or a component function/class.

#### props?

([`SVGElementTags`](../interfaces/SVGElementTags.md)\[`TSVGTag`\] & `Record`\<`DataKeys`, `string` \| `number`\>) \| `null`

Attributes/props for the element. Children are read from `props.children`; may be `null`.

### Returns

`TElement`

The created DOM node (or component render result).

## Call Signature

> **jsx**(`type`, `props?`): [`JSXElement`](../type-aliases/JSXElement.md)

Creates a JSX element. This is the automatic JSX factory used by the
compiler (imported as `jsx` and `jsxs`). Handles HTML/SVG/MathML elements
and custom function or class components.

When `type` is a string, a real DOM element is created (with namespace
auto-detection for SVG/MathML), props are assigned via `assignProps`, and
children are appended. `select[value]` signals are resolved and applied.
When `type` is a function/class, it is invoked or instantiated as a
component and the resulting node is returned. `defaultProps` are respected
and `ref` is forwarded via [setRef](setRef.md).

Unlike [createElement](createElement.md) / `h`, children are expected inside `props`
(`props.children`) rather than as rest arguments.

### Parameters

#### type

`string`

HTML/SVG/MathML tag name or a component function/class.

#### props?

([`ElementAttributes`](../interfaces/ElementAttributes.md)\<[`JSXElement`](../type-aliases/JSXElement.md)\> & `Record`\<`DataKeys`, `string` \| `number`\>) \| `null`

Attributes/props for the element. Children are read from `props.children`; may be `null`.

### Returns

[`JSXElement`](../type-aliases/JSXElement.md)

The created DOM node (or component render result).

## Call Signature

> **jsx**\<`P`, `TElement`\>(`type`, `props?`): `TElement`

Creates a JSX element. This is the automatic JSX factory used by the
compiler (imported as `jsx` and `jsxs`). Handles HTML/SVG/MathML elements
and custom function or class components.

When `type` is a string, a real DOM element is created (with namespace
auto-detection for SVG/MathML), props are assigned via `assignProps`, and
children are appended. `select[value]` signals are resolved and applied.
When `type` is a function/class, it is invoked or instantiated as a
component and the resulting node is returned. `defaultProps` are respected
and `ref` is forwarded via [setRef](setRef.md).

Unlike [createElement](createElement.md) / `h`, children are expected inside `props`
(`props.children`) rather than as rest arguments.

### Type Parameters

#### P

`P` *extends* \{ \}

#### TElement

`TElement` *extends* [`JSXElement`](../type-aliases/JSXElement.md) = [`JSXElement`](../type-aliases/JSXElement.md)

### Parameters

#### type

[`ComponentType`](../type-aliases/ComponentType.md)\<`P`, `TElement`\>

HTML/SVG/MathML tag name or a component function/class.

#### props?

`P` & `object` \| `null`

Attributes/props for the element. Children are read from `props.children`; may be `null`.

##### children?

[`ComponentChildren`](../type-aliases/ComponentChildren.md)

##### ref?

[`Ref`](../type-aliases/Ref.md)\<`TElement`\>

### Returns

`TElement`

The created DOM node (or component render result).
