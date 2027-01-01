[@serenity-is/domwise](../README.md) / ElementAttributes

# Interface: ElementAttributes\<T\>

Defined in: [types/jsx-elements.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/types/jsx-elements.d.ts)

Global `Element` + `Node` interface keys, shared by all tags regardless of their namespace:

1. That's `keys` that are defined BY ALL `HTMLElement/SVGElement/MathMLElement` interfaces.
2. Includes `keys` defined by `Element` and `Node` interfaces.

## Extends

- [`CustomDomAttributes`](CustomDomAttributes.md)\<`T`\>
- `DirectiveAttributes`
- `DirectiveFunctionAttributes`\<`T`\>
- `PropAttributes`
- `OnAttributes`\<`T`\>
- `EventHandlersElement`\<`T`\>
- `AriaAttributes`
- `CapturePhaseEventHandlers`\<`T`\>

## Type Parameters

### T

`T`

## Properties

### aria-activedescendant?

> `optional` **aria-activedescendant**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the currently active element when DOM focus is on a composite widget, textbox,
group, or application.

***

### aria-atomic?

> `optional` **aria-atomic**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates whether assistive technologies will present all, or only parts of, the changed
region based on the change notifications defined by the aria-relevant attribute.

***

### aria-autocomplete?

> `optional` **aria-autocomplete**: [`PropValue`](../type-aliases/PropValue.md)\<`"none"` \| `"inline"` \| `"list"` \| `"both"` \| `RemoveAttribute`\>

Indicates whether inputting text could trigger display of one or more predictions of the
user's intended value for an input and specifies how predictions would be presented if they
are made.

***

### aria-braillelabel?

> `optional` **aria-braillelabel**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Similar to the global aria-label. Defines a string value that labels the current element,
which is intended to be converted into Braille.

#### See

aria-label.

***

### aria-brailleroledescription?

> `optional` **aria-brailleroledescription**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a human-readable, author-localized abbreviated description for the role of an element
intended to be converted into Braille. Braille is not a one-to-one transliteration of letters
and numbers, but rather it includes various abbreviations, contractions, and characters that
represent words (known as logograms).

Instead of converting long role descriptions to Braille, the aria-brailleroledescription
attribute allows for providing an abbreviated version of the aria-roledescription value,
which is a human-readable, author-localized description for the role of an element, for
improved user experience with braille interfaces.

#### See

aria-roledescription.

***

### aria-busy?

> `optional` **aria-busy**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates an element is being modified and that assistive technologies MAY want to wait until
the modifications are complete before exposing them to the user.

***

### aria-checked?

> `optional` **aria-checked**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `"mixed"` \| `RemoveAttribute`\>

Indicates the current "checked" state of checkboxes, radio buttons, and other widgets.

#### See

aria-pressed

aria-selected.

***

### aria-colcount?

> `optional` **aria-colcount**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the total number of columns in a table, grid, or treegrid.

#### See

aria-colindex.

***

### aria-colindex?

> `optional` **aria-colindex**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines an element's column index or position with respect to the total number of columns
within a table, grid, or treegrid.

#### See

aria-colcount

aria-colspan.

***

### aria-colindextext?

> `optional` **aria-colindextext**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines a human-readable text alternative of the numeric aria-colindex.

***

### aria-colspan?

> `optional` **aria-colspan**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the number of columns spanned by a cell or gridcell within a table, grid, or
treegrid.

#### See

aria-colindex

aria-rowspan.

***

### aria-controls?

> `optional` **aria-controls**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element (or elements) whose contents or presence are controlled by the current
element.

#### See

aria-owns.

***

### aria-current?

> `optional` **aria-current**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `"page"` \| `"step"` \| `"location"` \| `"date"` \| `"time"` \| `RemoveAttribute`\>

Indicates the element that represents the current item within a container or set of related
elements.

***

### aria-describedby?

> `optional` **aria-describedby**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element (or elements) that describes the object.

#### See

aria-labelledby

***

### aria-description?

> `optional` **aria-description**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a string value that describes or annotates the current element.

#### See

aria-describedby

***

### aria-details?

> `optional` **aria-details**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element that provides a detailed, extended description for the object.

#### See

aria-describedby.

***

### aria-disabled?

> `optional` **aria-disabled**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates that the element is perceivable but disabled, so it is not editable or otherwise
operable.

#### See

aria-hidden

aria-readonly.

***

### ~~aria-dropeffect?~~

> `optional` **aria-dropeffect**: [`PropValue`](../type-aliases/PropValue.md)\<`"none"` \| `"copy"` \| `"execute"` \| `"link"` \| `"move"` \| `"popup"` \| `RemoveAttribute`\>

Indicates what functions can be performed when a dragged object is released on the drop
target.

#### Deprecated

In ARIA 1.1

***

### aria-errormessage?

> `optional` **aria-errormessage**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element that provides an error message for the object.

#### See

aria-invalid

aria-describedby.

***

### aria-expanded?

> `optional` **aria-expanded**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates whether the element, or another grouping element it controls, is currently expanded
or collapsed.

***

### aria-flowto?

> `optional` **aria-flowto**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the next element (or elements) in an alternate reading order of content which, at
the user's discretion, allows assistive technology to override the general default of reading
in document source order.

***

### ~~aria-grabbed?~~

> `optional` **aria-grabbed**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates an element's "grabbed" state in a drag-and-drop operation.

#### Deprecated

In ARIA 1.1

***

### aria-haspopup?

> `optional` **aria-haspopup**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `"menu"` \| `"listbox"` \| `"tree"` \| `"grid"` \| `"dialog"` \| `RemoveAttribute`\>

Indicates the availability and type of interactive popup element, such as menu or dialog,
that can be triggered by an element.

***

### aria-hidden?

> `optional` **aria-hidden**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates whether the element is exposed to an accessibility API.

#### See

aria-disabled.

***

### aria-invalid?

> `optional` **aria-invalid**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `"grammar"` \| `"spelling"` \| `RemoveAttribute`\>

Indicates the entered value does not conform to the format expected by the application.

#### See

aria-errormessage.

***

### aria-keyshortcuts?

> `optional` **aria-keyshortcuts**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Indicates keyboard shortcuts that an author has implemented to activate or give focus to an
element.

***

### aria-label?

> `optional` **aria-label**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a string value that labels the current element.

#### See

aria-labelledby.

***

### aria-labelledby?

> `optional` **aria-labelledby**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element (or elements) that labels the current element.

#### See

aria-describedby.

***

### aria-level?

> `optional` **aria-level**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the hierarchical level of an element within a structure.

***

### aria-live?

> `optional` **aria-live**: [`PropValue`](../type-aliases/PropValue.md)\<`"off"` \| `"assertive"` \| `"polite"` \| `RemoveAttribute`\>

Indicates that an element will be updated, and describes the types of updates the user
agents, assistive technologies, and user can expect from the live region.

***

### aria-modal?

> `optional` **aria-modal**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates whether an element is modal when displayed.

***

### aria-multiline?

> `optional` **aria-multiline**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates whether a text box accepts multiple lines of input or only a single line.

***

### aria-multiselectable?

> `optional` **aria-multiselectable**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates that the user may select more than one item from the current selectable
descendants.

***

### aria-orientation?

> `optional` **aria-orientation**: [`PropValue`](../type-aliases/PropValue.md)\<`"horizontal"` \| `"vertical"` \| `RemoveAttribute`\>

Indicates whether the element's orientation is horizontal, vertical, or unknown/ambiguous.

***

### aria-owns?

> `optional` **aria-owns**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies an element (or elements) in order to define a visual, functional, or contextual
parent/child relationship between DOM elements where the DOM hierarchy cannot be used to
represent the relationship.

#### See

aria-controls.

***

### aria-placeholder?

> `optional` **aria-placeholder**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a short hint (a word or short phrase) intended to aid the user with data entry when
the control has no value. A hint could be a sample value or a brief description of the
expected format.

***

### aria-posinset?

> `optional` **aria-posinset**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines an element's number or position in the current set of listitems or treeitems. Not
required if all elements in the set are present in the DOM.

#### See

aria-setsize.

***

### aria-pressed?

> `optional` **aria-pressed**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `"mixed"` \| `RemoveAttribute`\>

Indicates the current "pressed" state of toggle buttons.

#### See

aria-checked

aria-selected.

***

### aria-readonly?

> `optional` **aria-readonly**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates that the element is not editable, but is otherwise operable.

#### See

aria-disabled.

***

### aria-relevant?

> `optional` **aria-relevant**: [`PropValue`](../type-aliases/PropValue.md)\<`"additions"` \| `"additions removals"` \| `"additions text"` \| `"all"` \| `"removals"` \| `"removals additions"` \| `"removals text"` \| `"text"` \| `"text additions"` \| `"text removals"` \| `RemoveAttribute`\>

Indicates what notifications the user agent will trigger when the accessibility tree within a
live region is modified.

#### See

aria-atomic.

***

### aria-required?

> `optional` **aria-required**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates that user input is required on the element before a form may be submitted.

***

### aria-roledescription?

> `optional` **aria-roledescription**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a human-readable, author-localized description for the role of an element.

***

### aria-rowcount?

> `optional` **aria-rowcount**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the total number of rows in a table, grid, or treegrid.

#### See

aria-rowindex.

***

### aria-rowindex?

> `optional` **aria-rowindex**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines an element's row index or position with respect to the total number of rows within a
table, grid, or treegrid.

#### See

aria-rowcount

aria-rowspan.

***

### aria-rowindextext?

> `optional` **aria-rowindextext**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines a human-readable text alternative of aria-rowindex.

***

### aria-rowspan?

> `optional` **aria-rowspan**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the number of rows spanned by a cell or gridcell within a table, grid, or treegrid.

#### See

aria-rowindex

aria-colspan.

***

### aria-selected?

> `optional` **aria-selected**: [`PropValue`](../type-aliases/PropValue.md)\<`EnumeratedPseudoBoolean` \| `RemoveAttribute`\>

Indicates the current "selected" state of various widgets.

#### See

aria-checked

aria-pressed.

***

### aria-setsize?

> `optional` **aria-setsize**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the number of items in the current set of listitems or treeitems. Not required if all
elements in the set are present in the DOM.

#### See

aria-posinset.

***

### aria-sort?

> `optional` **aria-sort**: [`PropValue`](../type-aliases/PropValue.md)\<`"none"` \| `"ascending"` \| `"descending"` \| `"other"` \| `RemoveAttribute`\>

Indicates if items in a table or grid are sorted in ascending or descending order.

***

### aria-valuemax?

> `optional` **aria-valuemax**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the maximum allowed value for a range widget.

***

### aria-valuemin?

> `optional` **aria-valuemin**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the minimum allowed value for a range widget.

***

### aria-valuenow?

> `optional` **aria-valuenow**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

Defines the current value for a range widget.

#### See

aria-valuetext.

***

### aria-valuetext?

> `optional` **aria-valuetext**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines the human readable text alternative of aria-valuenow for a range widget.

***

### autofocus?

> `optional` **autofocus**: [`PropValue`](../type-aliases/PropValue.md)\<`BooleanAttribute` \| `RemoveAttribute`\>

***

### class?

> `optional` **class**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| [`ClassNames`](../type-aliases/ClassNames.md) \| `RemoveAttribute`\> \| \{ \[`key`: `string`\]: [`PropValue`](../type-aliases/PropValue.md)\<`boolean` \| `RemoveAttribute`\>; \}

***

### className?

> `optional` **className**: `ElementAttributes`\<`T`\>\[`"class"`\]

Defined in: [types/custom-attributes.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/types/custom-attributes.d.ts)

***

### elementtiming?

> `optional` **elementtiming**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

***

### id?

> `optional` **id**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

***

### namespaceURI?

> `optional` **namespaceURI**: `string`

***

### nonce?

> `optional` **nonce**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

***

### onAbort?

> `optional` **onAbort**: `EventHandlerUnion`\<`T`, `UIEvent`\>

***

### onAnimationCancel?

> `optional` **onAnimationCancel**: `EventHandlerUnion`\<`T`, `AnimationEvent`\>

***

### onAnimationEnd?

> `optional` **onAnimationEnd**: `EventHandlerUnion`\<`T`, `AnimationEvent`\>

***

### onAnimationIteration?

> `optional` **onAnimationIteration**: `EventHandlerUnion`\<`T`, `AnimationEvent`\>

***

### onAnimationStart?

> `optional` **onAnimationStart**: `EventHandlerUnion`\<`T`, `AnimationEvent`\>

***

### onAuxClick?

> `optional` **onAuxClick**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onBeforeCopy?

> `optional` **onBeforeCopy**: `EventHandlerUnion`\<`T`, `ClipboardEvent`\>

***

### onBeforeCut?

> `optional` **onBeforeCut**: `EventHandlerUnion`\<`T`, `ClipboardEvent`\>

***

### onBeforeInput?

> `optional` **onBeforeInput**: `InputEventHandlerUnion`\<`T`, `InputEvent`\>

***

### onBeforeMatch?

> `optional` **onBeforeMatch**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onBeforePaste?

> `optional` **onBeforePaste**: `EventHandlerUnion`\<`T`, `ClipboardEvent`\>

***

### onBeforeToggle?

> `optional` **onBeforeToggle**: `EventHandlerUnion`\<`T`, `ToggleEvent`\>

***

### onBeforeXRSelect?

> `optional` **onBeforeXRSelect**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onBlur?

> `optional` **onBlur**: `FocusEventHandlerUnion`\<`T`, `FocusEvent`\>

***

### onCancel?

> `optional` **onCancel**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onCanPlay?

> `optional` **onCanPlay**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onCanPlayThrough?

> `optional` **onCanPlayThrough**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onChange?

> `optional` **onChange**: `ChangeEventHandlerUnion`\<`T`, `Event`\>

***

### onClick?

> `optional` **onClick**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onClickCapture?

> `optional` **onClickCapture**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onClose?

> `optional` **onClose**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onCommand?

> `optional` **onCommand**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onCompositionEnd?

> `optional` **onCompositionEnd**: `EventHandlerUnion`\<`T`, `CompositionEvent`\>

***

### onCompositionStart?

> `optional` **onCompositionStart**: `EventHandlerUnion`\<`T`, `CompositionEvent`\>

***

### onCompositionUpdate?

> `optional` **onCompositionUpdate**: `EventHandlerUnion`\<`T`, `CompositionEvent`\>

***

### onContentVisibilityAutoStateChange?

> `optional` **onContentVisibilityAutoStateChange**: `EventHandlerUnion`\<`T`, `ContentVisibilityAutoStateChangeEvent`\>

***

### onContextLost?

> `optional` **onContextLost**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onContextMenu?

> `optional` **onContextMenu**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onContextRestored?

> `optional` **onContextRestored**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onCopy?

> `optional` **onCopy**: `EventHandlerUnion`\<`T`, `ClipboardEvent`\>

***

### onCueChange?

> `optional` **onCueChange**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onCut?

> `optional` **onCut**: `EventHandlerUnion`\<`T`, `ClipboardEvent`\>

***

### onDblClick?

> `optional` **onDblClick**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onDblClickCapture?

> `optional` **onDblClickCapture**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onDoubleClick?

> `optional` **onDoubleClick**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onDoubleClickCapture?

> `optional` **onDoubleClickCapture**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onDrag?

> `optional` **onDrag**: `EventHandlerUnion`\<`T`, `DragEvent`\>

***

### onDragEnd?

> `optional` **onDragEnd**: `EventHandlerUnion`\<`T`, `DragEvent`\>

***

### onDragEnter?

> `optional` **onDragEnter**: `EventHandlerUnion`\<`T`, `DragEvent`\>

***

### onDragExit?

> `optional` **onDragExit**: `EventHandlerUnion`\<`T`, `DragEvent`\>

***

### onDragLeave?

> `optional` **onDragLeave**: `EventHandlerUnion`\<`T`, `DragEvent`\>

***

### onDragOver?

> `optional` **onDragOver**: `EventHandlerUnion`\<`T`, `DragEvent`\>

***

### onDragStart?

> `optional` **onDragStart**: `EventHandlerUnion`\<`T`, `DragEvent`\>

***

### onDrop?

> `optional` **onDrop**: `EventHandlerUnion`\<`T`, `DragEvent`\>

***

### onDurationChange?

> `optional` **onDurationChange**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onEmptied?

> `optional` **onEmptied**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onEnded?

> `optional` **onEnded**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onError?

> `optional` **onError**: `EventHandlerUnion`\<`T`, `ErrorEvent`\>

***

### onFocus?

> `optional` **onFocus**: `FocusEventHandlerUnion`\<`T`, `FocusEvent`\>

***

### onFocusIn?

> `optional` **onFocusIn**: `FocusEventHandlerUnion`\<`T`, `FocusEvent`\>

***

### onFocusOut?

> `optional` **onFocusOut**: `FocusEventHandlerUnion`\<`T`, `FocusEvent`\>

***

### onFormData?

> `optional` **onFormData**: `EventHandlerUnion`\<`T`, `FormDataEvent`\>

***

### onFullscreenChange?

> `optional` **onFullscreenChange**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onFullscreenError?

> `optional` **onFullscreenError**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onGotPointerCapture?

> `optional` **onGotPointerCapture**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onInput?

> `optional` **onInput**: `InputEventHandlerUnion`\<`T`, `InputEvent`\>

***

### onInvalid?

> `optional` **onInvalid**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onKeyDown?

> `optional` **onKeyDown**: `EventHandlerUnion`\<`T`, `KeyboardEvent`\>

***

### onKeyPress?

> `optional` **onKeyPress**: `EventHandlerUnion`\<`T`, `KeyboardEvent`\>

***

### onKeyUp?

> `optional` **onKeyUp**: `EventHandlerUnion`\<`T`, `KeyboardEvent`\>

***

### onLoad?

> `optional` **onLoad**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onLoadedData?

> `optional` **onLoadedData**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onLoadedMetadata?

> `optional` **onLoadedMetadata**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onLoadStart?

> `optional` **onLoadStart**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onLostPointerCapture?

> `optional` **onLostPointerCapture**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onMouseDown?

> `optional` **onMouseDown**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onMouseEnter?

> `optional` **onMouseEnter**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onMouseLeave?

> `optional` **onMouseLeave**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onMouseMove?

> `optional` **onMouseMove**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onMouseOut?

> `optional` **onMouseOut**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onMouseOver?

> `optional` **onMouseOver**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onMouseUp?

> `optional` **onMouseUp**: `EventHandlerUnion`\<`T`, `MouseEvent`\>

***

### onPaste?

> `optional` **onPaste**: `EventHandlerUnion`\<`T`, `ClipboardEvent`\>

***

### onPause?

> `optional` **onPause**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onPlay?

> `optional` **onPlay**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onPlaying?

> `optional` **onPlaying**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onPointerCancel?

> `optional` **onPointerCancel**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onPointerDown?

> `optional` **onPointerDown**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onPointerEnter?

> `optional` **onPointerEnter**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onPointerLeave?

> `optional` **onPointerLeave**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onPointerMove?

> `optional` **onPointerMove**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onPointerOut?

> `optional` **onPointerOut**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onPointerOver?

> `optional` **onPointerOver**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onPointerRawUpdate?

> `optional` **onPointerRawUpdate**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onPointerUp?

> `optional` **onPointerUp**: `EventHandlerUnion`\<`T`, `PointerEvent`\>

***

### onProgress?

> `optional` **onProgress**: `EventHandlerUnion`\<`T`, `ProgressEvent`\>

***

### onRateChange?

> `optional` **onRateChange**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onReset?

> `optional` **onReset**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onResize?

> `optional` **onResize**: `EventHandlerUnion`\<`T`, `UIEvent`\>

***

### onScroll?

> `optional` **onScroll**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onScrollEnd?

> `optional` **onScrollEnd**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onScrollSnapChange?

> `optional` **onScrollSnapChange**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onScrollSnapChanging?

> `optional` **onScrollSnapChanging**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onSecurityPolicyViolation?

> `optional` **onSecurityPolicyViolation**: `EventHandlerUnion`\<`T`, `SecurityPolicyViolationEvent`\>

***

### onSeeked?

> `optional` **onSeeked**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onSeeking?

> `optional` **onSeeking**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onSelect?

> `optional` **onSelect**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onSelectionChange?

> `optional` **onSelectionChange**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onSelectStart?

> `optional` **onSelectStart**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onSlotChange?

> `optional` **onSlotChange**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onStalled?

> `optional` **onStalled**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onSubmit?

> `optional` **onSubmit**: `EventHandlerUnion`\<`T`, `SubmitEvent`\>

***

### onSuspend?

> `optional` **onSuspend**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onTimeUpdate?

> `optional` **onTimeUpdate**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onToggle?

> `optional` **onToggle**: `EventHandlerUnion`\<`T`, `ToggleEvent`\>

***

### onTouchCancel?

> `optional` **onTouchCancel**: `EventHandlerUnion`\<`T`, `TouchEvent`\>

***

### onTouchEnd?

> `optional` **onTouchEnd**: `EventHandlerUnion`\<`T`, `TouchEvent`\>

***

### onTouchMove?

> `optional` **onTouchMove**: `EventHandlerUnion`\<`T`, `TouchEvent`\>

***

### onTouchStart?

> `optional` **onTouchStart**: `EventHandlerUnion`\<`T`, `TouchEvent`\>

***

### onTransitionCancel?

> `optional` **onTransitionCancel**: `EventHandlerUnion`\<`T`, `TransitionEvent`\>

***

### onTransitionEnd?

> `optional` **onTransitionEnd**: `EventHandlerUnion`\<`T`, `TransitionEvent`\>

***

### onTransitionRun?

> `optional` **onTransitionRun**: `EventHandlerUnion`\<`T`, `TransitionEvent`\>

***

### onTransitionStart?

> `optional` **onTransitionStart**: `EventHandlerUnion`\<`T`, `TransitionEvent`\>

***

### onVolumeChange?

> `optional` **onVolumeChange**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onWaiting?

> `optional` **onWaiting**: `EventHandlerUnion`\<`T`, `Event`\>

***

### onWheel?

> `optional` **onWheel**: `EventHandlerUnion`\<`T`, `WheelEvent`\>

***

### part?

> `optional` **part**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

***

### role?

> `optional` **role**: [`PropValue`](../type-aliases/PropValue.md)\<`"alert"` \| `"alertdialog"` \| `"application"` \| `"article"` \| `"banner"` \| `"button"` \| `"cell"` \| `"checkbox"` \| `"columnheader"` \| `"combobox"` \| `"complementary"` \| `"contentinfo"` \| `"definition"` \| `"dialog"` \| `"directory"` \| `"document"` \| `"feed"` \| `"figure"` \| `"form"` \| `"grid"` \| `"gridcell"` \| `"group"` \| `"heading"` \| `"img"` \| `"link"` \| `"list"` \| `"listbox"` \| `"listitem"` \| `"log"` \| `"main"` \| `"marquee"` \| `"math"` \| `"menu"` \| `"menubar"` \| `"menuitem"` \| `"menuitemcheckbox"` \| `"menuitemradio"` \| `"meter"` \| `"navigation"` \| `"none"` \| `"note"` \| `"option"` \| `"presentation"` \| `"progressbar"` \| `"radio"` \| `"radiogroup"` \| `"region"` \| `"row"` \| `"rowgroup"` \| `"rowheader"` \| `"scrollbar"` \| `"search"` \| `"searchbox"` \| `"separator"` \| `"slider"` \| `"spinbutton"` \| `"status"` \| `"switch"` \| `"tab"` \| `"table"` \| `"tablist"` \| `"tabpanel"` \| `"term"` \| `"textbox"` \| `"timer"` \| `"toolbar"` \| `"tooltip"` \| `"tree"` \| `"treegrid"` \| `"treeitem"` \| `RemoveAttribute`\>

***

### slot?

> `optional` **slot**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

***

### style?

> `optional` **style**: [`PropValue`](../type-aliases/PropValue.md)\<`CSSProperties` \| `CSSProperties`[] \| `string` \| `RemoveAttribute`\>

***

### tabindex?

> `optional` **tabindex**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

***

### tabIndex?

> `optional` **tabIndex**: [`PropValue`](../type-aliases/PropValue.md)\<`number` \| `string` \| `RemoveAttribute`\>

***

### textContent?

> `optional` **textContent**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number`\>

## Inherited Members

From [`CustomDomAttributes`](CustomDomAttributes.md): [`children`](CustomDomAttributes.md#children), [`dangerouslySetInnerHTML`](CustomDomAttributes.md#dangerouslysetinnerhtml), [`on`](CustomDomAttributes.md#on), [`onCapture`](CustomDomAttributes.md#oncapture), [`ref`](CustomDomAttributes.md#ref)

From `CapturePhaseEventHandlers`\<`T`\>: `onAbortCapture`, `onAnimationCancelCapture`, `onAnimationEndCapture`, `onAnimationIterationCapture`, `onAnimationStartCapture`, `onAuxClickCapture`, `onBeforeCopyCapture`, `onBeforeCutCapture`, `onBeforeInputCapture`, `onBeforeMatchCapture`, `onBeforePasteCapture`, `onBeforeToggleCapture`, `onBeforeXRSelectCapture`, `onBlurCapture`, `onCancelCapture`, `onCanPlayCapture`, `onCanPlayThroughCapture`, `onChangeCapture`, `onCloseCapture`, `onCommandCapture`, `onCompositionEndCapture`, `onCompositionStartCapture`, `onCompositionUpdateCapture`, `onContentVisibilityAutoStateChangeCapture`, `onContextLostCapture`, `onContextMenuCapture`, `onContextRestoredCapture`, `onCopyCapture`, `onCueChangeCapture`, `onCutCapture`, `onDragCapture`, `onDragEndCapture`, `onDragEnterCapture`, `onDragExitCapture`, `onDragLeaveCapture`, `onDragOverCapture`, `onDragStartCapture`, `onDropCapture`, `onDurationChangeCapture`, `onEmptiedCapture`, `onEndedCapture`, `onErrorCapture`, `onFocusCapture`, `onFocusInCapture`, `onFocusOutCapture`, `onFormDataCapture`, `onFullscreenChangeCapture`, `onFullscreenErrorCapture`, `onGotPointerCaptureCapture`, `onInputCapture`, `onInvalidCapture`, `onKeyDownCapture`, `onKeyPressCapture`, `onKeyUpCapture`, `onLoadCapture`, `onLoadedDataCapture`, `onLoadedMetadataCapture`, `onLoadStartCapture`, `onLostPointerCaptureCapture`, `onMouseDownCapture`, `onMouseEnterCapture`, `onMouseLeaveCapture`, `onMouseMoveCapture`, `onMouseOutCapture`, `onMouseOverCapture`, `onMouseUpCapture`, `onPasteCapture`, `onPauseCapture`, `onPlayCapture`, `onPlayingCapture`, `onPointerCancelCapture`, `onPointerDownCapture`, `onPointerEnterCapture`, `onPointerLeaveCapture`, `onPointerMoveCapture`, `onPointerOutCapture`, `onPointerOverCapture`, `onPointerRawUpdateCapture`, `onPointerUpCapture`, `onProgressCapture`, `onRateChangeCapture`, `onResetCapture`, `onResizeCapture`, `onScrollCapture`, `onScrollEndCapture`, `onScrollSnapChangeCapture`, `onScrollSnapChangingCapture`, `onSecurityPolicyViolationCapture`, `onSeekedCapture`, `onSeekingCapture`, `onSelectCapture`, `onSelectionChangeCapture`, `onSelectStartCapture`, `onSlotChangeCapture`, `onStalledCapture`, `onSubmitCapture`, `onSuspendCapture`, `onTimeUpdateCapture`, `onToggleCapture`, `onTouchCancelCapture`, `onTouchEndCapture`, `onTouchMoveCapture`, `onTouchStartCapture`, `onTransitionCancelCapture`, `onTransitionEndCapture`, `onTransitionRunCapture`, `onTransitionStartCapture`, `onVolumeChangeCapture`, `onWaitingCapture`, `onWheelCapture`
