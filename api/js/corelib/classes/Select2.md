[@serenity-is/corelib](../README.md) / Select2

# Class: Select2

Defined in: [src/ui/editors/select2.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx)

A searchable select widget ported from Select2.

## Constructors

### Constructor

> **new Select2**(`opts?`): `Select2`

Creates a Select2 widget.

#### Parameters

##### opts?

[`Select2Options`](../interfaces/Select2Options.md)

Select2 options.

#### Returns

`Select2`

## Properties

### ajaxDefaults

> `readonly` `static` **ajaxDefaults**: [`Select2AjaxOptions`](../interfaces/Select2AjaxOptions.md)

Default ajax options.

***

### defaults

> `readonly` `static` **defaults**: [`Select2Options`](../interfaces/Select2Options.md)

Default options for the Select2 widget.

## Accessors

### container

#### Get Signature

> **get** **container**(): `HTMLElement`

Returns the container element.

##### Returns

`HTMLElement`

The container element.

***

### data

#### Get Signature

> **get** **data**(): [`Select2Item`](../interfaces/Select2Item.md) \| [`Select2Item`](../interfaces/Select2Item.md)[]

Returns the current data.

##### Returns

[`Select2Item`](../interfaces/Select2Item.md) \| [`Select2Item`](../interfaces/Select2Item.md)[]

The selected item(s).

#### Set Signature

> **set** **data**(`value`): `void`

Sets the current data.

##### Parameters

###### value

The data to set.

[`Select2Item`](../interfaces/Select2Item.md) | [`Select2Item`](../interfaces/Select2Item.md)[]

##### Returns

`void`

***

### dropdown

#### Get Signature

> **get** **dropdown**(): `HTMLElement`

Returns the dropdown element.

##### Returns

`HTMLElement`

The dropdown element.

***

### isFocused

#### Get Signature

> **get** **isFocused**(): `boolean`

Whether the widget is focused.

##### Returns

`boolean`

True when focused.

***

### isMultiple

#### Get Signature

> **get** **isMultiple**(): `boolean`

Whether the widget allows multiple selection.

##### Returns

`boolean`

True when multiple.

***

### opened

#### Get Signature

> **get** **opened**(): `boolean`

Whether the dropdown is open.

##### Returns

`boolean`

True when open.

***

### search

#### Get Signature

> **get** **search**(): `HTMLInputElement`

Returns the search input element.

##### Returns

`HTMLInputElement`

The search input.

***

### val

#### Get Signature

> **get** **val**(): `string` \| `string`[]

Returns the current value.

##### Returns

`string` \| `string`[]

The value.

#### Set Signature

> **set** **val**(`value`): `void`

Sets the current value.

##### Parameters

###### value

The value to set.

`string` | `string`[]

##### Returns

`void`

## Methods

### close()

> **close**(): `void`

Closes the dropdown.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Destroys the Select2 instance.

#### Returns

`void`

***

### disable()

> **disable**(): `void`

Disables the Select2 widget.

#### Returns

`void`

***

### enable()

> **enable**(`enabled?`): `void`

Enables or disables the Select2 widget.

#### Parameters

##### enabled?

`boolean`

Whether to enable.

#### Returns

`void`

***

### focus()

> **focus**(): `void`

Focuses the search input.

#### Returns

`void`

***

### open()

> **open**(): `boolean`

Opens the dropdown.

#### Returns

`boolean`

True when opened.

***

### positionDropdown()

> **positionDropdown**(): `void`

Repositions the dropdown.

#### Returns

`void`

***

### readonly()

> **readonly**(`value?`): `void`

Sets the read-only state.

#### Parameters

##### value?

`boolean`

Whether to enable read-only mode.

#### Returns

`void`

***

### getInstance()

> `static` **getInstance**(`el`): `Select2`

Returns the Select2 instance attached to an element, or null.

#### Parameters

##### el

[`Select2Element`](../type-aliases/Select2Element.md)

The element.

#### Returns

`Select2`

The Select2 instance, or null.

***

### highlightMatch()

> `static` **highlightMatch**(`text`, `term`): [`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

Highlights the matching portion of text for a search term.

#### Parameters

##### text

`string`

The text to highlight.

##### term

`string`

The search term.

#### Returns

[`Select2FormatResult`](../type-aliases/Select2FormatResult.md)

The highlighted result.

***

### stripDiacritics()

> `static` **stripDiacritics**(`str`): `string`

Strips diacritics from a string for accent-insensitive matching.

#### Parameters

##### str

`string`

The string to process.

#### Returns

`string`

The string with diacritics removed.
