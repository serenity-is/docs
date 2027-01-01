[@serenity-is/corelib](../README.md) / CascadedWidgetLink

# Class: CascadedWidgetLink\<TParent\>

Defined in: [src/ui/editors/cascadedwidgetlink.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/cascadedwidgetlink.ts)

Links a widget to a parent widget so that it reacts to the parent's changes,
typically used for cascading select editors.

## Type Parameters

### TParent

`TParent` *extends* [`Widget`](Widget.md)\<`any`\>

The parent widget type.

## Constructors

### Constructor

> **new CascadedWidgetLink**\<`TParent`\>(`parentType`, `widget`, `parentChange`): `CascadedWidgetLink`\<`TParent`\>

Creates a cascaded widget link.

#### Parameters

##### parentType

\{ new (...`args`): `TParent`; \}

Constructor of the parent widget type.

##### widget

[`Widget`](Widget.md)\<`any`\>

The child widget to link.

##### parentChange

(`p1`) => `void`

Callback invoked when the parent changes.

#### Returns

`CascadedWidgetLink`\<`TParent`\>

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

## Methods

### bind()

> **bind**(): `TParent`

Binds the link to the parent widget and subscribes to its change event.

#### Returns

`TParent`

The parent widget, or null if not found.

***

### bindLate()

> **bindLate**(): `void`

Binds to a parent that was created after the widget, whose value the widget doesn't know yet.

#### Returns

`void`

***

### get\_parentID()

> **get\_parentID**(): `string`

Returns the parent element id.

#### Returns

`string`

The parent id.

***

### set\_parentID()

> **set\_parentID**(`value`): `void`

Sets the parent element id and rebinds the link.

#### Parameters

##### value

`string`

The parent id.

#### Returns

`void`

***

### unbind()

> **unbind**(): `HTMLElement` \| `null`

Unbinds the link from the parent widget.

#### Returns

`HTMLElement` \| `null`

The parent node, or null.
