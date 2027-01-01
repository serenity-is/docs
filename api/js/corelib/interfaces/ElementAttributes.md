[@serenity-is/corelib](../README.md) / ElementAttributes

# Interface: ElementAttributes\<T\>

Defined in: [../domwise/dist/index.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/dist/index.d.ts)

Global `Element` + `Node` interface keys, shared by all tags regardless of their namespace:

1. That's `keys` that are defined BY ALL `HTMLElement/SVGElement/MathMLElement` interfaces.
2. Includes `keys` defined by `Element` and `Node` interfaces.

## Extends

- `CapturePhaseEventHandlers`\<`T`\>.[`CustomDomAttributes`](CustomDomAttributes.md)\<`T`\>.`DirectiveAttributes`.`DirectiveFunctionAttributes`\<`T`\>.`PropAttributes`.`OnAttributes`\<`T`\>.`EventHandlersElement`\<`T`\>.`AriaAttributes`

## Type Parameters

### T

`T`

## Properties

### aria-activedescendant?

> `optional` **aria-activedescendant**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Identifies the currently active element when DOM focus is on a composite widget, textbox,
group, or application.

***

### aria-atomic?

> `optional` **aria-atomic**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates whether assistive technologies will present all, or only parts of, the changed
region based on the change notifications defined by the aria-relevant attribute.

***

### aria-autocomplete?

> `optional` **aria-autocomplete**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"none"` \| `"list"` \| `"inline"` \| `"both"`\>

Indicates whether inputting text could trigger display of one or more predictions of the
user's intended value for an input and specifies how predictions would be presented if they
are made.

***

### aria-braillelabel?

> `optional` **aria-braillelabel**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Similar to the global aria-label. Defines a string value that labels the current element,
which is intended to be converted into Braille.

#### See

aria-label.

***

### aria-brailleroledescription?

> `optional` **aria-brailleroledescription**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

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

> `optional` **aria-busy**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates an element is being modified and that assistive technologies MAY want to wait until
the modifications are complete before exposing them to the user.

***

### aria-checked?

> `optional` **aria-checked**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean` \| `"mixed"`\>

Indicates the current "checked" state of checkboxes, radio buttons, and other widgets.

#### See

 - aria-pressed
 - aria-selected.

***

### aria-colcount?

> `optional` **aria-colcount**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the total number of columns in a table, grid, or treegrid.

#### See

aria-colindex.

***

### aria-colindex?

> `optional` **aria-colindex**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines an element's column index or position with respect to the total number of columns
within a table, grid, or treegrid.

#### See

 - aria-colcount
 - aria-colspan.

***

### aria-colindextext?

> `optional` **aria-colindextext**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines a human-readable text alternative of the numeric aria-colindex.

***

### aria-colspan?

> `optional` **aria-colspan**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the number of columns spanned by a cell or gridcell within a table, grid, or
treegrid.

#### See

 - aria-colindex
 - aria-rowspan.

***

### aria-controls?

> `optional` **aria-controls**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Identifies the element (or elements) whose contents or presence are controlled by the current
element.

#### See

aria-owns.

***

### aria-current?

> `optional` **aria-current**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"time"` \| `EnumeratedPseudoBoolean` \| `"page"` \| `"date"` \| `"step"` \| `"location"`\>

Indicates the element that represents the current item within a container or set of related
elements.

***

### aria-describedby?

> `optional` **aria-describedby**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Identifies the element (or elements) that describes the object.

#### See

aria-labelledby

***

### aria-description?

> `optional` **aria-description**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Defines a string value that describes or annotates the current element.

#### See

aria-describedby

***

### aria-details?

> `optional` **aria-details**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Identifies the element that provides a detailed, extended description for the object.

#### See

aria-describedby.

***

### aria-disabled?

> `optional` **aria-disabled**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates that the element is perceivable but disabled, so it is not editable or otherwise
operable.

#### See

 - aria-hidden
 - aria-readonly.

***

### ~~aria-dropeffect?~~

> `optional` **aria-dropeffect**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"link"` \| `"none"` \| `"copy"` \| `"move"` \| `"execute"` \| `"popup"`\>

Indicates what functions can be performed when a dragged object is released on the drop
target.

#### Deprecated

In ARIA 1.1

***

### aria-errormessage?

> `optional` **aria-errormessage**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Identifies the element that provides an error message for the object.

#### See

 - aria-invalid
 - aria-describedby.

***

### aria-expanded?

> `optional` **aria-expanded**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates whether the element, or another grouping element it controls, is currently expanded
or collapsed.

***

### aria-flowto?

> `optional` **aria-flowto**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Identifies the next element (or elements) in an alternate reading order of content which, at
the user's discretion, allows assistive technology to override the general default of reading
in document source order.

***

### ~~aria-grabbed?~~

> `optional` **aria-grabbed**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates an element's "grabbed" state in a drag-and-drop operation.

#### Deprecated

In ARIA 1.1

***

### aria-haspopup?

> `optional` **aria-haspopup**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"dialog"` \| `"menu"` \| `"tree"` \| `EnumeratedPseudoBoolean` \| `"grid"` \| `"listbox"`\>

Indicates the availability and type of interactive popup element, such as menu or dialog,
that can be triggered by an element.

***

### aria-hidden?

> `optional` **aria-hidden**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates whether the element is exposed to an accessibility API.

#### See

aria-disabled.

***

### aria-invalid?

> `optional` **aria-invalid**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean` \| `"grammar"` \| `"spelling"`\>

Indicates the entered value does not conform to the format expected by the application.

#### See

aria-errormessage.

***

### aria-keyshortcuts?

> `optional` **aria-keyshortcuts**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Indicates keyboard shortcuts that an author has implemented to activate or give focus to an
element.

***

### aria-label?

> `optional` **aria-label**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Defines a string value that labels the current element.

#### See

aria-labelledby.

***

### aria-labelledby?

> `optional` **aria-labelledby**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Identifies the element (or elements) that labels the current element.

#### See

aria-describedby.

***

### aria-level?

> `optional` **aria-level**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the hierarchical level of an element within a structure.

***

### aria-live?

> `optional` **aria-live**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"off"` \| `"polite"` \| `"assertive"`\>

Indicates that an element will be updated, and describes the types of updates the user
agents, assistive technologies, and user can expect from the live region.

***

### aria-modal?

> `optional` **aria-modal**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates whether an element is modal when displayed.

***

### aria-multiline?

> `optional` **aria-multiline**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates whether a text box accepts multiple lines of input or only a single line.

***

### aria-multiselectable?

> `optional` **aria-multiselectable**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates that the user may select more than one item from the current selectable
descendants.

***

### aria-orientation?

> `optional` **aria-orientation**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"horizontal"` \| `"vertical"`\>

Indicates whether the element's orientation is horizontal, vertical, or unknown/ambiguous.

***

### aria-owns?

> `optional` **aria-owns**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Identifies an element (or elements) in order to define a visual, functional, or contextual
parent/child relationship between DOM elements where the DOM hierarchy cannot be used to
represent the relationship.

#### See

aria-controls.

***

### aria-placeholder?

> `optional` **aria-placeholder**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Defines a short hint (a word or short phrase) intended to aid the user with data entry when
the control has no value. A hint could be a sample value or a brief description of the
expected format.

***

### aria-posinset?

> `optional` **aria-posinset**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines an element's number or position in the current set of listitems or treeitems. Not
required if all elements in the set are present in the DOM.

#### See

aria-setsize.

***

### aria-pressed?

> `optional` **aria-pressed**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean` \| `"mixed"`\>

Indicates the current "pressed" state of toggle buttons.

#### See

 - aria-checked
 - aria-selected.

***

### aria-readonly?

> `optional` **aria-readonly**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates that the element is not editable, but is otherwise operable.

#### See

aria-disabled.

***

### aria-relevant?

> `optional` **aria-relevant**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"text"` \| `"all"` \| `"additions"` \| `"additions removals"` \| `"additions text"` \| `"removals"` \| `"removals additions"` \| `"removals text"` \| `"text additions"` \| `"text removals"`\>

Indicates what notifications the user agent will trigger when the accessibility tree within a
live region is modified.

#### See

aria-atomic.

***

### aria-required?

> `optional` **aria-required**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates that user input is required on the element before a form may be submitted.

***

### aria-roledescription?

> `optional` **aria-roledescription**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Defines a human-readable, author-localized description for the role of an element.

***

### aria-rowcount?

> `optional` **aria-rowcount**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the total number of rows in a table, grid, or treegrid.

#### See

aria-rowindex.

***

### aria-rowindex?

> `optional` **aria-rowindex**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines an element's row index or position with respect to the total number of rows within a
table, grid, or treegrid.

#### See

 - aria-rowcount
 - aria-rowspan.

***

### aria-rowindextext?

> `optional` **aria-rowindextext**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines a human-readable text alternative of aria-rowindex.

***

### aria-rowspan?

> `optional` **aria-rowspan**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the number of rows spanned by a cell or gridcell within a table, grid, or treegrid.

#### See

 - aria-rowindex
 - aria-colspan.

***

### aria-selected?

> `optional` **aria-selected**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `EnumeratedPseudoBoolean`\>

Indicates the current "selected" state of various widgets.

#### See

 - aria-checked
 - aria-pressed.

***

### aria-setsize?

> `optional` **aria-setsize**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the number of items in the current set of listitems or treeitems. Not required if all
elements in the set are present in the DOM.

#### See

aria-posinset.

***

### aria-sort?

> `optional` **aria-sort**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"none"` \| `"descending"` \| `"ascending"` \| `"other"`\>

Indicates if items in a table or grid are sorted in ascending or descending order.

***

### aria-valuemax?

> `optional` **aria-valuemax**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the maximum allowed value for a range widget.

***

### aria-valuemin?

> `optional` **aria-valuemin**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the minimum allowed value for a range widget.

***

### aria-valuenow?

> `optional` **aria-valuenow**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

Defines the current value for a range widget.

#### See

aria-valuetext.

***

### aria-valuetext?

> `optional` **aria-valuetext**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

Defines the human readable text alternative of aria-valuenow for a range widget.

***

### autofocus?

> `optional` **autofocus**: [`PropValue`](../type-aliases/PropValue.md)\<`BooleanAttribute`\>

***

### children?

> `optional` **children**: [`ComponentChildren`](../type-aliases/ComponentChildren.md)

Child nodes / JSX children for the element.

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`children`](CustomDomAttributes.md#children)

***

### class?

> `optional` **class**: [`PropValue`](../type-aliases/PropValue.md)\<[`ClassNames`](../type-aliases/ClassNames.md)\> \| \{\[`key`: `string`\]: [`PropValue`](../type-aliases/PropValue.md)\<`boolean`\>; \}

***

### className?

> `optional` **className**: [`PropValue`](../type-aliases/PropValue.md)\<[`ClassNames`](../type-aliases/ClassNames.md)\> \| \{\[`key`: `string`\]: [`PropValue`](../type-aliases/PropValue.md)\<`boolean`\>; \}

***

### dangerouslySetInnerHTML?

> `optional` **dangerouslySetInnerHTML**: `object`

Raw HTML to assign via `innerHTML`. Use with caution — content is not escaped.

#### \_\_html

> **\_\_html**: `string`

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`dangerouslySetInnerHTML`](CustomDomAttributes.md#dangerouslysetinnerhtml)

***

### elementtiming?

> `optional` **elementtiming**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

***

### id?

> `optional` **id**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

***

### namespaceURI?

> `optional` **namespaceURI**: `string`

***

### nonce?

> `optional` **nonce**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

***

### on?

> `optional` **on**: `Record`\<`string`, `Function`\>

Compatibility event map for `on*` handlers (jsx-dom / React style).

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`on`](CustomDomAttributes.md#on)

***

### onAbort?

> `optional` **onAbort**: `EventHandler`\<`T`, `UIEvent`\>

***

### onAbortCapture?

> `optional` **onAbortCapture**: `EventHandler`\<`T`, `UIEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onAbortCapture`

***

### onAnimationCancel?

> `optional` **onAnimationCancel**: `EventHandler`\<`T`, `AnimationEvent`\>

***

### onAnimationCancelCapture?

> `optional` **onAnimationCancelCapture**: `EventHandler`\<`T`, `AnimationEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onAnimationCancelCapture`

***

### onAnimationEnd?

> `optional` **onAnimationEnd**: `EventHandler`\<`T`, `AnimationEvent`\>

***

### onAnimationEndCapture?

> `optional` **onAnimationEndCapture**: `EventHandler`\<`T`, `AnimationEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onAnimationEndCapture`

***

### onAnimationIteration?

> `optional` **onAnimationIteration**: `EventHandler`\<`T`, `AnimationEvent`\>

***

### onAnimationIterationCapture?

> `optional` **onAnimationIterationCapture**: `EventHandler`\<`T`, `AnimationEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onAnimationIterationCapture`

***

### onAnimationStart?

> `optional` **onAnimationStart**: `EventHandler`\<`T`, `AnimationEvent`\>

***

### onAnimationStartCapture?

> `optional` **onAnimationStartCapture**: `EventHandler`\<`T`, `AnimationEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onAnimationStartCapture`

***

### onAuxClick?

> `optional` **onAuxClick**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onAuxClickCapture?

> `optional` **onAuxClickCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onAuxClickCapture`

***

### onBeforeCopy?

> `optional` **onBeforeCopy**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onBeforeCopyCapture?

> `optional` **onBeforeCopyCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onBeforeCopyCapture`

***

### onBeforeCut?

> `optional` **onBeforeCut**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onBeforeCutCapture?

> `optional` **onBeforeCutCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onBeforeCutCapture`

***

### onBeforeInput?

> `optional` **onBeforeInput**: `InputEventHandler`\<`T`, `InputEvent`\>

***

### onBeforeInputCapture?

> `optional` **onBeforeInputCapture**: `InputEventHandler`\<`T`, `InputEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onBeforeInputCapture`

***

### onBeforeMatch?

> `optional` **onBeforeMatch**: `EventHandler`\<`T`, `Event`\>

***

### onBeforeMatchCapture?

> `optional` **onBeforeMatchCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onBeforeMatchCapture`

***

### onBeforePaste?

> `optional` **onBeforePaste**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onBeforePasteCapture?

> `optional` **onBeforePasteCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onBeforePasteCapture`

***

### onBeforeToggle?

> `optional` **onBeforeToggle**: `EventHandler`\<`T`, `ToggleEvent`\>

***

### onBeforeToggleCapture?

> `optional` **onBeforeToggleCapture**: `EventHandler`\<`T`, `ToggleEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onBeforeToggleCapture`

***

### onBeforeXRSelect?

> `optional` **onBeforeXRSelect**: `EventHandler`\<`T`, `Event`\>

***

### onBeforeXRSelectCapture?

> `optional` **onBeforeXRSelectCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onBeforeXRSelectCapture`

***

### onBlur?

> `optional` **onBlur**: `FocusEventHandler`\<`T`, `FocusEvent`\>

***

### onBlurCapture?

> `optional` **onBlurCapture**: `FocusEventHandler`\<`T`, `FocusEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onBlurCapture`

***

### onCancel?

> `optional` **onCancel**: `EventHandler`\<`T`, `Event`\>

***

### onCancelCapture?

> `optional` **onCancelCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onCancelCapture`

***

### onCanPlay?

> `optional` **onCanPlay**: `EventHandler`\<`T`, `Event`\>

***

### onCanPlayCapture?

> `optional` **onCanPlayCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onCanPlayCapture`

***

### onCanPlayThrough?

> `optional` **onCanPlayThrough**: `EventHandler`\<`T`, `Event`\>

***

### onCanPlayThroughCapture?

> `optional` **onCanPlayThroughCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onCanPlayThroughCapture`

***

### onCapture?

> `optional` **onCapture**: `Record`\<`string`, `Function`\>

Compatibility event map for capture-phase handlers.

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`onCapture`](CustomDomAttributes.md#oncapture)

***

### onChange?

> `optional` **onChange**: `ChangeEventHandler`\<`T`, `Event`\>

***

### onChangeCapture?

> `optional` **onChangeCapture**: `ChangeEventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onChangeCapture`

***

### onClick?

> `optional` **onClick**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onClickCapture?

> `optional` **onClickCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Overrides

`CapturePhaseEventHandlers.onClickCapture`

***

### onClose?

> `optional` **onClose**: `EventHandler`\<`T`, `Event`\>

***

### onCloseCapture?

> `optional` **onCloseCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onCloseCapture`

***

### onCommand?

> `optional` **onCommand**: `EventHandler`\<`T`, `Event`\>

***

### onCommandCapture?

> `optional` **onCommandCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onCommandCapture`

***

### onCompositionEnd?

> `optional` **onCompositionEnd**: `EventHandler`\<`T`, `CompositionEvent`\>

***

### onCompositionEndCapture?

> `optional` **onCompositionEndCapture**: `EventHandler`\<`T`, `CompositionEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onCompositionEndCapture`

***

### onCompositionStart?

> `optional` **onCompositionStart**: `EventHandler`\<`T`, `CompositionEvent`\>

***

### onCompositionStartCapture?

> `optional` **onCompositionStartCapture**: `EventHandler`\<`T`, `CompositionEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onCompositionStartCapture`

***

### onCompositionUpdate?

> `optional` **onCompositionUpdate**: `EventHandler`\<`T`, `CompositionEvent`\>

***

### onCompositionUpdateCapture?

> `optional` **onCompositionUpdateCapture**: `EventHandler`\<`T`, `CompositionEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onCompositionUpdateCapture`

***

### onContentVisibilityAutoStateChange?

> `optional` **onContentVisibilityAutoStateChange**: `EventHandler`\<`T`, `ContentVisibilityAutoStateChangeEvent`\>

***

### onContentVisibilityAutoStateChangeCapture?

> `optional` **onContentVisibilityAutoStateChangeCapture**: `EventHandler`\<`T`, `ContentVisibilityAutoStateChangeEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onContentVisibilityAutoStateChangeCapture`

***

### onContextLost?

> `optional` **onContextLost**: `EventHandler`\<`T`, `Event`\>

***

### onContextLostCapture?

> `optional` **onContextLostCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onContextLostCapture`

***

### onContextMenu?

> `optional` **onContextMenu**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onContextMenuCapture?

> `optional` **onContextMenuCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onContextMenuCapture`

***

### onContextRestored?

> `optional` **onContextRestored**: `EventHandler`\<`T`, `Event`\>

***

### onContextRestoredCapture?

> `optional` **onContextRestoredCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onContextRestoredCapture`

***

### onCopy?

> `optional` **onCopy**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onCopyCapture?

> `optional` **onCopyCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onCopyCapture`

***

### onCueChange?

> `optional` **onCueChange**: `EventHandler`\<`T`, `Event`\>

***

### onCueChangeCapture?

> `optional` **onCueChangeCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onCueChangeCapture`

***

### onCut?

> `optional` **onCut**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onCutCapture?

> `optional` **onCutCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onCutCapture`

***

### onDblClick?

> `optional` **onDblClick**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onDblClickCapture?

> `optional` **onDblClickCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Overrides

`CapturePhaseEventHandlers.onDblClickCapture`

***

### onDoubleClick?

> `optional` **onDoubleClick**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onDoubleClickCapture?

> `optional` **onDoubleClickCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onDrag?

> `optional` **onDrag**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragCapture?

> `optional` **onDragCapture**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onDragCapture`

***

### onDragEnd?

> `optional` **onDragEnd**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragEndCapture?

> `optional` **onDragEndCapture**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onDragEndCapture`

***

### onDragEnter?

> `optional` **onDragEnter**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragEnterCapture?

> `optional` **onDragEnterCapture**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onDragEnterCapture`

***

### onDragExit?

> `optional` **onDragExit**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragExitCapture?

> `optional` **onDragExitCapture**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onDragExitCapture`

***

### onDragLeave?

> `optional` **onDragLeave**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragLeaveCapture?

> `optional` **onDragLeaveCapture**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onDragLeaveCapture`

***

### onDragOver?

> `optional` **onDragOver**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragOverCapture?

> `optional` **onDragOverCapture**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onDragOverCapture`

***

### onDragStart?

> `optional` **onDragStart**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragStartCapture?

> `optional` **onDragStartCapture**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onDragStartCapture`

***

### onDrop?

> `optional` **onDrop**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDropCapture?

> `optional` **onDropCapture**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onDropCapture`

***

### onDurationChange?

> `optional` **onDurationChange**: `EventHandler`\<`T`, `Event`\>

***

### onDurationChangeCapture?

> `optional` **onDurationChangeCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onDurationChangeCapture`

***

### onEmptied?

> `optional` **onEmptied**: `EventHandler`\<`T`, `Event`\>

***

### onEmptiedCapture?

> `optional` **onEmptiedCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onEmptiedCapture`

***

### onEnded?

> `optional` **onEnded**: `EventHandler`\<`T`, `Event`\>

***

### onEndedCapture?

> `optional` **onEndedCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onEndedCapture`

***

### onError?

> `optional` **onError**: `EventHandler`\<`T`, `ErrorEvent`\>

***

### onErrorCapture?

> `optional` **onErrorCapture**: `EventHandler`\<`T`, `ErrorEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onErrorCapture`

***

### onFocus?

> `optional` **onFocus**: `FocusEventHandler`\<`T`, `FocusEvent`\>

***

### onFocusCapture?

> `optional` **onFocusCapture**: `FocusEventHandler`\<`T`, `FocusEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onFocusCapture`

***

### onFocusIn?

> `optional` **onFocusIn**: `FocusEventHandler`\<`T`, `FocusEvent`\>

***

### onFocusInCapture?

> `optional` **onFocusInCapture**: `FocusEventHandler`\<`T`, `FocusEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onFocusInCapture`

***

### onFocusOut?

> `optional` **onFocusOut**: `FocusEventHandler`\<`T`, `FocusEvent`\>

***

### onFocusOutCapture?

> `optional` **onFocusOutCapture**: `FocusEventHandler`\<`T`, `FocusEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onFocusOutCapture`

***

### onFormData?

> `optional` **onFormData**: `EventHandler`\<`T`, `FormDataEvent`\>

***

### onFormDataCapture?

> `optional` **onFormDataCapture**: `EventHandler`\<`T`, `FormDataEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onFormDataCapture`

***

### onFullscreenChange?

> `optional` **onFullscreenChange**: `EventHandler`\<`T`, `Event`\>

***

### onFullscreenChangeCapture?

> `optional` **onFullscreenChangeCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onFullscreenChangeCapture`

***

### onFullscreenError?

> `optional` **onFullscreenError**: `EventHandler`\<`T`, `Event`\>

***

### onFullscreenErrorCapture?

> `optional` **onFullscreenErrorCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onFullscreenErrorCapture`

***

### onGotPointerCapture?

> `optional` **onGotPointerCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onGotPointerCaptureCapture?

> `optional` **onGotPointerCaptureCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onGotPointerCaptureCapture`

***

### onInput?

> `optional` **onInput**: `InputEventHandler`\<`T`, `InputEvent`\>

***

### onInputCapture?

> `optional` **onInputCapture**: `InputEventHandler`\<`T`, `InputEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onInputCapture`

***

### onInvalid?

> `optional` **onInvalid**: `EventHandler`\<`T`, `Event`\>

***

### onInvalidCapture?

> `optional` **onInvalidCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onInvalidCapture`

***

### onKeyDown?

> `optional` **onKeyDown**: `EventHandler`\<`T`, `KeyboardEvent`\>

***

### onKeyDownCapture?

> `optional` **onKeyDownCapture**: `EventHandler`\<`T`, `KeyboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onKeyDownCapture`

***

### onKeyPress?

> `optional` **onKeyPress**: `EventHandler`\<`T`, `KeyboardEvent`\>

***

### onKeyPressCapture?

> `optional` **onKeyPressCapture**: `EventHandler`\<`T`, `KeyboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onKeyPressCapture`

***

### onKeyUp?

> `optional` **onKeyUp**: `EventHandler`\<`T`, `KeyboardEvent`\>

***

### onKeyUpCapture?

> `optional` **onKeyUpCapture**: `EventHandler`\<`T`, `KeyboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onKeyUpCapture`

***

### onLoad?

> `optional` **onLoad**: `EventHandler`\<`T`, `Event`\>

***

### onLoadCapture?

> `optional` **onLoadCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onLoadCapture`

***

### onLoadedData?

> `optional` **onLoadedData**: `EventHandler`\<`T`, `Event`\>

***

### onLoadedDataCapture?

> `optional` **onLoadedDataCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onLoadedDataCapture`

***

### onLoadedMetadata?

> `optional` **onLoadedMetadata**: `EventHandler`\<`T`, `Event`\>

***

### onLoadedMetadataCapture?

> `optional` **onLoadedMetadataCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onLoadedMetadataCapture`

***

### onLoadStart?

> `optional` **onLoadStart**: `EventHandler`\<`T`, `Event`\>

***

### onLoadStartCapture?

> `optional` **onLoadStartCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onLoadStartCapture`

***

### onLostPointerCapture?

> `optional` **onLostPointerCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onLostPointerCaptureCapture?

> `optional` **onLostPointerCaptureCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onLostPointerCaptureCapture`

***

### onMouseDown?

> `optional` **onMouseDown**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseDownCapture?

> `optional` **onMouseDownCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onMouseDownCapture`

***

### onMouseEnter?

> `optional` **onMouseEnter**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseEnterCapture?

> `optional` **onMouseEnterCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onMouseEnterCapture`

***

### onMouseLeave?

> `optional` **onMouseLeave**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseLeaveCapture?

> `optional` **onMouseLeaveCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onMouseLeaveCapture`

***

### onMouseMove?

> `optional` **onMouseMove**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseMoveCapture?

> `optional` **onMouseMoveCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onMouseMoveCapture`

***

### onMouseOut?

> `optional` **onMouseOut**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseOutCapture?

> `optional` **onMouseOutCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onMouseOutCapture`

***

### onMouseOver?

> `optional` **onMouseOver**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseOverCapture?

> `optional` **onMouseOverCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onMouseOverCapture`

***

### onMouseUp?

> `optional` **onMouseUp**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseUpCapture?

> `optional` **onMouseUpCapture**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onMouseUpCapture`

***

### onPaste?

> `optional` **onPaste**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onPasteCapture?

> `optional` **onPasteCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPasteCapture`

***

### onPause?

> `optional` **onPause**: `EventHandler`\<`T`, `Event`\>

***

### onPauseCapture?

> `optional` **onPauseCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onPauseCapture`

***

### onPlay?

> `optional` **onPlay**: `EventHandler`\<`T`, `Event`\>

***

### onPlayCapture?

> `optional` **onPlayCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onPlayCapture`

***

### onPlaying?

> `optional` **onPlaying**: `EventHandler`\<`T`, `Event`\>

***

### onPlayingCapture?

> `optional` **onPlayingCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onPlayingCapture`

***

### onPointerCancel?

> `optional` **onPointerCancel**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerCancelCapture?

> `optional` **onPointerCancelCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerCancelCapture`

***

### onPointerDown?

> `optional` **onPointerDown**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerDownCapture?

> `optional` **onPointerDownCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerDownCapture`

***

### onPointerEnter?

> `optional` **onPointerEnter**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerEnterCapture?

> `optional` **onPointerEnterCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerEnterCapture`

***

### onPointerLeave?

> `optional` **onPointerLeave**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerLeaveCapture?

> `optional` **onPointerLeaveCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerLeaveCapture`

***

### onPointerMove?

> `optional` **onPointerMove**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerMoveCapture?

> `optional` **onPointerMoveCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerMoveCapture`

***

### onPointerOut?

> `optional` **onPointerOut**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerOutCapture?

> `optional` **onPointerOutCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerOutCapture`

***

### onPointerOver?

> `optional` **onPointerOver**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerOverCapture?

> `optional` **onPointerOverCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerOverCapture`

***

### onPointerRawUpdate?

> `optional` **onPointerRawUpdate**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerRawUpdateCapture?

> `optional` **onPointerRawUpdateCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerRawUpdateCapture`

***

### onPointerUp?

> `optional` **onPointerUp**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerUpCapture?

> `optional` **onPointerUpCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onPointerUpCapture`

***

### onProgress?

> `optional` **onProgress**: `EventHandler`\<`T`, `ProgressEvent`\<`EventTarget`\>\>

***

### onProgressCapture?

> `optional` **onProgressCapture**: `EventHandler`\<`T`, `ProgressEvent`\<`EventTarget`\>\>

#### Inherited from

`CapturePhaseEventHandlers.onProgressCapture`

***

### onRateChange?

> `optional` **onRateChange**: `EventHandler`\<`T`, `Event`\>

***

### onRateChangeCapture?

> `optional` **onRateChangeCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onRateChangeCapture`

***

### onReset?

> `optional` **onReset**: `EventHandler`\<`T`, `Event`\>

***

### onResetCapture?

> `optional` **onResetCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onResetCapture`

***

### onResize?

> `optional` **onResize**: `EventHandler`\<`T`, `UIEvent`\>

***

### onResizeCapture?

> `optional` **onResizeCapture**: `EventHandler`\<`T`, `UIEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onResizeCapture`

***

### onScroll?

> `optional` **onScroll**: `EventHandler`\<`T`, `Event`\>

***

### onScrollCapture?

> `optional` **onScrollCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onScrollCapture`

***

### onScrollEnd?

> `optional` **onScrollEnd**: `EventHandler`\<`T`, `Event`\>

***

### onScrollEndCapture?

> `optional` **onScrollEndCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onScrollEndCapture`

***

### onScrollSnapChange?

> `optional` **onScrollSnapChange**: `EventHandler`\<`T`, `Event`\>

***

### onScrollSnapChangeCapture?

> `optional` **onScrollSnapChangeCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onScrollSnapChangeCapture`

***

### onScrollSnapChanging?

> `optional` **onScrollSnapChanging**: `EventHandler`\<`T`, `Event`\>

***

### onScrollSnapChangingCapture?

> `optional` **onScrollSnapChangingCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onScrollSnapChangingCapture`

***

### onSecurityPolicyViolation?

> `optional` **onSecurityPolicyViolation**: `EventHandler`\<`T`, `SecurityPolicyViolationEvent`\>

***

### onSecurityPolicyViolationCapture?

> `optional` **onSecurityPolicyViolationCapture**: `EventHandler`\<`T`, `SecurityPolicyViolationEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onSecurityPolicyViolationCapture`

***

### onSeeked?

> `optional` **onSeeked**: `EventHandler`\<`T`, `Event`\>

***

### onSeekedCapture?

> `optional` **onSeekedCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onSeekedCapture`

***

### onSeeking?

> `optional` **onSeeking**: `EventHandler`\<`T`, `Event`\>

***

### onSeekingCapture?

> `optional` **onSeekingCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onSeekingCapture`

***

### onSelect?

> `optional` **onSelect**: `EventHandler`\<`T`, `Event`\>

***

### onSelectCapture?

> `optional` **onSelectCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onSelectCapture`

***

### onSelectionChange?

> `optional` **onSelectionChange**: `EventHandler`\<`T`, `Event`\>

***

### onSelectionChangeCapture?

> `optional` **onSelectionChangeCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onSelectionChangeCapture`

***

### onSelectStart?

> `optional` **onSelectStart**: `EventHandler`\<`T`, `Event`\>

***

### onSelectStartCapture?

> `optional` **onSelectStartCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onSelectStartCapture`

***

### onSlotChange?

> `optional` **onSlotChange**: `EventHandler`\<`T`, `Event`\>

***

### onSlotChangeCapture?

> `optional` **onSlotChangeCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onSlotChangeCapture`

***

### onStalled?

> `optional` **onStalled**: `EventHandler`\<`T`, `Event`\>

***

### onStalledCapture?

> `optional` **onStalledCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onStalledCapture`

***

### onSubmit?

> `optional` **onSubmit**: `EventHandler`\<`T`, `SubmitEvent`\>

***

### onSubmitCapture?

> `optional` **onSubmitCapture**: `EventHandler`\<`T`, `SubmitEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onSubmitCapture`

***

### onSuspend?

> `optional` **onSuspend**: `EventHandler`\<`T`, `Event`\>

***

### onSuspendCapture?

> `optional` **onSuspendCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onSuspendCapture`

***

### onTimeUpdate?

> `optional` **onTimeUpdate**: `EventHandler`\<`T`, `Event`\>

***

### onTimeUpdateCapture?

> `optional` **onTimeUpdateCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onTimeUpdateCapture`

***

### onToggle?

> `optional` **onToggle**: `EventHandler`\<`T`, `ToggleEvent`\>

***

### onToggleCapture?

> `optional` **onToggleCapture**: `EventHandler`\<`T`, `ToggleEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onToggleCapture`

***

### onTouchCancel?

> `optional` **onTouchCancel**: `EventHandler`\<`T`, `TouchEvent`\>

***

### onTouchCancelCapture?

> `optional` **onTouchCancelCapture**: `EventHandler`\<`T`, `TouchEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onTouchCancelCapture`

***

### onTouchEnd?

> `optional` **onTouchEnd**: `EventHandler`\<`T`, `TouchEvent`\>

***

### onTouchEndCapture?

> `optional` **onTouchEndCapture**: `EventHandler`\<`T`, `TouchEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onTouchEndCapture`

***

### onTouchMove?

> `optional` **onTouchMove**: `EventHandler`\<`T`, `TouchEvent`\>

***

### onTouchMoveCapture?

> `optional` **onTouchMoveCapture**: `EventHandler`\<`T`, `TouchEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onTouchMoveCapture`

***

### onTouchStart?

> `optional` **onTouchStart**: `EventHandler`\<`T`, `TouchEvent`\>

***

### onTouchStartCapture?

> `optional` **onTouchStartCapture**: `EventHandler`\<`T`, `TouchEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onTouchStartCapture`

***

### onTransitionCancel?

> `optional` **onTransitionCancel**: `EventHandler`\<`T`, `TransitionEvent`\>

***

### onTransitionCancelCapture?

> `optional` **onTransitionCancelCapture**: `EventHandler`\<`T`, `TransitionEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onTransitionCancelCapture`

***

### onTransitionEnd?

> `optional` **onTransitionEnd**: `EventHandler`\<`T`, `TransitionEvent`\>

***

### onTransitionEndCapture?

> `optional` **onTransitionEndCapture**: `EventHandler`\<`T`, `TransitionEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onTransitionEndCapture`

***

### onTransitionRun?

> `optional` **onTransitionRun**: `EventHandler`\<`T`, `TransitionEvent`\>

***

### onTransitionRunCapture?

> `optional` **onTransitionRunCapture**: `EventHandler`\<`T`, `TransitionEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onTransitionRunCapture`

***

### onTransitionStart?

> `optional` **onTransitionStart**: `EventHandler`\<`T`, `TransitionEvent`\>

***

### onTransitionStartCapture?

> `optional` **onTransitionStartCapture**: `EventHandler`\<`T`, `TransitionEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onTransitionStartCapture`

***

### onVolumeChange?

> `optional` **onVolumeChange**: `EventHandler`\<`T`, `Event`\>

***

### onVolumeChangeCapture?

> `optional` **onVolumeChangeCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onVolumeChangeCapture`

***

### onWaiting?

> `optional` **onWaiting**: `EventHandler`\<`T`, `Event`\>

***

### onWaitingCapture?

> `optional` **onWaitingCapture**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`CapturePhaseEventHandlers.onWaitingCapture`

***

### onWheel?

> `optional` **onWheel**: `EventHandler`\<`T`, `WheelEvent`\>

***

### onWheelCapture?

> `optional` **onWheelCapture**: `EventHandler`\<`T`, `WheelEvent`\>

#### Inherited from

`CapturePhaseEventHandlers.onWheelCapture`

***

### part?

> `optional` **part**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

***

### ref?

> `optional` **ref**: [`Ref`](../type-aliases/Ref.md)\<`T`\>

Ref object or callback that receives the created DOM node.

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`ref`](CustomDomAttributes.md#ref)

***

### role?

> `optional` **role**: [`PropValue`](../type-aliases/PropValue.md)\<`false` \| `"search"` \| `"link"` \| `"dialog"` \| `"article"` \| `"button"` \| `"figure"` \| `"form"` \| `"img"` \| `"main"` \| `"menu"` \| `"meter"` \| `"option"` \| `"table"` \| `"switch"` \| `"math"` \| `"marquee"` \| `"menuitem"` \| `"none"` \| `"heading"` \| `"list"` \| `"tree"` \| `"alert"` \| `"grid"` \| `"radio"` \| `"checkbox"` \| `"document"` \| `"radiogroup"` \| `"alertdialog"` \| `"application"` \| `"banner"` \| `"cell"` \| `"columnheader"` \| `"combobox"` \| `"complementary"` \| `"contentinfo"` \| `"definition"` \| `"directory"` \| `"feed"` \| `"gridcell"` \| `"group"` \| `"listbox"` \| `"listitem"` \| `"log"` \| `"menubar"` \| `"menuitemcheckbox"` \| `"menuitemradio"` \| `"navigation"` \| `"note"` \| `"presentation"` \| `"progressbar"` \| `"region"` \| `"row"` \| `"rowgroup"` \| `"rowheader"` \| `"scrollbar"` \| `"searchbox"` \| `"separator"` \| `"slider"` \| `"spinbutton"` \| `"status"` \| `"tab"` \| `"tablist"` \| `"tabpanel"` \| `"term"` \| `"textbox"` \| `"timer"` \| `"toolbar"` \| `"tooltip"` \| `"treegrid"` \| `"treeitem"`\>

***

### slot?

> `optional` **slot**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false`\>

***

### style?

> `optional` **style**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false` \| [`StyleProperties`](../type-aliases/StyleProperties.md) \| [`StyleProperties`](../type-aliases/StyleProperties.md)[]\>

***

### tabindex?

> `optional` **tabindex**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

***

### tabIndex?

> `optional` **tabIndex**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `false`\>

***

### textContent?

> `optional` **textContent**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number`\>

