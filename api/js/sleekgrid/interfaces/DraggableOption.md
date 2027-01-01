[@serenity-is/sleekgrid](../README.md) / DraggableOption

# Interface: DraggableOption

Defined in: [src/core/draggable.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/draggable.ts)

Options for the [Draggable](../functions/Draggable.md) helper.

## Properties

### allowDragFrom?

> `optional` **allowDragFrom**: `string`

When defined, dragging is only allowed when the mousedown target
matches this CSS selector (checked via `Element.matches()`).

***

### allowDragFromClosest?

> `optional` **allowDragFromClosest**: `string`

When defined, dragging is allowed when the mousedown target or one of its
closest ancestors matches this selector (checked via `Element.closest()`).

***

### containerElement?

> `optional` **containerElement**: `HTMLElement` \| `Document`

Container DOM element to listen for mousedown/touchstart on.
Defaults to `document.body` when omitted.

***

### onDrag()?

> `optional` **onDrag**: (`e`, `dd`) => `boolean` \| `void`

Invoked on every pointer move while dragging.

#### Parameters

##### e

`DragEvent`

Native drag/mouse event.

##### dd

[`DragPosition`](DragPosition.md)

Current drag position and range including live deltas.

#### Returns

`boolean` \| `void`

***

### onDragEnd()?

> `optional` **onDragEnd**: (`e`, `dd`) => `boolean` \| `void`

Invoked when the pointer is released after a drag has started.

#### Parameters

##### e

`DragEvent`

Native drag/mouse event.

##### dd

[`DragPosition`](DragPosition.md)

Final drag position and range.

#### Returns

`boolean` \| `void`

***

### onDragInit()?

> `optional` **onDragInit**: (`e`, `dd`) => `boolean` \| `void`

Invoked on mousedown before any dragging starts. Return `false` to cancel the drag.

#### Parameters

##### e

`DragEvent`

Native drag/mouse event.

##### dd

[`DragPosition`](DragPosition.md)

Current drag position and range.

#### Returns

`boolean` \| `void`

***

### onDragStart()?

> `optional` **onDragStart**: (`e`, `dd`) => `boolean` \| `void`

Invoked the first time the pointer moves after mousedown.

#### Parameters

##### e

`DragEvent`

Native drag/mouse event.

##### dd

[`DragPosition`](DragPosition.md)

Current drag position and range.

#### Returns

`boolean` \| `void`

***

### preventDragFromKeys?

> `optional` **preventDragFromKeys**: `Array`\<`"altKey"` \| `"ctrlKey"` \| `"metaKey"` \| `"shiftKey"`\>

Keys that, when pressed during the interaction, prevent draggable events from firing.
Defaults to `['ctrlKey', 'metaKey']` at the call site (e.g. prevents drag when Ctrl is held).
