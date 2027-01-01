[@serenity-is/corelib](../README.md) / Fluent

# Interface: Fluent\<TElement\>

Defined in: [src/base/fluent.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/fluent.ts)

Represents a Fluent object, which is similar to jQuery but works for only one element.
It implements the `ArrayLike` interface and can have 0 (null) or 1 element.

## Extends

- `ArrayLike`\<`TElement`\>

## Type Parameters

### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

## Indexable

\[`n`: `number`\]: `TElement`

Gets the element at the specified index.

## Properties

### \[iterator\]

> **\[iterator\]**: `TElement`[]

Gets an iterator for the elements in the Fluent object.

#### Returns

An iterator for the elements in the Fluent object.

***

### length

> `readonly` **length**: `number`

Gets the number of elements in the Fluent object. Can only be 1 or 0.

#### Overrides

`ArrayLike.length`

## Methods

### addClass()

> **addClass**(`value`): `this`

Adds one or more classes to the element. Any falsy value is ignored.

#### Parameters

##### value

The class or classes to add. It can be a string, boolean, or an array of strings or booleans.

`string` | `boolean` | (`string` \| `boolean`)[]

#### Returns

`this`

The Fluent object itself.

***

### after()

> **after**(`content`): `this`

Inserts content after the element.

#### Parameters

##### content

The content to insert. It can be a string, a Node object, or another Fluent object.

`string` | `Node` | `Fluent`\<`any`\>

#### Returns

`this`

The Fluent object itself.

***

### append()

> **append**(`child`): `this`

Appends content to the element.

#### Parameters

##### child

The content to append. It can be a string, a Node object, or another Fluent object.

`string` | `Node` | `Fluent`\<`any`\>

#### Returns

`this`

The Fluent object itself.

***

### appendTo()

> **appendTo**(`parent`): `this`

Appends the element to the specified parent element.

#### Parameters

##### parent

The parent element to append to. It can be an Element object or another Fluent object.

`Element` | `Fluent`\<`any`\>

#### Returns

`this`

The Fluent object itself.

***

### attr()

#### Call Signature

> **attr**(`name`): `string`

Gets the value of the specified attribute.

##### Parameters

###### name

`string`

The name of the attribute.

##### Returns

`string`

The value of the attribute.

#### Call Signature

> **attr**(`name`, `value`): `this`

Sets the value of the specified attribute.

##### Parameters

###### name

`string`

The name of the attribute.

###### value

The value of the attribute. If the value is falsy the attribute is removed.

`string` | `number` | `boolean`

##### Returns

`this`

The Fluent object itself if a value is provided.

***

### before()

> **before**(`content`): `this`

Inserts content before the element.

#### Parameters

##### content

The content to insert. It can be a string, a Node object, or another Fluent object.

`string` | `Node` | `Fluent`\<`any`\>

#### Returns

`this`

The Fluent object itself.

***

### children()

> **children**\<`TElement`\>(`selector?`): `TElement`[]

Gets the children of the element as an array (not Fluent)

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### selector?

`string`

Optional. A CSS selector to filter the children.

#### Returns

`TElement`[]

An array of HTMLElement objects representing the children.

***

### class()

> **class**(`value`): `this`

Sets (overrides) the class attribute of the element. Any falsy value is ignored.

#### Parameters

##### value

The class or classes to add. It can be a string, boolean, or an array of strings or booleans.

`string` | `boolean` | (`string` \| `boolean`)[]

#### Returns

`this`

The Fluent object itself.

***

### click()

#### Call Signature

> **click**(): `this`

Triggers a click event on the element.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **click**(`listener`): `this`

Adds a click event listener on the element.

##### Parameters

###### listener

(`e`) => `void`

A callback function to execute when the click event is triggered.

##### Returns

`this`

The Fluent object itself.

***

### closest()

> **closest**\<`TElement`\>(`selector`): `Fluent`\<`TElement`\>

Gets the closest ancestor of the element that matches the specified selector.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### selector

`string`

A CSS selector to match against.

#### Returns

`Fluent`\<`TElement`\>

A Fluent object representing the closest ancestor element.

***

### data()

#### Call Signature

> **data**(`name`): `string`

Gets the value of the specified `data-*` attribute.

##### Parameters

###### name

`string`

Name of the data attribute without the `data-` prefix.

##### Returns

`string`

The attribute value, or `null`/`undefined` when not present.

#### Call Signature

> **data**(`name`, `value`): `this`

Sets the value of the specified `data-*` attribute.

##### Parameters

###### name

`string`

Name of the data attribute without the `data-` prefix.

###### value

`string`

Value to set; `null`/`undefined` removes the attribute via [Fluent.attr](#attr).

##### Returns

`this`

The Fluent object itself.

***

### each()

> **each**(`callback`): `this`

Executes a callback function for the element in the Fluent object if it is not null.

#### Parameters

##### callback

(`el`) => `void`

The callback function to execute for each element.

#### Returns

`this`

The Fluent object itself.

***

### empty()

> **empty**(): `this`

Removes all child nodes from the element. It also clears event handlers attached via Fluent, and disposes any attached widgets.

#### Returns

`this`

The Fluent object itself.

***

### findAll()

> **findAll**\<`TElement`\>(`selector`): `TElement`[]

Finds all elements that match the specified selector within the element.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### selector

`string`

A CSS selector to match against.

#### Returns

`TElement`[]

An array of elements that match the selector.

***

### findEach()

> **findEach**\<`TElement`\>(`selector`, `callback`): `this`

Finds each element that matches the specified selector within the element and executes a callback function for each found element as a Fluent object.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### selector

`string`

A CSS selector to match against.

##### callback

(`el`, `index`) => `void`

The callback function to execute for each found element. It receives a Fluent object for each element.

#### Returns

`this`

The Fluent object itself.

***

### findFirst()

> **findFirst**\<`TElement`\>(`selector`): `Fluent`\<`TElement`\>

Finds the first element that matches the specified selector within the element.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### selector

`string`

A CSS selector to match against.

#### Returns

`Fluent`\<`TElement`\>

A Fluent object representing the first element that matches the selector.

***

### focus()

> **focus**(): `this`

Sets focus on the element.

#### Returns

`this`

The Fluent object itself.

***

### getNode()

> **getNode**(): `TElement`

Gets the underlying HTML element.

#### Returns

`TElement`

The underlying HTML element.

***

### getWidget()

> **getWidget**\<`TWidget`\>(`type?`): `TWidget`

Gets the widget associated with the element.

#### Type Parameters

##### TWidget

`TWidget`

#### Parameters

##### type?

(...`args`) => `TWidget`

Optional. The constructor function of the widget.

#### Returns

`TWidget`

The widget associated with the element.

***

### hasClass()

> **hasClass**(`klass`): `boolean`

Checks if the element has the specified class.

#### Parameters

##### klass

`string`

The class to check for.

#### Returns

`boolean`

`true` if the element has the class, `false` otherwise.

***

### hidden()

#### Call Signature

> **hidden**(`name`): `boolean`

Gets whether the element is hidden (`hidden` property).

##### Parameters

###### name

`string`

Reserved attribute name parameter for compatibility; not used for the `hidden` property check.

##### Returns

`boolean`

`true` if the element is hidden, otherwise `false`.

#### Call Signature

> **hidden**(`value`): `this`

Sets whether the element is hidden.

##### Parameters

###### value

`boolean`

When `true` sets `element.hidden = true`, otherwise `false`.

##### Returns

`this`

The Fluent object itself.

***

### hide()

> **hide**(): `this`

Hides the element by setting its hidden property to true.

#### Returns

`this`

The Fluent object itself.

***

### insertAfter()

> **insertAfter**(`referenceNode`): `this`

Inserts the element after the specified reference element.

#### Parameters

##### referenceNode

The reference element to insert after. It can be an HTMLElement object or another Fluent object.

`HTMLElement` | `Fluent`\<`HTMLElement`\>

#### Returns

`this`

The Fluent object itself.

***

### insertBefore()

> **insertBefore**(`referenceNode`): `this`

Inserts the element before the specified reference element.

#### Parameters

##### referenceNode

The reference element to insert before. It can be an HTMLElement object or another Fluent object.

`HTMLElement` | `Fluent`\<`HTMLElement`\>

#### Returns

`this`

The Fluent object itself.

***

### matches()

> **matches**(`selector`): `boolean`

Checks if the element matches the specified selector.

#### Parameters

##### selector

`string`

A CSS selector to match against.

#### Returns

`boolean`

`true` if the element matches the selector, `false` otherwise.

***

### nextSibling()

> **nextSibling**(`selector?`): `Fluent`\<`any`\>

Gets the next sibling element that matches the specified selector, or the first sibling if no selector is provided..

#### Parameters

##### selector?

`string`

Optional. A CSS selector to filter the next sibling.

#### Returns

`Fluent`\<`any`\>

A Fluent object representing the next sibling element.

***

### off()

#### Call Signature

> **off**\<`K`\>(`type`, `listener`): `this`

Removes an event listener from the element.

##### Type Parameters

###### K

`K` *extends* keyof `HTMLElementEventMap`

##### Parameters

###### type

`K`

Event type, may include a `.namespace` suffix (e.g. `"click.myNs"`).

###### listener

(`this`, `ev`) => `any`

Event listener to remove.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **off**(`type`): `this`

Removes event listener(s) for the given type / namespace.

##### Parameters

###### type

`string`

Event type or `.namespace`; when only a namespace is handled all matching listeners are removed.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **off**(`type`, `listener`): `this`

Removes an event listener from the element.

##### Parameters

###### type

`string`

Event type, may include a `.namespace`.

###### listener

`EventListener`

Event listener to remove.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **off**(`type`, `selector`, `delegationHandler`): `this`

Removes a delegated event listener.

##### Parameters

###### type

`string`

Event type, may include a `.namespace`.

###### selector

`string`

Delegation selector used when the listener was added.

###### delegationHandler

`Function`

Delegated handler to remove.

##### Returns

`this`

The Fluent object itself.

***

### on()

#### Call Signature

> **on**\<`K`\>(`type`, `listener`): `this`

Adds an event listener to the element. Supports namespaced and delegated events via the shared `fluent-events` module.

##### Type Parameters

###### K

`K` *extends* keyof `HTMLElementEventMap`

##### Parameters

###### type

`K`

Event type, may include a `.namespace` suffix.

###### listener

(`this`, `ev`) => `any`

Event listener to add.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **on**(`type`, `listener`): `this`

Adds an event listener to the element.

##### Parameters

###### type

`string`

Event type, may include a `.namespace`.

###### listener

`EventListener`

Event listener to add.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **on**(`type`, `selector`, `delegationHandler`): `this`

Adds a delegated event listener to the element.

##### Parameters

###### type

`string`

Event type, may include a `.namespace`.

###### selector

`string`

CSS selector to delegate to.

###### delegationHandler

`Function`

Handler invoked when the delegated target matches.

##### Returns

`this`

The Fluent object itself.

***

### one()

#### Call Signature

> **one**\<`K`\>(`type`, `listener`): `this`

Adds a one-time event listener that is automatically removed after the first invocation.

##### Type Parameters

###### K

`K` *extends* keyof `HTMLElementEventMap`

##### Parameters

###### type

`K`

Event type, may include a `.namespace` suffix.

###### listener

(`this`, `ev`) => `any`

Event listener to add.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **one**(`type`, `listener`): `this`

Adds a one-time event listener to the element.

##### Parameters

###### type

`string`

Event type, may include a `.namespace`.

###### listener

`EventListener`

Event listener to add.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **one**(`type`, `selector`, `delegationHandler`): `this`

Adds a one-time delegated event listener to the element.

##### Parameters

###### type

`string`

Event type, may include a `.namespace`.

###### selector

`string`

CSS selector to delegate to.

###### delegationHandler

`Function`

Handler invoked once when the delegated target matches.

##### Returns

`this`

The Fluent object itself.

***

### parent()

> **parent**\<`TElement`\>(): `Fluent`\<`TElement`\>

Gets the parent element of the element.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Returns

`Fluent`\<`TElement`\>

A Fluent object representing the parent element.

***

### prepend()

> **prepend**(`child`): `this`

Prepends content to the element.

#### Parameters

##### child

The content to prepend. It can be a string, a Node object, or another Fluent object.

`string` | `Node` | `Fluent`\<`any`\>

#### Returns

`this`

The Fluent object itself.

***

### prependTo()

> **prependTo**(`parent`): `this`

Prepends the element to the specified parent element.

#### Parameters

##### parent

The parent element to prepend to. It can be an Element object or another Fluent object.

`Element` | `Fluent`\<`any`\>

#### Returns

`this`

The Fluent object itself.

***

### prevSibling()

> **prevSibling**(`selector?`): `Fluent`\<`any`\>

Gets the previous sibling element that matches the specified selector, or the first sibling if no selector is provided.

#### Parameters

##### selector?

`string`

Optional. A CSS selector to filter the previous sibling.

#### Returns

`Fluent`\<`any`\>

A Fluent object representing the previous sibling element.

***

### remove()

> **remove**(): `this`

Removes the element from the DOM. It also removes event handlers and disposes widgets by calling "disposing" event handlers.

#### Returns

`this`

The Fluent object itself.

***

### removeAttr()

> **removeAttr**(`name`): `this`

Removes the specified attribute from the element.

#### Parameters

##### name

`string`

The name of the attribute to remove.

#### Returns

`this`

The Fluent object itself.

***

### removeClass()

> **removeClass**(`value`): `this`

Removes one or more classes from the element. Any falsy value is ignored.

#### Parameters

##### value

The class or classes to remove. It can be a string, boolean, or an array of strings or booleans.

`string` | `boolean` | (`string` \| `boolean`)[]

#### Returns

`this`

The Fluent object itself.

***

### show()

> **show**(): `this`

Shows the element by setting its hidden property to false.

#### Returns

`this`

The Fluent object itself.

***

### style()

> **style**(`callback`): `this`

Executes a callback function to modify the inline style of the element.

#### Parameters

##### callback

(`css`) => `void`

The callback function to modify the inline style.

#### Returns

`this`

The Fluent object itself.

***

### text()

#### Call Signature

> **text**(): `string`

Gets the text content of the element.

##### Returns

`string`

The current `textContent` of the element.

#### Call Signature

> **text**(`value`): `this`

Sets the text content of the element.

##### Parameters

###### value

`string`

Text to set as `textContent`.

##### Returns

`this`

The Fluent object itself.

***

### toggle()

> **toggle**(`flag?`): `this`

Toggles the visibility of the element.

#### Parameters

##### flag?

`boolean`

Optional. A flag indicating whether to show or hide the element. If not provided, the visibility will be toggled.

#### Returns

`this`

The Fluent object itself.

***

### toggleClass()

> **toggleClass**(`value`, `add?`): `this`

Toggles one or more classes on the element. If the class exists, it is removed; otherwise, it is added.

#### Parameters

##### value

Class or classes to toggle. Strings are split on whitespace; arrays are flattened; falsy entries are ignored.

`string` | `boolean` | (`string` \| `boolean`)[]

##### add?

`boolean`

When `true` forces addition, when `false` forces removal, when omitted toggles.

#### Returns

`this`

The Fluent object itself.

***

### trigger()

> **trigger**(`type`, `args?`): `this`

Triggers a specified event on the element.

#### Parameters

##### type

`string`

The type of the event to trigger.

##### args?

`any`

Optional. An object that specifies event-specific initialization properties.

#### Returns

`this`

The Fluent object itself.

***

### tryGetWidget()

> **tryGetWidget**\<`TWidget`\>(`type?`): `TWidget`

Tries to get the widget associated with the element.

#### Type Parameters

##### TWidget

`TWidget`

#### Parameters

##### type?

(...`args`) => `TWidget`

Optional. The constructor function of the widget.

#### Returns

`TWidget`

The widget associated with the element, or `null` if no widget is found.

***

### val()

#### Call Signature

> **val**(`value`): `this`

Sets the value of the element (input / select / textarea).

##### Parameters

###### value

`string`

Value to set.

##### Returns

`this`

The Fluent object itself.

#### Call Signature

> **val**(): `string`

Gets the value of the element (input / select / textarea).

##### Returns

`string`

The current value of the element.
