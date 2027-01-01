[@serenity-is/corelib](../README.md) / PrefixedContext

# Class: PrefixedContext

Defined in: [src/ui/widgets/prefixedcontext.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/prefixedcontext.ts)

Provides a scoped context for resolving elements and widgets by an id prefix
within a given DOM node. Useful for panels and dialogs that need to look up
their child elements and widgets by short, prefix-relative ids.

## Constructors

### Constructor

> **new PrefixedContext**(`prefixOrWidget`, `context?`): `PrefixedContext`

Creates a new prefixed context.

#### Parameters

##### prefixOrWidget

`string` \| `object`

Either a string id prefix, or an object exposing
  `idPrefix` and `domNode` (such as a widget) from which the prefix and
  context are derived.

###### domNode

`HTMLElement`

###### idPrefix

`string`

##### context?

`HTMLElement`

Optional DOM node to scope lookups to; defaults to the
  `domNode` of `prefixOrWidget` when an object is provided.

#### Returns

`PrefixedContext`

## Properties

### context

> `readonly` **context**: `HTMLElement`

The DOM node that acts as the scope for lookups.

***

### idPrefix

> `readonly` **idPrefix**: `string`

The id prefix used to resolve child element ids.

## Methods

### byId()

> **byId**(`id`): [`Fluent`](../interfaces/Fluent.md)

Resolves an element by its prefix-relative id.

#### Parameters

##### id

`string`

The id relative to the context's id prefix.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../interfaces/Fluent.md) wrapper for the matching element, or an empty
  Fluent object if no element matches.

***

### initialize()

> `protected` **initialize**(): `void`

Hook for subclasses to perform additional initialization.

#### Returns

`void`

***

### w()

> **w**\<`TWidget`\>(`id`, `type`): `TWidget`

Resolves a widget by its prefix-relative id and expected type.

#### Type Parameters

##### TWidget

`TWidget`

#### Parameters

##### id

`string`

The id relative to the context's id prefix.

##### type

\{ new (...`args`): `TWidget`; \}

The widget type to look up.

#### Returns

`TWidget`

The matching widget instance.

#### Throws

When there is no such widget; the error tells so if the widget of the context, e.g. a dialog, defers its
  initialization and doesn't have its form yet.
