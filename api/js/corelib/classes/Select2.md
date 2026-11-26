[@serenity-is/corelib](../README.md) / Select2

# Class: Select2

Defined in: [src/ui/editors/select2.tsx:647](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L647)

A searchable select widget ported from Select2.

## Constructors

### Constructor

> **new Select2**(`opts?`): `Select2`

Defined in: [src/ui/editors/select2.tsx:655](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L655)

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

Defined in: [src/ui/editors/select2.tsx:835](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L835)

Default ajax options.

***

### defaults

> `readonly` `static` **defaults**: [`Select2Options`](../interfaces/Select2Options.md)

Defined in: [src/ui/editors/select2.tsx:844](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L844)

Default options for the Select2 widget.

## Accessors

### container

#### Get Signature

> **get** **container**(): `HTMLElement`

Defined in: [src/ui/editors/select2.tsx:699](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L699)

Returns the container element.

##### Returns

`HTMLElement`

The container element.

***

### data

#### Get Signature

> **get** **data**(): [`Select2Item`](../interfaces/Select2Item.md) \| [`Select2Item`](../interfaces/Select2Item.md)[]

Defined in: [src/ui/editors/select2.tsx:722](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L722)

Returns the current data.

##### Returns

[`Select2Item`](../interfaces/Select2Item.md) \| [`Select2Item`](../interfaces/Select2Item.md)[]

The selected item(s).

#### Set Signature

> **set** **data**(`value`): `void`

Defined in: [src/ui/editors/select2.tsx:728](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L728)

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

Defined in: [src/ui/editors/select2.tsx:707](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L707)

Returns the dropdown element.

##### Returns

`HTMLElement`

The dropdown element.

***

### isFocused

#### Get Signature

> **get** **isFocused**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:758](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L758)

Whether the widget is focused.

##### Returns

`boolean`

True when focused.

***

### isMultiple

#### Get Signature

> **get** **isMultiple**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:766](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L766)

Whether the widget allows multiple selection.

##### Returns

`boolean`

True when multiple.

***

### opened

#### Get Signature

> **get** **opened**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:774](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L774)

Whether the dropdown is open.

##### Returns

`boolean`

True when open.

***

### search

#### Get Signature

> **get** **search**(): `HTMLInputElement`

Defined in: [src/ui/editors/select2.tsx:805](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L805)

Returns the search input element.

##### Returns

`HTMLInputElement`

The search input.

***

### val

#### Get Signature

> **get** **val**(): `string` \| `string`[]

Defined in: [src/ui/editors/select2.tsx:813](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L813)

Returns the current value.

##### Returns

`string` \| `string`[]

The value.

#### Set Signature

> **set** **val**(`value`): `void`

Defined in: [src/ui/editors/select2.tsx:819](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L819)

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

Defined in: [src/ui/editors/select2.tsx:691](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L691)

Closes the dropdown.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/editors/select2.tsx:714](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L714)

Destroys the Select2 instance.

#### Returns

`void`

***

### disable()

> **disable**(): `void`

Defined in: [src/ui/editors/select2.tsx:735](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L735)

Disables the Select2 widget.

#### Returns

`void`

***

### enable()

> **enable**(`enabled?`): `void`

Defined in: [src/ui/editors/select2.tsx:743](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L743)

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

Defined in: [src/ui/editors/select2.tsx:750](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L750)

Focuses the search input.

#### Returns

`void`

***

### open()

> **open**(): `boolean`

Defined in: [src/ui/editors/select2.tsx:782](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L782)

Opens the dropdown.

#### Returns

`boolean`

True when opened.

***

### positionDropdown()

> **positionDropdown**(): `void`

Defined in: [src/ui/editors/select2.tsx:789](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L789)

Repositions the dropdown.

#### Returns

`void`

***

### readonly()

> **readonly**(`value?`): `void`

Defined in: [src/ui/editors/select2.tsx:797](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L797)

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

Defined in: [src/ui/editors/select2.tsx:828](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L828)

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

Defined in: [src/ui/editors/select2.tsx:911](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L911)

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

Defined in: [src/ui/editors/select2.tsx:929](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/select2.tsx#L929)

Strips diacritics from a string for accent-insensitive matching.

#### Parameters

##### str

`string`

The string to process.

#### Returns

`string`

The string with diacritics removed.
