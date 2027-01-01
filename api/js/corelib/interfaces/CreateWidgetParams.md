[@serenity-is/corelib](../README.md) / CreateWidgetParams

# Interface: CreateWidgetParams\<TWidget, P\>

Defined in: [src/ui/widgets/widget.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts)

Parameters for [Widget.create](../classes/Widget.md#create).

## Type Parameters

### TWidget

`TWidget` *extends* [`Widget`](../classes/Widget.md)\<`P`\>

The widget type to create.

### P

`P`

The widget's options type.

## Properties

### container?

> `optional` **container**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The container to append the widget's element to.

***

### element()?

> `optional` **element**: (`e`) => `void`

Callback invoked with the created element.

#### Parameters

##### e

[`Fluent`](Fluent.md)

#### Returns

`void`

***

### init()?

> `optional` **init**: (`w`) => `void`

Callback invoked after the widget is initialized.

#### Parameters

##### w

`TWidget`

#### Returns

`void`

***

### options?

> `optional` **options**: `P` & [`WidgetProps`](../type-aliases/WidgetProps.md)\<\{ \}\>

The options to pass to the widget.

***

### type?

> `optional` **type**: \{ new (`options?`): `TWidget`; `prototype`: `TWidget`; \}

The widget type to instantiate.
