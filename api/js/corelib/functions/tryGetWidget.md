[@serenity-is/corelib](../README.md) / tryGetWidget

# Function: tryGetWidget()

> **tryGetWidget**\<`TWidget`\>(`element`, `type?`): `TWidget`

Defined in: [src/ui/widgets/widgetutils.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widgetutils.ts)

Tries to find a widget associated with an element, optionally filtering by
type.

## Type Parameters

### TWidget

`TWidget`

## Parameters

### element

`Element` \| `ArrayLike`\<`HTMLElement`\> \| `string`

The element (or selector/array-like) to search.

### type?

\{ new (...`args`): `TWidget`; \}

Optional widget type to filter by; when omitted, the first
  associated widget is returned.

## Returns

`TWidget`

The matching widget, or null if none is found.
