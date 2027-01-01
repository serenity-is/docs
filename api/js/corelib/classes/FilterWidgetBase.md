[@serenity-is/corelib](../README.md) / FilterWidgetBase

# Class: FilterWidgetBase\<P\>

Defined in: [src/ui/filtering/filterwidgetbase.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/filterwidgetbase.ts)

Base widget that owns a [FilterStore](FilterStore.md) and reacts to its changes.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Extended by

- [`FilterDisplayBar`](FilterDisplayBar.md)
- [`FilterPanel`](FilterPanel.md)

## Type Parameters

### P

`P` = \{ \}

Widget props type.

## Constructors

### Constructor

> **new FilterWidgetBase**\<`P`\>(`props`): `FilterWidgetBase`\<`P`\>

Creates a filter widget base.

#### Parameters

##### props

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props.

#### Returns

`FilterWidgetBase`\<`P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

## Methods

### destroy()

> **destroy**(): `void`

Cleans up the filter store subscription.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### filterStoreChanged()

> `protected` **filterStoreChanged**(): `void`

Hook invoked when the filter store changes.

#### Returns

`void`

***

### get\_store()

> **get\_store**(): [`FilterStore`](FilterStore.md)

Returns the filter store.

#### Returns

[`FilterStore`](FilterStore.md)

The filter store.

***

### set\_store()

> **set\_store**(`value`): `void`

Sets the filter store and subscribes to its changes.

#### Parameters

##### value

[`FilterStore`](FilterStore.md)

The filter store.

#### Returns

`void`

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
