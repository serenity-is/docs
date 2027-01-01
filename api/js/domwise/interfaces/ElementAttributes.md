[@serenity-is/domwise](../README.md) / ElementAttributes

# Interface: ElementAttributes\<T\>

Defined in: [types/jsx-elements.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/types/jsx-elements.d.ts)

Global `Element` + `Node` interface keys, shared by all tags regardless of their namespace:

1. That's `keys` that are defined BY ALL `HTMLElement/SVGElement/MathMLElement` interfaces.
2. Includes `keys` defined by `Element` and `Node` interfaces.

## Extends

- [`CustomDomAttributes`](CustomDomAttributes.md)\<`T`\>.`DirectiveAttributes`.`DirectiveFunctionAttributes`\<`T`\>.`PropAttributes`.`OnAttributes`\<`T`\>.`EventHandlersElement`\<`T`\>.`AriaAttributes`.`CapturePhaseEventHandlers`\<`T`\>

## Type Parameters

### T

`T`

## Properties

### aria-activedescendant?

> `optional` **aria-activedescendant**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the currently active element when DOM focus is on a composite widget, textbox,
group, or application.

#### Inherited from

`AriaAttributes.aria-activedescendant`

***

### aria-atomic?

> `optional` **aria-atomic**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates whether assistive technologies will present all, or only parts of, the changed
region based on the change notifications defined by the aria-relevant attribute.

#### Inherited from

`AriaAttributes.aria-atomic`

***

### aria-autocomplete?

> `optional` **aria-autocomplete**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `"none"` \| `"inline"` \| `"list"` \| `"both"`\>

Indicates whether inputting text could trigger display of one or more predictions of the
user's intended value for an input and specifies how predictions would be presented if they
are made.

#### Inherited from

`AriaAttributes.aria-autocomplete`

***

### aria-braillelabel?

> `optional` **aria-braillelabel**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Similar to the global aria-label. Defines a string value that labels the current element,
which is intended to be converted into Braille.

#### See

aria-label.

#### Inherited from

`AriaAttributes.aria-braillelabel`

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

#### Inherited from

`AriaAttributes.aria-brailleroledescription`

***

### aria-busy?

> `optional` **aria-busy**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates an element is being modified and that assistive technologies MAY want to wait until
the modifications are complete before exposing them to the user.

#### Inherited from

`AriaAttributes.aria-busy`

***

### aria-checked?

> `optional` **aria-checked**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean` \| `"mixed"`\>

Indicates the current "checked" state of checkboxes, radio buttons, and other widgets.

#### See

 - aria-pressed
 - aria-selected.

#### Inherited from

`AriaAttributes.aria-checked`

***

### aria-colcount?

> `optional` **aria-colcount**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the total number of columns in a table, grid, or treegrid.

#### See

aria-colindex.

#### Inherited from

`AriaAttributes.aria-colcount`

***

### aria-colindex?

> `optional` **aria-colindex**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines an element's column index or position with respect to the total number of columns
within a table, grid, or treegrid.

#### See

 - aria-colcount
 - aria-colspan.

#### Inherited from

`AriaAttributes.aria-colindex`

***

### aria-colindextext?

> `optional` **aria-colindextext**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines a human-readable text alternative of the numeric aria-colindex.

#### Inherited from

`AriaAttributes.aria-colindextext`

***

### aria-colspan?

> `optional` **aria-colspan**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the number of columns spanned by a cell or gridcell within a table, grid, or
treegrid.

#### See

 - aria-colindex
 - aria-rowspan.

#### Inherited from

`AriaAttributes.aria-colspan`

***

### aria-controls?

> `optional` **aria-controls**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element (or elements) whose contents or presence are controlled by the current
element.

#### See

aria-owns.

#### Inherited from

`AriaAttributes.aria-controls`

***

### aria-current?

> `optional` **aria-current**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean` \| `"page"` \| `"step"` \| `"location"` \| `"date"` \| `"time"`\>

Indicates the element that represents the current item within a container or set of related
elements.

#### Inherited from

`AriaAttributes.aria-current`

***

### aria-describedby?

> `optional` **aria-describedby**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element (or elements) that describes the object.

#### See

aria-labelledby

#### Inherited from

`AriaAttributes.aria-describedby`

***

### aria-description?

> `optional` **aria-description**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a string value that describes or annotates the current element.

#### See

aria-describedby

#### Inherited from

`AriaAttributes.aria-description`

***

### aria-details?

> `optional` **aria-details**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element that provides a detailed, extended description for the object.

#### See

aria-describedby.

#### Inherited from

`AriaAttributes.aria-details`

***

### aria-disabled?

> `optional` **aria-disabled**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates that the element is perceivable but disabled, so it is not editable or otherwise
operable.

#### See

 - aria-hidden
 - aria-readonly.

#### Inherited from

`AriaAttributes.aria-disabled`

***

### ~~aria-dropeffect?~~

> `optional` **aria-dropeffect**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `"link"` \| `"none"` \| `"copy"` \| `"execute"` \| `"move"` \| `"popup"`\>

Indicates what functions can be performed when a dragged object is released on the drop
target.

#### Deprecated

In ARIA 1.1

#### Inherited from

`AriaAttributes.aria-dropeffect`

***

### aria-errormessage?

> `optional` **aria-errormessage**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element that provides an error message for the object.

#### See

 - aria-invalid
 - aria-describedby.

#### Inherited from

`AriaAttributes.aria-errormessage`

***

### aria-expanded?

> `optional` **aria-expanded**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates whether the element, or another grouping element it controls, is currently expanded
or collapsed.

#### Inherited from

`AriaAttributes.aria-expanded`

***

### aria-flowto?

> `optional` **aria-flowto**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the next element (or elements) in an alternate reading order of content which, at
the user's discretion, allows assistive technology to override the general default of reading
in document source order.

#### Inherited from

`AriaAttributes.aria-flowto`

***

### ~~aria-grabbed?~~

> `optional` **aria-grabbed**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates an element's "grabbed" state in a drag-and-drop operation.

#### Deprecated

In ARIA 1.1

#### Inherited from

`AriaAttributes.aria-grabbed`

***

### aria-haspopup?

> `optional` **aria-haspopup**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean` \| `"grid"` \| `"menu"` \| `"listbox"` \| `"tree"` \| `"dialog"`\>

Indicates the availability and type of interactive popup element, such as menu or dialog,
that can be triggered by an element.

#### Inherited from

`AriaAttributes.aria-haspopup`

***

### aria-hidden?

> `optional` **aria-hidden**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates whether the element is exposed to an accessibility API.

#### See

aria-disabled.

#### Inherited from

`AriaAttributes.aria-hidden`

***

### aria-invalid?

> `optional` **aria-invalid**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean` \| `"grammar"` \| `"spelling"`\>

Indicates the entered value does not conform to the format expected by the application.

#### See

aria-errormessage.

#### Inherited from

`AriaAttributes.aria-invalid`

***

### aria-keyshortcuts?

> `optional` **aria-keyshortcuts**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Indicates keyboard shortcuts that an author has implemented to activate or give focus to an
element.

#### Inherited from

`AriaAttributes.aria-keyshortcuts`

***

### aria-label?

> `optional` **aria-label**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a string value that labels the current element.

#### See

aria-labelledby.

#### Inherited from

`AriaAttributes.aria-label`

***

### aria-labelledby?

> `optional` **aria-labelledby**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies the element (or elements) that labels the current element.

#### See

aria-describedby.

#### Inherited from

`AriaAttributes.aria-labelledby`

***

### aria-level?

> `optional` **aria-level**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the hierarchical level of an element within a structure.

#### Inherited from

`AriaAttributes.aria-level`

***

### aria-live?

> `optional` **aria-live**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `"off"` \| `"assertive"` \| `"polite"`\>

Indicates that an element will be updated, and describes the types of updates the user
agents, assistive technologies, and user can expect from the live region.

#### Inherited from

`AriaAttributes.aria-live`

***

### aria-modal?

> `optional` **aria-modal**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates whether an element is modal when displayed.

#### Inherited from

`AriaAttributes.aria-modal`

***

### aria-multiline?

> `optional` **aria-multiline**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates whether a text box accepts multiple lines of input or only a single line.

#### Inherited from

`AriaAttributes.aria-multiline`

***

### aria-multiselectable?

> `optional` **aria-multiselectable**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates that the user may select more than one item from the current selectable
descendants.

#### Inherited from

`AriaAttributes.aria-multiselectable`

***

### aria-orientation?

> `optional` **aria-orientation**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `"horizontal"` \| `"vertical"`\>

Indicates whether the element's orientation is horizontal, vertical, or unknown/ambiguous.

#### Inherited from

`AriaAttributes.aria-orientation`

***

### aria-owns?

> `optional` **aria-owns**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Identifies an element (or elements) in order to define a visual, functional, or contextual
parent/child relationship between DOM elements where the DOM hierarchy cannot be used to
represent the relationship.

#### See

aria-controls.

#### Inherited from

`AriaAttributes.aria-owns`

***

### aria-placeholder?

> `optional` **aria-placeholder**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a short hint (a word or short phrase) intended to aid the user with data entry when
the control has no value. A hint could be a sample value or a brief description of the
expected format.

#### Inherited from

`AriaAttributes.aria-placeholder`

***

### aria-posinset?

> `optional` **aria-posinset**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines an element's number or position in the current set of listitems or treeitems. Not
required if all elements in the set are present in the DOM.

#### See

aria-setsize.

#### Inherited from

`AriaAttributes.aria-posinset`

***

### aria-pressed?

> `optional` **aria-pressed**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean` \| `"mixed"`\>

Indicates the current "pressed" state of toggle buttons.

#### See

 - aria-checked
 - aria-selected.

#### Inherited from

`AriaAttributes.aria-pressed`

***

### aria-readonly?

> `optional` **aria-readonly**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates that the element is not editable, but is otherwise operable.

#### See

aria-disabled.

#### Inherited from

`AriaAttributes.aria-readonly`

***

### aria-relevant?

> `optional` **aria-relevant**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `"all"` \| `"additions"` \| `"additions removals"` \| `"additions text"` \| `"removals"` \| `"removals additions"` \| `"removals text"` \| `"text"` \| `"text additions"` \| `"text removals"`\>

Indicates what notifications the user agent will trigger when the accessibility tree within a
live region is modified.

#### See

aria-atomic.

#### Inherited from

`AriaAttributes.aria-relevant`

***

### aria-required?

> `optional` **aria-required**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates that user input is required on the element before a form may be submitted.

#### Inherited from

`AriaAttributes.aria-required`

***

### aria-roledescription?

> `optional` **aria-roledescription**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines a human-readable, author-localized description for the role of an element.

#### Inherited from

`AriaAttributes.aria-roledescription`

***

### aria-rowcount?

> `optional` **aria-rowcount**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the total number of rows in a table, grid, or treegrid.

#### See

aria-rowindex.

#### Inherited from

`AriaAttributes.aria-rowcount`

***

### aria-rowindex?

> `optional` **aria-rowindex**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines an element's row index or position with respect to the total number of rows within a
table, grid, or treegrid.

#### See

 - aria-rowcount
 - aria-rowspan.

#### Inherited from

`AriaAttributes.aria-rowindex`

***

### aria-rowindextext?

> `optional` **aria-rowindextext**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines a human-readable text alternative of aria-rowindex.

#### Inherited from

`AriaAttributes.aria-rowindextext`

***

### aria-rowspan?

> `optional` **aria-rowspan**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the number of rows spanned by a cell or gridcell within a table, grid, or treegrid.

#### See

 - aria-rowindex
 - aria-colspan.

#### Inherited from

`AriaAttributes.aria-rowspan`

***

### aria-selected?

> `optional` **aria-selected**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `EnumeratedPseudoBoolean`\>

Indicates the current "selected" state of various widgets.

#### See

 - aria-checked
 - aria-pressed.

#### Inherited from

`AriaAttributes.aria-selected`

***

### aria-setsize?

> `optional` **aria-setsize**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the number of items in the current set of listitems or treeitems. Not required if all
elements in the set are present in the DOM.

#### See

aria-posinset.

#### Inherited from

`AriaAttributes.aria-setsize`

***

### aria-sort?

> `optional` **aria-sort**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `"none"` \| `"ascending"` \| `"descending"` \| `"other"`\>

Indicates if items in a table or grid are sorted in ascending or descending order.

#### Inherited from

`AriaAttributes.aria-sort`

***

### aria-valuemax?

> `optional` **aria-valuemax**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the maximum allowed value for a range widget.

#### Inherited from

`AriaAttributes.aria-valuemax`

***

### aria-valuemin?

> `optional` **aria-valuemin**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the minimum allowed value for a range widget.

#### Inherited from

`AriaAttributes.aria-valuemin`

***

### aria-valuenow?

> `optional` **aria-valuenow**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

Defines the current value for a range widget.

#### See

aria-valuetext.

#### Inherited from

`AriaAttributes.aria-valuenow`

***

### aria-valuetext?

> `optional` **aria-valuetext**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

Defines the human readable text alternative of aria-valuenow for a range widget.

#### Inherited from

`AriaAttributes.aria-valuetext`

***

### autofocus?

> `optional` **autofocus**: [`PropValue`](../type-aliases/PropValue.md)\<`boolean` \| `""` \| `undefined`\>

***

### children?

> `optional` **children**: [`ComponentChildren`](../type-aliases/ComponentChildren.md)

Child nodes / JSX children for the element.

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`children`](CustomDomAttributes.md#children)

***

### class?

> `optional` **class**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false` \| `DOMTokenList` \| [`SignalLike`](SignalLike.md)\<`string` \| `boolean` \| `null` \| `undefined`\> \| \{\[`key`: `string`\]: `boolean` \| [`SignalLike`](SignalLike.md)\<`string` \| `boolean` \| `null` \| `undefined`\>; \} \| [`ClassName`](../type-aliases/ClassName.md)[] \| `Iterable`\<[`ClassName`](../type-aliases/ClassName.md), `any`, `any`\> \| `null` \| `undefined`\> \| \{\[`key`: `string`\]: [`PropValue`](../type-aliases/PropValue.md)\<true \| RemoveAttribute\>; \}

***

### className?

> `optional` **className**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `false` \| `DOMTokenList` \| [`SignalLike`](SignalLike.md)\<`string` \| `boolean` \| `null` \| `undefined`\> \| \{\[`key`: `string`\]: `boolean` \| [`SignalLike`](SignalLike.md)\<`string` \| `boolean` \| `null` \| `undefined`\>; \} \| [`ClassName`](../type-aliases/ClassName.md)[] \| `Iterable`\<[`ClassName`](../type-aliases/ClassName.md), `any`, `any`\> \| `null` \| `undefined`\> \| \{\[`key`: `string`\]: [`PropValue`](../type-aliases/PropValue.md)\<true \| RemoveAttribute\>; \}

Defined in: [types/custom-attributes.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/types/custom-attributes.d.ts)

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

### on?

> `optional` **on**: `Record`\<`string`, `Function`\>

Compatibility event map for `on*` handlers (jsx-dom / React style).

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`on`](CustomDomAttributes.md#on)

***

### onAbort?

> `optional` **onAbort**: `EventHandler`\<`T`, `UIEvent`\>

#### Inherited from

`EventHandlersElement.onAbort`

***

### onAbortCapture?

> `optional` **onAbortCapture**: `EventHandler`\<`T`, `UIEvent`\>

***

### onAnimationCancel?

> `optional` **onAnimationCancel**: `EventHandler`\<`T`, `AnimationEvent`\>

#### Inherited from

`EventHandlersElement.onAnimationCancel`

***

### onAnimationCancelCapture?

> `optional` **onAnimationCancelCapture**: `EventHandler`\<`T`, `AnimationEvent`\>

***

### onAnimationEnd?

> `optional` **onAnimationEnd**: `EventHandler`\<`T`, `AnimationEvent`\>

#### Inherited from

`EventHandlersElement.onAnimationEnd`

***

### onAnimationEndCapture?

> `optional` **onAnimationEndCapture**: `EventHandler`\<`T`, `AnimationEvent`\>

***

### onAnimationIteration?

> `optional` **onAnimationIteration**: `EventHandler`\<`T`, `AnimationEvent`\>

#### Inherited from

`EventHandlersElement.onAnimationIteration`

***

### onAnimationIterationCapture?

> `optional` **onAnimationIterationCapture**: `EventHandler`\<`T`, `AnimationEvent`\>

***

### onAnimationStart?

> `optional` **onAnimationStart**: `EventHandler`\<`T`, `AnimationEvent`\>

#### Inherited from

`EventHandlersElement.onAnimationStart`

***

### onAnimationStartCapture?

> `optional` **onAnimationStartCapture**: `EventHandler`\<`T`, `AnimationEvent`\>

***

### onAuxClick?

> `optional` **onAuxClick**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onAuxClick`

***

### onAuxClickCapture?

> `optional` **onAuxClickCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onBeforeCopy?

> `optional` **onBeforeCopy**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`EventHandlersElement.onBeforeCopy`

***

### onBeforeCopyCapture?

> `optional` **onBeforeCopyCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onBeforeCut?

> `optional` **onBeforeCut**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`EventHandlersElement.onBeforeCut`

***

### onBeforeCutCapture?

> `optional` **onBeforeCutCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onBeforeInput?

> `optional` **onBeforeInput**: `InputEventHandler`\<`T`, `InputEvent`\>

#### Inherited from

`EventHandlersElement.onBeforeInput`

***

### onBeforeInputCapture?

> `optional` **onBeforeInputCapture**: `InputEventHandler`\<`T`, `InputEvent`\>

***

### onBeforeMatch?

> `optional` **onBeforeMatch**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onBeforeMatch`

***

### onBeforeMatchCapture?

> `optional` **onBeforeMatchCapture**: `EventHandler`\<`T`, `Event`\>

***

### onBeforePaste?

> `optional` **onBeforePaste**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`EventHandlersElement.onBeforePaste`

***

### onBeforePasteCapture?

> `optional` **onBeforePasteCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onBeforeToggle?

> `optional` **onBeforeToggle**: `EventHandler`\<`T`, `ToggleEvent`\>

#### Inherited from

`EventHandlersElement.onBeforeToggle`

***

### onBeforeToggleCapture?

> `optional` **onBeforeToggleCapture**: `EventHandler`\<`T`, `ToggleEvent`\>

***

### onBeforeXRSelect?

> `optional` **onBeforeXRSelect**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onBeforeXRSelect`

***

### onBeforeXRSelectCapture?

> `optional` **onBeforeXRSelectCapture**: `EventHandler`\<`T`, `Event`\>

***

### onBlur?

> `optional` **onBlur**: `FocusEventHandler`\<`T`, `FocusEvent`\>

#### Inherited from

`EventHandlersElement.onBlur`

***

### onBlurCapture?

> `optional` **onBlurCapture**: `FocusEventHandler`\<`T`, `FocusEvent`\>

***

### onCancel?

> `optional` **onCancel**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onCancel`

***

### onCancelCapture?

> `optional` **onCancelCapture**: `EventHandler`\<`T`, `Event`\>

***

### onCanPlay?

> `optional` **onCanPlay**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onCanPlay`

***

### onCanPlayCapture?

> `optional` **onCanPlayCapture**: `EventHandler`\<`T`, `Event`\>

***

### onCanPlayThrough?

> `optional` **onCanPlayThrough**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onCanPlayThrough`

***

### onCanPlayThroughCapture?

> `optional` **onCanPlayThroughCapture**: `EventHandler`\<`T`, `Event`\>

***

### onCapture?

> `optional` **onCapture**: `Record`\<`string`, `Function`\>

Compatibility event map for capture-phase handlers.

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`onCapture`](CustomDomAttributes.md#oncapture)

***

### onChange?

> `optional` **onChange**: `ChangeEventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onChange`

***

### onChangeCapture?

> `optional` **onChangeCapture**: `ChangeEventHandler`\<`T`, `Event`\>

***

### onClick?

> `optional` **onClick**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onClick`

***

### onClickCapture?

> `optional` **onClickCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onClose?

> `optional` **onClose**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onClose`

***

### onCloseCapture?

> `optional` **onCloseCapture**: `EventHandler`\<`T`, `Event`\>

***

### onCommand?

> `optional` **onCommand**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onCommand`

***

### onCommandCapture?

> `optional` **onCommandCapture**: `EventHandler`\<`T`, `Event`\>

***

### onCompositionEnd?

> `optional` **onCompositionEnd**: `EventHandler`\<`T`, `CompositionEvent`\>

#### Inherited from

`EventHandlersElement.onCompositionEnd`

***

### onCompositionEndCapture?

> `optional` **onCompositionEndCapture**: `EventHandler`\<`T`, `CompositionEvent`\>

***

### onCompositionStart?

> `optional` **onCompositionStart**: `EventHandler`\<`T`, `CompositionEvent`\>

#### Inherited from

`EventHandlersElement.onCompositionStart`

***

### onCompositionStartCapture?

> `optional` **onCompositionStartCapture**: `EventHandler`\<`T`, `CompositionEvent`\>

***

### onCompositionUpdate?

> `optional` **onCompositionUpdate**: `EventHandler`\<`T`, `CompositionEvent`\>

#### Inherited from

`EventHandlersElement.onCompositionUpdate`

***

### onCompositionUpdateCapture?

> `optional` **onCompositionUpdateCapture**: `EventHandler`\<`T`, `CompositionEvent`\>

***

### onContentVisibilityAutoStateChange?

> `optional` **onContentVisibilityAutoStateChange**: `EventHandler`\<`T`, `ContentVisibilityAutoStateChangeEvent`\>

#### Inherited from

`EventHandlersElement.onContentVisibilityAutoStateChange`

***

### onContentVisibilityAutoStateChangeCapture?

> `optional` **onContentVisibilityAutoStateChangeCapture**: `EventHandler`\<`T`, `ContentVisibilityAutoStateChangeEvent`\>

***

### onContextLost?

> `optional` **onContextLost**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onContextLost`

***

### onContextLostCapture?

> `optional` **onContextLostCapture**: `EventHandler`\<`T`, `Event`\>

***

### onContextMenu?

> `optional` **onContextMenu**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onContextMenu`

***

### onContextMenuCapture?

> `optional` **onContextMenuCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onContextRestored?

> `optional` **onContextRestored**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onContextRestored`

***

### onContextRestoredCapture?

> `optional` **onContextRestoredCapture**: `EventHandler`\<`T`, `Event`\>

***

### onCopy?

> `optional` **onCopy**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`EventHandlersElement.onCopy`

***

### onCopyCapture?

> `optional` **onCopyCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onCueChange?

> `optional` **onCueChange**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onCueChange`

***

### onCueChangeCapture?

> `optional` **onCueChangeCapture**: `EventHandler`\<`T`, `Event`\>

***

### onCut?

> `optional` **onCut**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`EventHandlersElement.onCut`

***

### onCutCapture?

> `optional` **onCutCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onDblClick?

> `optional` **onDblClick**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onDblClick`

***

### onDblClickCapture?

> `optional` **onDblClickCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onDoubleClick?

> `optional` **onDoubleClick**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onDoubleClickCapture?

> `optional` **onDoubleClickCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onDrag?

> `optional` **onDrag**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`EventHandlersElement.onDrag`

***

### onDragCapture?

> `optional` **onDragCapture**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragEnd?

> `optional` **onDragEnd**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`EventHandlersElement.onDragEnd`

***

### onDragEndCapture?

> `optional` **onDragEndCapture**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragEnter?

> `optional` **onDragEnter**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`EventHandlersElement.onDragEnter`

***

### onDragEnterCapture?

> `optional` **onDragEnterCapture**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragExit?

> `optional` **onDragExit**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`EventHandlersElement.onDragExit`

***

### onDragExitCapture?

> `optional` **onDragExitCapture**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragLeave?

> `optional` **onDragLeave**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`EventHandlersElement.onDragLeave`

***

### onDragLeaveCapture?

> `optional` **onDragLeaveCapture**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragOver?

> `optional` **onDragOver**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`EventHandlersElement.onDragOver`

***

### onDragOverCapture?

> `optional` **onDragOverCapture**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDragStart?

> `optional` **onDragStart**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`EventHandlersElement.onDragStart`

***

### onDragStartCapture?

> `optional` **onDragStartCapture**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDrop?

> `optional` **onDrop**: `EventHandler`\<`T`, `DragEvent`\>

#### Inherited from

`EventHandlersElement.onDrop`

***

### onDropCapture?

> `optional` **onDropCapture**: `EventHandler`\<`T`, `DragEvent`\>

***

### onDurationChange?

> `optional` **onDurationChange**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onDurationChange`

***

### onDurationChangeCapture?

> `optional` **onDurationChangeCapture**: `EventHandler`\<`T`, `Event`\>

***

### onEmptied?

> `optional` **onEmptied**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onEmptied`

***

### onEmptiedCapture?

> `optional` **onEmptiedCapture**: `EventHandler`\<`T`, `Event`\>

***

### onEnded?

> `optional` **onEnded**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onEnded`

***

### onEndedCapture?

> `optional` **onEndedCapture**: `EventHandler`\<`T`, `Event`\>

***

### onError?

> `optional` **onError**: `EventHandler`\<`T`, `ErrorEvent`\>

#### Inherited from

`EventHandlersElement.onError`

***

### onErrorCapture?

> `optional` **onErrorCapture**: `EventHandler`\<`T`, `ErrorEvent`\>

***

### onFocus?

> `optional` **onFocus**: `FocusEventHandler`\<`T`, `FocusEvent`\>

#### Inherited from

`EventHandlersElement.onFocus`

***

### onFocusCapture?

> `optional` **onFocusCapture**: `FocusEventHandler`\<`T`, `FocusEvent`\>

***

### onFocusIn?

> `optional` **onFocusIn**: `FocusEventHandler`\<`T`, `FocusEvent`\>

#### Inherited from

`EventHandlersElement.onFocusIn`

***

### onFocusInCapture?

> `optional` **onFocusInCapture**: `FocusEventHandler`\<`T`, `FocusEvent`\>

***

### onFocusOut?

> `optional` **onFocusOut**: `FocusEventHandler`\<`T`, `FocusEvent`\>

#### Inherited from

`EventHandlersElement.onFocusOut`

***

### onFocusOutCapture?

> `optional` **onFocusOutCapture**: `FocusEventHandler`\<`T`, `FocusEvent`\>

***

### onFormData?

> `optional` **onFormData**: `EventHandler`\<`T`, `FormDataEvent`\>

#### Inherited from

`EventHandlersElement.onFormData`

***

### onFormDataCapture?

> `optional` **onFormDataCapture**: `EventHandler`\<`T`, `FormDataEvent`\>

***

### onFullscreenChange?

> `optional` **onFullscreenChange**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onFullscreenChange`

***

### onFullscreenChangeCapture?

> `optional` **onFullscreenChangeCapture**: `EventHandler`\<`T`, `Event`\>

***

### onFullscreenError?

> `optional` **onFullscreenError**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onFullscreenError`

***

### onFullscreenErrorCapture?

> `optional` **onFullscreenErrorCapture**: `EventHandler`\<`T`, `Event`\>

***

### onGotPointerCapture?

> `optional` **onGotPointerCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onGotPointerCapture`

***

### onGotPointerCaptureCapture?

> `optional` **onGotPointerCaptureCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onInput?

> `optional` **onInput**: `InputEventHandler`\<`T`, `InputEvent`\>

#### Inherited from

`EventHandlersElement.onInput`

***

### onInputCapture?

> `optional` **onInputCapture**: `InputEventHandler`\<`T`, `InputEvent`\>

***

### onInvalid?

> `optional` **onInvalid**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onInvalid`

***

### onInvalidCapture?

> `optional` **onInvalidCapture**: `EventHandler`\<`T`, `Event`\>

***

### onKeyDown?

> `optional` **onKeyDown**: `EventHandler`\<`T`, `KeyboardEvent`\>

#### Inherited from

`EventHandlersElement.onKeyDown`

***

### onKeyDownCapture?

> `optional` **onKeyDownCapture**: `EventHandler`\<`T`, `KeyboardEvent`\>

***

### onKeyPress?

> `optional` **onKeyPress**: `EventHandler`\<`T`, `KeyboardEvent`\>

#### Inherited from

`EventHandlersElement.onKeyPress`

***

### onKeyPressCapture?

> `optional` **onKeyPressCapture**: `EventHandler`\<`T`, `KeyboardEvent`\>

***

### onKeyUp?

> `optional` **onKeyUp**: `EventHandler`\<`T`, `KeyboardEvent`\>

#### Inherited from

`EventHandlersElement.onKeyUp`

***

### onKeyUpCapture?

> `optional` **onKeyUpCapture**: `EventHandler`\<`T`, `KeyboardEvent`\>

***

### onLoad?

> `optional` **onLoad**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onLoad`

***

### onLoadCapture?

> `optional` **onLoadCapture**: `EventHandler`\<`T`, `Event`\>

***

### onLoadedData?

> `optional` **onLoadedData**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onLoadedData`

***

### onLoadedDataCapture?

> `optional` **onLoadedDataCapture**: `EventHandler`\<`T`, `Event`\>

***

### onLoadedMetadata?

> `optional` **onLoadedMetadata**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onLoadedMetadata`

***

### onLoadedMetadataCapture?

> `optional` **onLoadedMetadataCapture**: `EventHandler`\<`T`, `Event`\>

***

### onLoadStart?

> `optional` **onLoadStart**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onLoadStart`

***

### onLoadStartCapture?

> `optional` **onLoadStartCapture**: `EventHandler`\<`T`, `Event`\>

***

### onLostPointerCapture?

> `optional` **onLostPointerCapture**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onLostPointerCapture`

***

### onLostPointerCaptureCapture?

> `optional` **onLostPointerCaptureCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onMouseDown?

> `optional` **onMouseDown**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onMouseDown`

***

### onMouseDownCapture?

> `optional` **onMouseDownCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseEnter?

> `optional` **onMouseEnter**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onMouseEnter`

***

### onMouseEnterCapture?

> `optional` **onMouseEnterCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseLeave?

> `optional` **onMouseLeave**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onMouseLeave`

***

### onMouseLeaveCapture?

> `optional` **onMouseLeaveCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseMove?

> `optional` **onMouseMove**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onMouseMove`

***

### onMouseMoveCapture?

> `optional` **onMouseMoveCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseOut?

> `optional` **onMouseOut**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onMouseOut`

***

### onMouseOutCapture?

> `optional` **onMouseOutCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseOver?

> `optional` **onMouseOver**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onMouseOver`

***

### onMouseOverCapture?

> `optional` **onMouseOverCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onMouseUp?

> `optional` **onMouseUp**: `EventHandler`\<`T`, `MouseEvent`\>

#### Inherited from

`EventHandlersElement.onMouseUp`

***

### onMouseUpCapture?

> `optional` **onMouseUpCapture**: `EventHandler`\<`T`, `MouseEvent`\>

***

### onPaste?

> `optional` **onPaste**: `EventHandler`\<`T`, `ClipboardEvent`\>

#### Inherited from

`EventHandlersElement.onPaste`

***

### onPasteCapture?

> `optional` **onPasteCapture**: `EventHandler`\<`T`, `ClipboardEvent`\>

***

### onPause?

> `optional` **onPause**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onPause`

***

### onPauseCapture?

> `optional` **onPauseCapture**: `EventHandler`\<`T`, `Event`\>

***

### onPlay?

> `optional` **onPlay**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onPlay`

***

### onPlayCapture?

> `optional` **onPlayCapture**: `EventHandler`\<`T`, `Event`\>

***

### onPlaying?

> `optional` **onPlaying**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onPlaying`

***

### onPlayingCapture?

> `optional` **onPlayingCapture**: `EventHandler`\<`T`, `Event`\>

***

### onPointerCancel?

> `optional` **onPointerCancel**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerCancel`

***

### onPointerCancelCapture?

> `optional` **onPointerCancelCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerDown?

> `optional` **onPointerDown**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerDown`

***

### onPointerDownCapture?

> `optional` **onPointerDownCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerEnter?

> `optional` **onPointerEnter**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerEnter`

***

### onPointerEnterCapture?

> `optional` **onPointerEnterCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerLeave?

> `optional` **onPointerLeave**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerLeave`

***

### onPointerLeaveCapture?

> `optional` **onPointerLeaveCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerMove?

> `optional` **onPointerMove**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerMove`

***

### onPointerMoveCapture?

> `optional` **onPointerMoveCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerOut?

> `optional` **onPointerOut**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerOut`

***

### onPointerOutCapture?

> `optional` **onPointerOutCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerOver?

> `optional` **onPointerOver**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerOver`

***

### onPointerOverCapture?

> `optional` **onPointerOverCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerRawUpdate?

> `optional` **onPointerRawUpdate**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerRawUpdate`

***

### onPointerRawUpdateCapture?

> `optional` **onPointerRawUpdateCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onPointerUp?

> `optional` **onPointerUp**: `EventHandler`\<`T`, `PointerEvent`\>

#### Inherited from

`EventHandlersElement.onPointerUp`

***

### onPointerUpCapture?

> `optional` **onPointerUpCapture**: `EventHandler`\<`T`, `PointerEvent`\>

***

### onProgress?

> `optional` **onProgress**: `EventHandler`\<`T`, `ProgressEvent`\<`EventTarget`\>\>

#### Inherited from

`EventHandlersElement.onProgress`

***

### onProgressCapture?

> `optional` **onProgressCapture**: `EventHandler`\<`T`, `ProgressEvent`\<`EventTarget`\>\>

***

### onRateChange?

> `optional` **onRateChange**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onRateChange`

***

### onRateChangeCapture?

> `optional` **onRateChangeCapture**: `EventHandler`\<`T`, `Event`\>

***

### onReset?

> `optional` **onReset**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onReset`

***

### onResetCapture?

> `optional` **onResetCapture**: `EventHandler`\<`T`, `Event`\>

***

### onResize?

> `optional` **onResize**: `EventHandler`\<`T`, `UIEvent`\>

#### Inherited from

`EventHandlersElement.onResize`

***

### onResizeCapture?

> `optional` **onResizeCapture**: `EventHandler`\<`T`, `UIEvent`\>

***

### onScroll?

> `optional` **onScroll**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onScroll`

***

### onScrollCapture?

> `optional` **onScrollCapture**: `EventHandler`\<`T`, `Event`\>

***

### onScrollEnd?

> `optional` **onScrollEnd**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onScrollEnd`

***

### onScrollEndCapture?

> `optional` **onScrollEndCapture**: `EventHandler`\<`T`, `Event`\>

***

### onScrollSnapChange?

> `optional` **onScrollSnapChange**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onScrollSnapChange`

***

### onScrollSnapChangeCapture?

> `optional` **onScrollSnapChangeCapture**: `EventHandler`\<`T`, `Event`\>

***

### onScrollSnapChanging?

> `optional` **onScrollSnapChanging**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onScrollSnapChanging`

***

### onScrollSnapChangingCapture?

> `optional` **onScrollSnapChangingCapture**: `EventHandler`\<`T`, `Event`\>

***

### onSecurityPolicyViolation?

> `optional` **onSecurityPolicyViolation**: `EventHandler`\<`T`, `SecurityPolicyViolationEvent`\>

#### Inherited from

`EventHandlersElement.onSecurityPolicyViolation`

***

### onSecurityPolicyViolationCapture?

> `optional` **onSecurityPolicyViolationCapture**: `EventHandler`\<`T`, `SecurityPolicyViolationEvent`\>

***

### onSeeked?

> `optional` **onSeeked**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onSeeked`

***

### onSeekedCapture?

> `optional` **onSeekedCapture**: `EventHandler`\<`T`, `Event`\>

***

### onSeeking?

> `optional` **onSeeking**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onSeeking`

***

### onSeekingCapture?

> `optional` **onSeekingCapture**: `EventHandler`\<`T`, `Event`\>

***

### onSelect?

> `optional` **onSelect**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onSelect`

***

### onSelectCapture?

> `optional` **onSelectCapture**: `EventHandler`\<`T`, `Event`\>

***

### onSelectionChange?

> `optional` **onSelectionChange**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onSelectionChange`

***

### onSelectionChangeCapture?

> `optional` **onSelectionChangeCapture**: `EventHandler`\<`T`, `Event`\>

***

### onSelectStart?

> `optional` **onSelectStart**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onSelectStart`

***

### onSelectStartCapture?

> `optional` **onSelectStartCapture**: `EventHandler`\<`T`, `Event`\>

***

### onSlotChange?

> `optional` **onSlotChange**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onSlotChange`

***

### onSlotChangeCapture?

> `optional` **onSlotChangeCapture**: `EventHandler`\<`T`, `Event`\>

***

### onStalled?

> `optional` **onStalled**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onStalled`

***

### onStalledCapture?

> `optional` **onStalledCapture**: `EventHandler`\<`T`, `Event`\>

***

### onSubmit?

> `optional` **onSubmit**: `EventHandler`\<`T`, `SubmitEvent`\>

#### Inherited from

`EventHandlersElement.onSubmit`

***

### onSubmitCapture?

> `optional` **onSubmitCapture**: `EventHandler`\<`T`, `SubmitEvent`\>

***

### onSuspend?

> `optional` **onSuspend**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onSuspend`

***

### onSuspendCapture?

> `optional` **onSuspendCapture**: `EventHandler`\<`T`, `Event`\>

***

### onTimeUpdate?

> `optional` **onTimeUpdate**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onTimeUpdate`

***

### onTimeUpdateCapture?

> `optional` **onTimeUpdateCapture**: `EventHandler`\<`T`, `Event`\>

***

### onToggle?

> `optional` **onToggle**: `EventHandler`\<`T`, `ToggleEvent`\>

#### Inherited from

`EventHandlersElement.onToggle`

***

### onToggleCapture?

> `optional` **onToggleCapture**: `EventHandler`\<`T`, `ToggleEvent`\>

***

### onTouchCancel?

> `optional` **onTouchCancel**: `EventHandler`\<`T`, `TouchEvent`\>

#### Inherited from

`EventHandlersElement.onTouchCancel`

***

### onTouchCancelCapture?

> `optional` **onTouchCancelCapture**: `EventHandler`\<`T`, `TouchEvent`\>

***

### onTouchEnd?

> `optional` **onTouchEnd**: `EventHandler`\<`T`, `TouchEvent`\>

#### Inherited from

`EventHandlersElement.onTouchEnd`

***

### onTouchEndCapture?

> `optional` **onTouchEndCapture**: `EventHandler`\<`T`, `TouchEvent`\>

***

### onTouchMove?

> `optional` **onTouchMove**: `EventHandler`\<`T`, `TouchEvent`\>

#### Inherited from

`EventHandlersElement.onTouchMove`

***

### onTouchMoveCapture?

> `optional` **onTouchMoveCapture**: `EventHandler`\<`T`, `TouchEvent`\>

***

### onTouchStart?

> `optional` **onTouchStart**: `EventHandler`\<`T`, `TouchEvent`\>

#### Inherited from

`EventHandlersElement.onTouchStart`

***

### onTouchStartCapture?

> `optional` **onTouchStartCapture**: `EventHandler`\<`T`, `TouchEvent`\>

***

### onTransitionCancel?

> `optional` **onTransitionCancel**: `EventHandler`\<`T`, `TransitionEvent`\>

#### Inherited from

`EventHandlersElement.onTransitionCancel`

***

### onTransitionCancelCapture?

> `optional` **onTransitionCancelCapture**: `EventHandler`\<`T`, `TransitionEvent`\>

***

### onTransitionEnd?

> `optional` **onTransitionEnd**: `EventHandler`\<`T`, `TransitionEvent`\>

#### Inherited from

`EventHandlersElement.onTransitionEnd`

***

### onTransitionEndCapture?

> `optional` **onTransitionEndCapture**: `EventHandler`\<`T`, `TransitionEvent`\>

***

### onTransitionRun?

> `optional` **onTransitionRun**: `EventHandler`\<`T`, `TransitionEvent`\>

#### Inherited from

`EventHandlersElement.onTransitionRun`

***

### onTransitionRunCapture?

> `optional` **onTransitionRunCapture**: `EventHandler`\<`T`, `TransitionEvent`\>

***

### onTransitionStart?

> `optional` **onTransitionStart**: `EventHandler`\<`T`, `TransitionEvent`\>

#### Inherited from

`EventHandlersElement.onTransitionStart`

***

### onTransitionStartCapture?

> `optional` **onTransitionStartCapture**: `EventHandler`\<`T`, `TransitionEvent`\>

***

### onVolumeChange?

> `optional` **onVolumeChange**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onVolumeChange`

***

### onVolumeChangeCapture?

> `optional` **onVolumeChangeCapture**: `EventHandler`\<`T`, `Event`\>

***

### onWaiting?

> `optional` **onWaiting**: `EventHandler`\<`T`, `Event`\>

#### Inherited from

`EventHandlersElement.onWaiting`

***

### onWaitingCapture?

> `optional` **onWaitingCapture**: `EventHandler`\<`T`, `Event`\>

***

### onWheel?

> `optional` **onWheel**: `EventHandler`\<`T`, `WheelEvent`\>

#### Inherited from

`EventHandlersElement.onWheel`

***

### onWheelCapture?

> `optional` **onWheelCapture**: `EventHandler`\<`T`, `WheelEvent`\>

***

### part?

> `optional` **part**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

***

### ref?

> `optional` **ref**: [`Ref`](../type-aliases/Ref.md)\<`T`\>

Ref object or callback that receives the created DOM node.

#### Inherited from

[`CustomDomAttributes`](CustomDomAttributes.md).[`ref`](CustomDomAttributes.md#ref)

***

### role?

> `optional` **role**: [`PropValue`](../type-aliases/PropValue.md)\<`RemoveAttribute` \| `"grid"` \| `"search"` \| `"link"` \| `"none"` \| `"list"` \| `"menu"` \| `"listbox"` \| `"tree"` \| `"dialog"` \| `"alert"` \| `"alertdialog"` \| `"application"` \| `"article"` \| `"banner"` \| `"button"` \| `"cell"` \| `"checkbox"` \| `"columnheader"` \| `"combobox"` \| `"complementary"` \| `"contentinfo"` \| `"definition"` \| `"directory"` \| `"document"` \| `"feed"` \| `"figure"` \| `"form"` \| `"gridcell"` \| `"group"` \| `"heading"` \| `"img"` \| `"listitem"` \| `"log"` \| `"main"` \| `"marquee"` \| `"math"` \| `"menubar"` \| `"menuitem"` \| `"menuitemcheckbox"` \| `"menuitemradio"` \| `"meter"` \| `"navigation"` \| `"note"` \| `"option"` \| `"presentation"` \| `"progressbar"` \| `"radio"` \| `"radiogroup"` \| `"region"` \| `"row"` \| `"rowgroup"` \| `"rowheader"` \| `"scrollbar"` \| `"searchbox"` \| `"separator"` \| `"slider"` \| `"spinbutton"` \| `"status"` \| `"switch"` \| `"tab"` \| `"table"` \| `"tablist"` \| `"tabpanel"` \| `"term"` \| `"textbox"` \| `"timer"` \| `"toolbar"` \| `"tooltip"` \| `"treegrid"` \| `"treeitem"`\>

#### Inherited from

`AriaAttributes.role`

***

### slot?

> `optional` **slot**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute`\>

***

### style?

> `optional` **style**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `RemoveAttribute` \| [`StyleProperties`](../type-aliases/StyleProperties.md) \| [`StyleProperties`](../type-aliases/StyleProperties.md)[]\>

***

### tabindex?

> `optional` **tabindex**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

***

### tabIndex?

> `optional` **tabIndex**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number` \| `RemoveAttribute`\>

***

### textContent?

> `optional` **textContent**: [`PropValue`](../type-aliases/PropValue.md)\<`string` \| `number`\>

