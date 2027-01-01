[@serenity-is/corelib](../README.md) / GridPageInit

# Function: ~~GridPageInit()~~

> **GridPageInit**\<`TGrid`, `P`\>(`__namedParameters`): `HTMLElement`

Defined in: [src/compat/layout.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/layout.ts)

Initializes a full-height grid page from a widget class and props object.
Compat shim for the legacy `GridPageInit` global; wraps initWidgetPage with `#GridDiv` as the default container.

## Type Parameters

### TGrid

`TGrid` *extends* [`Widget`](../classes/Widget.md)\<`P`\>

### P

`P`

## Parameters

### \_\_namedParameters

`object`

#### props?

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Optional widget properties passed to the widget constructor.

#### type

[`CreateWidgetParams`](../interfaces/CreateWidgetParams.md)\<`TGrid`, `P`\>\[`"type"`\]

The widget class to instantiate.

## Returns

`HTMLElement`

The root HTMLElement (`domNode`) of the initialized grid widget.

## Deprecated

Prefer calling `initWidgetPage` / `gridPageInit` directly or using the modern `Fluent` / widget APIs. Kept for backward compatibility with pre-corelib page scripts.
