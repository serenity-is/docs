[@serenity-is/corelib](../README.md) / QuickFilter

# Interface: QuickFilter\<TWidget, P\>

Defined in: [src/ui/datagrid/quickfilter.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quickfilter.ts)

Definition for a single quick filter rendered in the grid toolbar.

## Type Parameters

### TWidget

`TWidget` *extends* [`Widget`](../classes/Widget.md)\<`P`\>

Widget type that provides the filter UI.

### P

`P`

Props/options type for the widget.

## Properties

### cssClass?

> `optional` **cssClass**: `string`

Extra CSS class applied to the filter item container.

***

### displayText()?

> `optional` **displayText**: (`w`, `label`) => `string`

Returns human-readable text for the active filter display.

#### Parameters

##### w

`TWidget`

##### label

`string`

#### Returns

`string`

***

### element()?

> `optional` **element**: (`e`) => `void`

Optional callback to customize the filter container element.

#### Parameters

##### e

[`Fluent`](Fluent.md)

#### Returns

`void`

***

### field?

> `optional` **field**: `string`

Field name associated with the quick filter.

***

### handler()?

> `optional` **handler**: (`h`) => `void`

Callback invoked when the list request is prepared; may mutate the request.

#### Parameters

##### h

[`QuickFilterArgs`](QuickFilterArgs.md)\<`TWidget`\>

#### Returns

`void`

***

### init()?

> `optional` **init**: (`w`) => `void`

Callback invoked after the widget instance is created for additional setup.

#### Parameters

##### w

`TWidget`

#### Returns

`void`

***

### loadState()?

> `optional` **loadState**: (`w`, `state`) => `void`

Restores persisted filter state into the widget.

#### Parameters

##### w

`TWidget`

##### state

`any`

#### Returns

`void`

***

### options?

> `optional` **options**: `P` & [`WidgetProps`](../type-aliases/WidgetProps.md)\<\{ \}\>

Options passed to the widget constructor; merged with [WidgetProps](../type-aliases/WidgetProps.md).

***

### pinned?

> `optional` **pinned**: `boolean`

When true, the filter stays visible while the bar is collapsed behind its "Filters" button, which it is when it
is narrow, e.g. on a phone, see [QuickFilterBarOptions.collapsible](QuickFilterBarOptions.md#collapsible).

***

### saveState()?

> `optional` **saveState**: (`w`) => `any`

Persists widget state for grid settings.

#### Parameters

##### w

`TWidget`

#### Returns

`any`

***

### separator?

> `optional` **separator**: `boolean`

When true, a visual separator is rendered before this filter.

***

### title?

> `optional` **title**: `string`

Title / label shown for the filter.

***

### type?

> `optional` **type**: \{ new (`options?`): `TWidget`; `prototype`: `TWidget`; \} \| `PromiseLike`\<\{ new (`options?`): `TWidget`; `prototype`: `TWidget`; \}\>

Widget constructor used to create the filter editor, or a promise for it when the type has to be loaded.
In that case a placeholder widget that only holds a value is used until the type is loaded, so
[handler](#handler), [loadState](#loadstate), [saveState](#savestate) and [displayText](#displaytext) may be called with it,
while [element](#element) and [init](#init) are only called for the actual widget.
