[@serenity-is/corelib](../README.md) / BooleanEditor

# Class: BooleanEditor\<P\>

Defined in: [src/ui/editors/booleaneditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/booleaneditor.tsx)

An editor that renders a checkbox, or a switch with the `switch` option, for boolean values.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`BooleanEditorOptions`](../interfaces/BooleanEditorOptions.md) = [`BooleanEditorOptions`](../interfaces/BooleanEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new BooleanEditor**\<`P`\>(`props`): `BooleanEditor`\<`P`\>

Creates a boolean editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`BooleanEditor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### domNode

> `readonly` **domNode**: `HTMLInputElement`

The checkbox input element that backs the editor.

#### Overrides

[`Widget`](Widget.md).[`domNode`](Widget.md#domnode)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

## Accessors

### value

#### Get Signature

> **get** **value**(): `boolean`

Returns the current boolean value.

##### Returns

`boolean`

True when the checkbox is checked.

#### Set Signature

> **set** **value**(`value`): `void`

Sets the boolean value.

##### Parameters

###### value

`boolean`

The boolean value to set.

## Methods

### get\_value()

> `protected` **get\_value**(): `boolean`

Returns the current boolean value.

#### Returns

`boolean`

True when the checkbox is checked.

***

### set\_value()

> `protected` **set\_value**(`value`): `void`

Sets the boolean value.

#### Parameters

##### value

`boolean`

The boolean value to set.

#### Returns

`void`

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Creates the default checkbox input element.

#### Returns

`HTMLInputElement`

The checkbox input element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
