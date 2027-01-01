[@serenity-is/corelib](../README.md) / getWidgetFrom

# Function: getWidgetFrom()

> **getWidgetFrom**\<`TWidget`\>(`element`, `type?`, `context?`): `TWidget`

Defined in: [src/ui/widgets/widgetutils.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widgetutils.ts)

Finds a widget associated with an element, throwing an error if none is
found.

## Type Parameters

### TWidget

`TWidget`

## Parameters

### element

`ArrayLike`\<`HTMLElement`\> \| `Element` \| `string`

The element (or selector/array-like) to search.

### type?

\{ new (...`args`): `TWidget`; \}

Optional widget type to filter by.

### context?

`HTMLElement`

Optional DOM node used to resolve a selector.

## Returns

`TWidget`

The matching widget.
