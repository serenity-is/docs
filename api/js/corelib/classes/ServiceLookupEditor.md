[@serenity-is/corelib](../README.md) / ServiceLookupEditor

# Class: ServiceLookupEditor\<P, TItem\>

Defined in: [src/ui/editors/servicelookupeditor.ts:333](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L333)

An editor that renders a combobox over service list results.

## Extends

- [`ServiceLookupEditorBase`](ServiceLookupEditorBase.md)\<[`ServiceLookupEditorOptions`](../interfaces/ServiceLookupEditorOptions.md), `TItem`\>

## Type Parameters

### P

`P` *extends* [`ServiceLookupEditorOptions`](../interfaces/ServiceLookupEditorOptions.md) = [`ServiceLookupEditorOptions`](../interfaces/ServiceLookupEditorOptions.md)

Widget props type.

### TItem

`TItem` = `any`

The item type.

## Constructors

### Constructor

> **new ServiceLookupEditor**\<`P`, `TItem`\>(`props`): `ServiceLookupEditor`\<`P`, `TItem`\>

Defined in: [src/ui/editors/servicelookupeditor.ts:340](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L340)

Creates a service lookup editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`ServiceLookupEditor`\<`P`, `TItem`\>

#### Overrides

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`constructor`](ServiceLookupEditorBase.md#constructor)

## Properties

### cascadeLink

> `protected` **cascadeLink**: [`CascadedWidgetLink`](CascadedWidgetLink.md)\<[`Widget`](Widget.md)\<`any`\>\>

Defined in: [src/ui/editors/comboboxeditor.tsx:1172](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1172)

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`cascadeLink`](ServiceLookupEditorBase.md#cascadelink)

***

### domNode

> `readonly` **domNode**: `HTMLInputElement`

Defined in: [src/ui/editors/comboboxeditor.tsx:168](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L168)

The hidden input element that backs the combobox editor.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`domNode`](ServiceLookupEditorBase.md#domnode)

***

### idPrefix

> `readonly` **idPrefix**: `string`

Defined in: [src/ui/widgets/widget.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L96)

The id prefix used for this widget's child element ids.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`idPrefix`](ServiceLookupEditorBase.md#idprefix)

***

### lastCreateTerm

> `protected` **lastCreateTerm**: `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:174](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L174)

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`lastCreateTerm`](ServiceLookupEditorBase.md#lastcreateterm)

***

### onInitNewEntity()

> **onInitNewEntity**: (`entity`) => `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1465](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1465)

Callback invoked to initialize a new entity for in-place add.

#### Parameters

##### entity

`TItem`

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`onInitNewEntity`](ServiceLookupEditorBase.md#oninitnewentity)

***

### openDialogAsPanel

> **openDialogAsPanel**: `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:1606](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1606)

Whether the in-place add dialog opens as a panel.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`openDialogAsPanel`](ServiceLookupEditorBase.md#opendialogaspanel)

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<[`EditorProps`](../type-aliases/EditorProps.md)\<[`ServiceLookupEditorOptions`](../interfaces/ServiceLookupEditorOptions.md)\>\>

Defined in: [src/ui/widgets/widget.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L92)

The widget's options/props.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`options`](ServiceLookupEditorBase.md#options)

***

### uniqueName

> `readonly` **uniqueName**: `string`

Defined in: [src/ui/widgets/widget.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L94)

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`uniqueName`](ServiceLookupEditorBase.md#uniquename)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/editors/servicelookupeditor.ts:334](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L334)

#### Overrides

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`[typeInfo]`](ServiceLookupEditorBase.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Defined in: [src/ui/widgets/widget.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L106)

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`defaultDeferInit`](ServiceLookupEditorBase.md#defaultdeferinit)

***

### defaults

> `readonly` `static` **defaults**: [`ComboboxEditorDefaults`](../interfaces/ComboboxEditorDefaults.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:424](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L424)

The defaults of the combobox editors, see [ComboboxEditorDefaults](../interfaces/ComboboxEditorDefaults.md).

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`defaults`](ServiceLookupEditorBase.md#defaults)

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

Defined in: [src/ui/widgets/widget.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L530)

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`isComponent`](ServiceLookupEditorBase.md#iscomponent)

## Accessors

### cascadeField

#### Get Signature

> **get** **cascadeField**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1243](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1243)

Returns the cascade field name.

##### Returns

`string`

The cascade field.

#### Set Signature

> **set** **cascadeField**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1257](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1257)

Sets the cascade field name.

##### Parameters

###### value

`string`

The field name used for cascading.

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`cascadeField`](ServiceLookupEditorBase.md#cascadefield)

***

### cascadeFrom

#### Get Signature

> **get** **cascadeFrom**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1210](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1210)

Returns the cascade-from parent id.

##### Returns

`string`

The parent id.

#### Set Signature

> **set** **cascadeFrom**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1227](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1227)

Sets the cascade-from parent id.

##### Parameters

###### value

`string`

The parent editor id to cascade from.

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`cascadeFrom`](ServiceLookupEditorBase.md#cascadefrom)

***

### cascadeValue

#### Get Signature

> **get** **cascadeValue**(): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:1273](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1273)

Returns the cascade value.

##### Returns

`any`

The cascade value.

#### Set Signature

> **set** **cascadeValue**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1291](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1291)

Sets the cascade value.

##### Parameters

###### value

`any`

The cascade value to filter by.

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`cascadeValue`](ServiceLookupEditorBase.md#cascadevalue)

***

### comboboxOptions

#### Get Signature

> **get** `protected` **comboboxOptions**(): [`ComboboxCommonOptions`](../interfaces/ComboboxCommonOptions.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:520](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L520)

The options of the editor that the comboboxes share, see [ComboboxCommonOptions](../interfaces/ComboboxCommonOptions.md).

##### Returns

[`ComboboxCommonOptions`](../interfaces/ComboboxCommonOptions.md)

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`comboboxOptions`](ServiceLookupEditorBase.md#comboboxoptions)

***

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L216)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`element`](ServiceLookupEditorBase.md#element)

***

### filterField

#### Get Signature

> **get** **filterField**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1320](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1320)

Returns the filter field name.

##### Returns

`string`

The filter field.

#### Set Signature

> **set** **filterField**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1334](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1334)

Sets the filter field name.

##### Parameters

###### value

`string`

The field name used for filtering.

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`filterField`](ServiceLookupEditorBase.md#filterfield)

***

### filterValue

#### Get Signature

> **get** **filterValue**(): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:1350](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1350)

Returns the filter value.

##### Returns

`any`

The filter value.

#### Set Signature

> **set** **filterValue**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1368](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1368)

Sets the filter value.

##### Parameters

###### value

`any`

The filter value to apply.

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`filterValue`](ServiceLookupEditorBase.md#filtervalue)

***

### initialized

#### Get Signature

> **get** `protected` **initialized**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:137](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L137)

Whether the widget is initialized: always for one that initializes in its constructor, and for one that
defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)), once its [deferredInit](#deferredinit) is done.

##### Returns

`boolean`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`initialized`](ServiceLookupEditorBase.md#initialized)

***

### itemById

#### Get Signature

> **get** `protected` **itemById**(): `object`

Defined in: [src/ui/editors/comboboxeditor.tsx:693](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L693)

##### Returns

`object`

#### Set Signature

> **set** `protected` **itemById**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:700](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L700)

##### Parameters

###### value

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`itemById`](ServiceLookupEditorBase.md#itembyid)

***

### itemFilter

#### Get Signature

> **get** **itemFilter**(): (`item`) => `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:1304](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1304)

A filter of the items that the editor offers, e.g. the ones that suit the value of another field. It doesn't
change the items, so the selected one is still shown when it doesn't pass. It applies to the editors whose items
are in place, e.g. a select editor, not to the ones that search them on the server.

##### Returns

> (`item`): `boolean`

###### Parameters

###### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>

###### Returns

`boolean`

#### Set Signature

> **set** **itemFilter**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1308](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1308)

##### Parameters

###### value

(`item`) => `boolean`

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`itemFilter`](ServiceLookupEditorBase.md#itemfilter)

***

### items

#### Get Signature

> **get** **items**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

Defined in: [src/ui/editors/comboboxeditor.tsx:674](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L674)

Returns the items in the editor.

##### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

The items.

#### Set Signature

> **set** **items**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:683](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L683)

Sets the items in the editor.

##### Parameters

###### value

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

The combobox items to set.

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`items`](ServiceLookupEditorBase.md#items)

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L503)

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`props`](ServiceLookupEditorBase.md#props)

***

### readOnly

#### Get Signature

> **get** **readOnly**(): `boolean`

Defined in: [src/ui/editors/editorwidget.ts:42](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/editorwidget.ts#L42)

Returns whether the editor is read-only.

##### Returns

`boolean`

True when read-only.

#### Set Signature

> **set** **readOnly**(`value`): `void`

Defined in: [src/ui/editors/editorwidget.ts:48](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/editorwidget.ts#L48)

Sets whether the editor is read-only.

##### Parameters

###### value

`boolean`

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`readOnly`](ServiceLookupEditorBase.md#readonly)

***

### selectedItem

#### Get Signature

> **get** **selectedItem**(): `TItem`

Defined in: [src/ui/editors/comboboxeditor.tsx:1052](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1052)

Returns the currently selected item.

##### Returns

`TItem`

The selected item, or null.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`selectedItem`](ServiceLookupEditorBase.md#selecteditem)

***

### selectedItems

#### Get Signature

> **get** **selectedItems**(): `TItem`[]

Defined in: [src/ui/editors/comboboxeditor.tsx:1067](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1067)

Returns the currently selected items.

##### Returns

`TItem`[]

The selected items.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`selectedItems`](ServiceLookupEditorBase.md#selecteditems)

***

### selectionLoadState

#### Get Signature

> **get** **selectionLoadState**(): `"error"` \| `"loading"` \| `"idle"`

Defined in: [src/ui/editors/comboboxeditor.tsx:247](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L247)

Returns the current state of the initial selection load.
"idle" means there is no pending or failed load. It does not guarantee
that an item is currently selected.

##### Returns

`"error"` \| `"loading"` \| `"idle"`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`selectionLoadState`](ServiceLookupEditorBase.md#selectionloadstate)

***

### text

#### Get Signature

> **get** **text**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1127](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1127)

Returns the display text of the current selection.

##### Returns

`string`

The comma-joined display text of the selected item(s).

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`text`](ServiceLookupEditorBase.md#text)

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L129)

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`usesDeferredInit`](ServiceLookupEditorBase.md#usesdeferredinit)

***

### value

#### Get Signature

> **get** **value**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1023](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1023)

Returns the current value.

##### Returns

`string`

The value.

#### Set Signature

> **set** **value**(`v`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1044](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1044)

Sets the current value.

##### Parameters

###### v

`string`

The single value to set.

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`value`](ServiceLookupEditorBase.md#value)

***

### values

#### Get Signature

> **get** **values**(): `string`[]

Defined in: [src/ui/editors/comboboxeditor.tsx:1094](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1094)

Returns the current values.

##### Returns

`string`[]

The values.

#### Set Signature

> **set** **values**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1108](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1108)

Sets the current values.

##### Parameters

###### value

`string`[]

The array of selected values to set.

##### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`values`](ServiceLookupEditorBase.md#values)

## Methods

### abortPendingQuery()

> `protected` **abortPendingQuery**(): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:419](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L419)

Aborts any pending search query.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`abortPendingQuery`](ServiceLookupEditorBase.md#abortpendingquery)

***

### addCssClass()

> `protected` **addCssClass**(): `void`

Defined in: [src/ui/widgets/widget.ts:223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L223)

Adds the widget's CSS class to its DOM node.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`addCssClass`](ServiceLookupEditorBase.md#addcssclass)

***

### addInplaceCreate()

> `protected` **addInplaceCreate**(`addTitle`, `editTitle`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:806](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L806)

Adds the in-place create button.

#### Parameters

##### addTitle

`string`

Title for the add button.

##### editTitle

`string`

Title for the edit button.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`addInplaceCreate`](ServiceLookupEditorBase.md#addinplacecreate)

***

### addItem()

> **addItem**(`item`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:723](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L723)

Adds an item to the editor.

#### Parameters

##### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>

The item to add.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`addItem`](ServiceLookupEditorBase.md#additem)

***

### addOption()

> **addOption**(`key`, `text`, `source?`, `disabled?`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:747](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L747)

Adds an option to the editor.

#### Parameters

##### key

`string`

The option id.

##### text

`string`

The display text.

##### source?

`any`

Optional source item.

##### disabled?

`boolean`

Whether the option is disabled.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`addOption`](ServiceLookupEditorBase.md#addoption)

***

### addValidationRule()

#### Call Signature

> **addValidationRule**(`rule`, `uniqueName?`): `void`

Defined in: [src/ui/widgets/widget.ts:267](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L267)

Adds a validation rule to the widget's DOM node.

##### Parameters

###### rule

(`input`) => `string`

The validation rule function, or a unique name when the
  two-argument overload is used.

###### uniqueName?

`string`

A unique name for the rule, or the rule function when
  the two-argument overload is used.

##### Returns

`void`

##### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`addValidationRule`](ServiceLookupEditorBase.md#addvalidationrule)

#### Call Signature

> **addValidationRule**(`uniqueName`, `rule`): `void`

Defined in: [src/ui/widgets/widget.ts:268](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L268)

Adds a validation rule to the widget's DOM node.

##### Parameters

###### uniqueName

`string`

A unique name for the rule, or the rule function when
  the two-argument overload is used.

###### rule

(`input`) => `string`

The validation rule function, or a unique name when the
  two-argument overload is used.

##### Returns

`void`

##### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`addValidationRule`](ServiceLookupEditorBase.md#addvalidationrule)

***

### afterRender()

> `protected` **afterRender**(`callback`): `void`

Defined in: [src/ui/widgets/widget.ts:359](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L359)

Queues a callback to run after the widget's contents are rendered.

#### Parameters

##### callback

() => `void`

The callback to run after rendering.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`afterRender`](ServiceLookupEditorBase.md#afterrender)

***

### allowClear()

> `protected` **allowClear**(): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:400](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L400)

Whether the selection can be cleared.

#### Returns

`boolean`

True when clear is allowed.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`allowClear`](ServiceLookupEditorBase.md#allowclear)

***

### applyCheckList()

> `protected` **applyCheckList**(`opt`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:534](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L534)

Gives a checklist its options: the check boxes and the item that selects all the results of the list, and the
summary that takes the place of the choice of each selected item.

#### Parameters

##### opt

[`ComboboxOptions`](../interfaces/ComboboxOptions.md)

The options to change.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`applyCheckList`](ServiceLookupEditorBase.md#applychecklist)

***

### asyncSearch()

> `protected` **asyncSearch**(`query`): `Promise`\<[`ComboboxSearchResult`](../interfaces/ComboboxSearchResult.md)\<`TItem`\>\>

Defined in: [src/ui/editors/servicelookupeditor.ts:265](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L265)

Performs an asynchronous search over the service results.

#### Parameters

##### query

[`ComboboxSearchQuery`](../interfaces/ComboboxSearchQuery.md)

The search query.

#### Returns

`Promise`\<[`ComboboxSearchResult`](../interfaces/ComboboxSearchResult.md)\<`TItem`\>\>

A promise resolving to the search result.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`asyncSearch`](ServiceLookupEditorBase.md#asyncsearch)

***

### byId()

> `protected` **byId**\<`TElement`\>(`id`): [`Fluent`](../interfaces/Fluent.md)\<`TElement`\>

Defined in: [src/ui/widgets/widget.ts:279](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L279)

Finds a child element by its prefix-relative id.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### id

`string`

The id relative to the widget's id prefix.

#### Returns

[`Fluent`](../interfaces/Fluent.md)\<`TElement`\>

A [Fluent](../functions/Fluent.md) wrapper for the matching element.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`byId`](ServiceLookupEditorBase.md#byid)

***

### canSearch()

> `protected` **canSearch**(`byId`): `boolean`

Defined in: [src/ui/editors/servicelookupeditor.ts:250](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L250)

Whether a search can be performed.

#### Parameters

##### byId

`boolean`

Whether the search is by id.

#### Returns

`boolean`

True when searchable.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`canSearch`](ServiceLookupEditorBase.md#cansearch)

***

### cascadeItems()

> `protected` **cascadeItems**(`items`): `TItem`[]

Defined in: [src/ui/editors/comboboxeditor.tsx:1377](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1377)

Filters items by the cascade value.

#### Parameters

##### items

`TItem`[]

The items to filter.

#### Returns

`TItem`[]

The filtered items.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`cascadeItems`](ServiceLookupEditorBase.md#cascadeitems)

***

### change()

> **change**(`handler`): `void`

Defined in: [src/ui/widgets/widget.ts:310](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L310)

Registers a `change` handler on the widget's DOM node.

#### Parameters

##### handler

(`e`) => `void`

The change event handler.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`change`](ServiceLookupEditorBase.md#change)

***

### changeSelect2()

> **changeSelect2**(`handler`): `void`

Defined in: [src/ui/widgets/widget.ts:319](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L319)

Registers a `change` handler that ignores changes originating from
combobox setting values.

#### Parameters

##### handler

(`e`) => `void`

The change event handler.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`changeSelect2`](ServiceLookupEditorBase.md#changeselect2)

***

### clearItems()

> **clearItems**(): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:710](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L710)

Clears all items from the editor.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`clearItems`](ServiceLookupEditorBase.md#clearitems)

***

### createEditDialog()

> `protected` **createEditDialog**(`callback`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1455](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1455)

Creates an edit dialog for in-place add.

#### Parameters

##### callback

(`dlg`) => `void`

Callback invoked with the created dialog.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`createEditDialog`](ServiceLookupEditorBase.md#createeditdialog)

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/widgets/widget.ts:440](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L440)

Does the initialization of a widget that defers it (see [isDeferredInit](Widget.md#isdeferredinit)), once, when [init](#init) or
[initAsync](#initasync) is called after all its constructors are done. The base classes initialize what their
constructors would, e.g. the contents, the form or the columns, and a subclass does the work its constructor
would do after `await super.deferredInit()`, which may wait too. The part before its first await runs at once,
so a widget that is made and inited has its contents.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`deferredInit`](ServiceLookupEditorBase.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:212](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L212)

Disposes the combobox, unbinds the cascade link and delegates to the base destroy.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`destroy`](ServiceLookupEditorBase.md#destroy)

***

### editDialogDataChange()

> `protected` **editDialogDataChange**(): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1501](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1501)

Hook invoked when the edit dialog data changes.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`editDialogDataChange`](ServiceLookupEditorBase.md#editdialogdatachange)

***

### emptyItemText()

> `protected` **emptyItemText**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:291](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L291)

Returns the text for the empty item.

#### Returns

`string`

The empty item text.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`emptyItemText`](ServiceLookupEditorBase.md#emptyitemtext)

***

### ensureSelectionLoaded()

> **ensureSelectionLoaded**(): `Promise`\<`void`\>

Defined in: [src/ui/editors/comboboxeditor.tsx:257](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L257)

Waits for the current initial selection load, if necessary.

#### Returns

`Promise`\<`void`\>

A promise that resolves when the selection is loaded or rejects
if loading fails or is aborted. It resolves immediately when there is no
pending load.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`ensureSelectionLoaded`](ServiceLookupEditorBase.md#ensureselectionloaded)

***

### filterItems()

> `protected` **filterItems**(`items`): `TItem`[]

Defined in: [src/ui/editors/comboboxeditor.tsx:1404](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1404)

Filters items by the filter value.

#### Parameters

##### items

`TItem`[]

The items to filter.

#### Returns

`TItem`[]

The filtered items.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`filterItems`](ServiceLookupEditorBase.md#filteritems)

***

### findById()

> `protected` **findById**\<`TElement`\>(`id`): `TElement`

Defined in: [src/ui/widgets/widget.ts:291](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L291)

Finds a child element by its prefix-relative id.

#### Type Parameters

##### TElement

`TElement` *extends* `HTMLElement` = `HTMLElement`

#### Parameters

##### id

`string`

The id relative to the widget's id prefix.

#### Returns

`TElement`

The matching element, or null if not found.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`findById`](ServiceLookupEditorBase.md#findbyid)

***

### formatCheckListContent()

> `protected` **formatCheckListContent**(`item`, `query`): `string` \| `Element` \| `DocumentFragment` \| `SVGElement`

Defined in: [src/ui/editors/comboboxeditor.tsx:597](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L597)

Renders the icon of an item, when it has one, and its text, which the matching part of the search is marked in.

#### Parameters

##### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)

##### query

[`Select2QueryOptions`](../interfaces/Select2QueryOptions.md)

#### Returns

`string` \| `Element` \| `DocumentFragment` \| `SVGElement`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`formatCheckListContent`](ServiceLookupEditorBase.md#formatchecklistcontent)

***

### formatCheckListResult()

> `protected` **formatCheckListResult**(`item`, `container`, `query`): [`JSXElement`](../type-aliases/JSXElement.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:581](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L581)

Renders a result of a checklist, with a check box before it, which the styles mark when it is selected.

#### Parameters

##### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](../interfaces/Select2QueryOptions.md)

#### Returns

[`JSXElement`](../type-aliases/JSXElement.md)

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`formatCheckListResult`](ServiceLookupEditorBase.md#formatchecklistresult)

***

### formatSelectAll()

> `protected` **formatSelectAll**(`item`, `container`, `query`): [`JSXElement`](../type-aliases/JSXElement.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:591](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L591)

Renders the item that selects all the results of a checklist, or clears them, with a check box, and a text that
the select keeps up to date.

#### Parameters

##### item

[`ComboboxItem`](../interfaces/ComboboxItem.md)

##### container

`HTMLElement`

##### query

[`Select2QueryOptions`](../interfaces/Select2QueryOptions.md)

#### Returns

[`JSXElement`](../type-aliases/JSXElement.md)

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`formatSelectAll`](ServiceLookupEditorBase.md#formatselectall)

***

### get\_cascadeField()

> `protected` **get\_cascadeField**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1235](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1235)

Returns the cascade field name.

#### Returns

`string`

The cascade field.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_cascadeField`](ServiceLookupEditorBase.md#get_cascadefield)

***

### get\_cascadeFrom()

> `protected` **get\_cascadeFrom**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1202](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1202)

Returns the cascade-from parent id.

#### Returns

`string`

The parent id.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_cascadeFrom`](ServiceLookupEditorBase.md#get_cascadefrom)

***

### get\_cascadeValue()

> `protected` **get\_cascadeValue**(): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:1265](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1265)

Returns the cascade value.

#### Returns

`any`

The cascade value.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_cascadeValue`](ServiceLookupEditorBase.md#get_cascadevalue)

***

### get\_delimited()

> **get\_delimited**(): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:666](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L666)

Returns whether the value is delimited.

#### Returns

`boolean`

True when delimited.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_delimited`](ServiceLookupEditorBase.md#get_delimited)

***

### get\_filterField()

> `protected` **get\_filterField**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1312](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1312)

#### Returns

`string`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_filterField`](ServiceLookupEditorBase.md#get_filterfield)

***

### get\_filterValue()

> `protected` **get\_filterValue**(): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:1342](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1342)

Returns the filter value.

#### Returns

`any`

The filter value.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_filterValue`](ServiceLookupEditorBase.md#get_filtervalue)

***

### get\_itemByKey()

> `protected` **get\_itemByKey**(): `object`

Defined in: [src/ui/editors/comboboxeditor.tsx:978](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L978)

Returns the item-by-id map.

#### Returns

`object`

The item map.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_itemByKey`](ServiceLookupEditorBase.md#get_itembykey)

***

### get\_items()

> `protected` **get\_items**(): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

Defined in: [src/ui/editors/comboboxeditor.tsx:970](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L970)

Returns the items in the editor.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

The items.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_items`](ServiceLookupEditorBase.md#get_items)

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:1135](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1135)

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_readOnly`](ServiceLookupEditorBase.md#get_readonly)

***

### get\_text()

> `protected` **get\_text**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1116](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1116)

Returns the display text of the current selection.

#### Returns

`string`

The text.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_text`](ServiceLookupEditorBase.md#get_text)

***

### get\_value()

> **get\_value**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:1015](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1015)

Returns the current value.

#### Returns

`string`

The value.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_value`](ServiceLookupEditorBase.md#get_value)

***

### get\_values()

> `protected` **get\_values**(): `string`[]

Defined in: [src/ui/editors/comboboxeditor.tsx:1086](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1086)

Returns the current values.

#### Returns

`string`[]

The values.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`get_values`](ServiceLookupEditorBase.md#get_values)

***

### getCascadeCriteria()

> `protected` **getCascadeCriteria**(): `any`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:124](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L124)

Returns the cascade criteria for the request.

#### Returns

`any`[]

The cascade criteria.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getCascadeCriteria`](ServiceLookupEditorBase.md#getcascadecriteria)

***

### getCascadeFromValue()

> `protected` **getCascadeFromValue**(`parent`): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:1168](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1168)

Returns the cascade value from a parent widget.

#### Parameters

##### parent

[`Widget`](Widget.md)\<`any`\>

The parent widget.

#### Returns

`any`

The cascade value.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getCascadeFromValue`](ServiceLookupEditorBase.md#getcascadefromvalue)

***

### getComboboxContainer()

> `protected` **getComboboxContainer**(): `HTMLElement`

Defined in: [src/ui/editors/comboboxeditor.tsx:962](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L962)

Returns the combobox container element.

#### Returns

`HTMLElement`

The container element.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getComboboxContainer`](ServiceLookupEditorBase.md#getcomboboxcontainer)

***

### getComboboxOptions()

> `protected` **getComboboxOptions**(): [`ComboboxOptions`](../interfaces/ComboboxOptions.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:433](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L433)

Returns the combobox options for this editor.

#### Returns

[`ComboboxOptions`](../interfaces/ComboboxOptions.md)

Combobox options.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getComboboxOptions`](ServiceLookupEditorBase.md#getcomboboxoptions)

***

### getCreateSearchChoice()

> **getCreateSearchChoice**(`getName`): (`s`, `results?`) => `object`

Defined in: [src/ui/editors/comboboxeditor.tsx:881](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L881)

Returns a callback that creates a search choice for a term.

#### Parameters

##### getName

(`z`) => `string`

Optional callback to get the name of an item.

#### Returns

The search choice callback.

> (`s`, `results?`): `object`

##### Parameters

###### s

`string`

###### results?

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`TItem`\>[]

##### Returns

`object`

###### id

> **id**: `string`

###### text

> **text**: `string`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getCreateSearchChoice`](ServiceLookupEditorBase.md#getcreatesearchchoice)

***

### getCriteria()

> `protected` **getCriteria**(`query`): `any`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:184](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L184)

Returns the combined criteria for the request.

#### Parameters

##### query

[`ComboboxSearchQuery`](../interfaces/ComboboxSearchQuery.md)

The search query.

#### Returns

`any`[]

The criteria.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getCriteria`](ServiceLookupEditorBase.md#getcriteria)

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Defined in: [src/ui/widgets/widget.ts:231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L231)

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getCssClass`](ServiceLookupEditorBase.md#getcssclass)

***

### getCssClassField()

> `protected` **getCssClassField**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:769](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L769)

Returns the field of an item that holds its CSS class, see [ComboboxCommonOptions.cssClassField](../interfaces/ComboboxCommonOptions.md#cssclassfield), which a
lookup can also tell in its script.

#### Returns

`string`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getCssClassField`](ServiceLookupEditorBase.md#getcssclassfield)

***

### getCustomAttribute()

> `protected` **getCustomAttribute**\<`TAttr`\>(`attrType`, `inherit`): `TAttr`

Defined in: [src/ui/widgets/widget.ts:351](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L351)

Returns a custom attribute applied to the widget's type.

#### Type Parameters

##### TAttr

`TAttr` *extends* [`CustomAttribute`](CustomAttribute.md)

#### Parameters

##### attrType

(...`args`) => `TAttr`

The attribute type to look up.

##### inherit

`boolean` = `true`

Whether to search inherited types; defaults to true.

#### Returns

`TAttr`

The matching attribute, or null.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getCustomAttribute`](ServiceLookupEditorBase.md#getcustomattribute)

***

### getDialogType()

> `protected` **getDialogType**(): [`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

Defined in: [src/ui/editors/comboboxeditor.tsx:1430](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1430)

Returns the dialog type used for in-place add.

#### Returns

[`DialogType`](../type-aliases/DialogType.md) \| `PromiseLike`\<[`DialogType`](../type-aliases/DialogType.md)\>

The dialog type.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getDialogType`](ServiceLookupEditorBase.md#getdialogtype)

***

### getDialogTypeKey()

> `protected` **getDialogTypeKey**(): `string`

Defined in: [src/ui/editors/servicelookupeditor.ts:59](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L59)

Returns the dialog type key for in-place add.

#### Returns

`string`

The dialog type key.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getDialogTypeKey`](ServiceLookupEditorBase.md#getdialogtypekey)

***

### getEditValue()

> **getEditValue**(`property`, `target`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:949](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L949)

Gets the edit value into a target object.

#### Parameters

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item.

##### target

`any`

The target object.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getEditValue`](ServiceLookupEditorBase.md#geteditvalue)

***

### getFilterCriteria()

> `protected` **getFilterCriteria**(): `any`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L146)

Returns the filter criteria for the request.

#### Returns

`any`[]

The filter criteria.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getFilterCriteria`](ServiceLookupEditorBase.md#getfiltercriteria)

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L302)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getGridField`](ServiceLookupEditorBase.md#getgridfield)

***

### getIconField()

> `protected` **getIconField**(): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:356](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L356)

Gets the name of the icon field.

#### Returns

`any`

The name of the icon field.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getIconField`](ServiceLookupEditorBase.md#geticonfield)

***

### getIdField()

> `protected` **getIdField**(): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:308](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L308)

Returns the id field name.

#### Returns

`any`

The id field.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getIdField`](ServiceLookupEditorBase.md#getidfield)

***

### getIdListCriteria()

> `protected` **getIdListCriteria**(`idList`): `any`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:162](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L162)

Returns the criteria for the given id list.

#### Parameters

##### idList

`any`[]

The id list.

#### Returns

`any`[]

The criteria.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getIdListCriteria`](ServiceLookupEditorBase.md#getidlistcriteria)

***

### getIncludeColumns()

> `protected` **getIncludeColumns**(): `string`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L98)

Returns the columns to include in the request.

#### Returns

`string`[]

The include columns.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getIncludeColumns`](ServiceLookupEditorBase.md#getincludecolumns)

***

### getListRequest()

> `protected` **getListRequest**(`query`): [`ListRequest`](../interfaces/ListRequest.md)

Defined in: [src/ui/editors/servicelookupeditor.ts:195](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L195)

Returns the list request for the given query.

#### Parameters

##### query

[`ComboboxSearchQuery`](../interfaces/ComboboxSearchQuery.md)

The search query.

#### Returns

[`ListRequest`](../interfaces/ListRequest.md)

The list request.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getListRequest`](ServiceLookupEditorBase.md#getlistrequest)

***

### getPageSize()

> `protected` **getPageSize**(): `number`

Defined in: [src/ui/editors/comboboxeditor.tsx:300](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L300)

Returns the page size for paged searches.

#### Returns

`number`

The page size.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getPageSize`](ServiceLookupEditorBase.md#getpagesize)

***

### getSelectedItemAsync()

> **getSelectedItemAsync**(): `Promise`\<`TItem`\>

Defined in: [src/ui/editors/comboboxeditor.tsx:265](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L265)

Waits for the current initial selection load and returns the selected item.

#### Returns

`Promise`\<`TItem`\>

The selected item, or null when nothing is selected.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getSelectedItemAsync`](ServiceLookupEditorBase.md#getselecteditemasync)

***

### getSelectedItemsAsync()

> **getSelectedItemsAsync**(): `Promise`\<`TItem`[]\>

Defined in: [src/ui/editors/comboboxeditor.tsx:274](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L274)

Waits for the current initial selection load and returns the selected items.

#### Returns

`Promise`\<`TItem`[]\>

The selected items.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getSelectedItemsAsync`](ServiceLookupEditorBase.md#getselecteditemsasync)

***

### getService()

> `protected` **getService**(): `string`

Defined in: [src/ui/editors/servicelookupeditor.ts:78](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L78)

Returns the service endpoint path.

#### Returns

`string`

The service path.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getService`](ServiceLookupEditorBase.md#getservice)

***

### getServiceCallOptions()

> `protected` **getServiceCallOptions**(`query`): [`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>\>

Defined in: [src/ui/editors/servicelookupeditor.ts:228](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L228)

Returns the service call options for the given query.

#### Parameters

##### query

[`ComboboxSearchQuery`](../interfaces/ComboboxSearchQuery.md)

The search query.

#### Returns

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`ListResponse`](../interfaces/ListResponse.md)\<`TItem`\>\>

Service options.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getServiceCallOptions`](ServiceLookupEditorBase.md#getservicecalloptions)

***

### getServiceUrl()

> `protected` **getServiceUrl**(): `string`

Defined in: [src/ui/editors/servicelookupeditor.ts:86](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L86)

Returns the resolved service URL.

#### Returns

`string`

The service URL.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getServiceUrl`](ServiceLookupEditorBase.md#getserviceurl)

***

### getSort()

> `protected` **getSort**(): `any`[]

Defined in: [src/ui/editors/servicelookupeditor.ts:116](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L116)

Returns the sort order for results.

#### Returns

`any`[]

The sort descriptors.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getSort`](ServiceLookupEditorBase.md#getsort)

***

### getTextField()

> `protected` **getTextField**(): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:328](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L328)

Returns the text field name.

#### Returns

`any`

The text field.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getTextField`](ServiceLookupEditorBase.md#gettextfield)

***

### getTextKeyField()

> `protected` **getTextKeyField**(): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:761](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L761)

Returns the field of an item that holds its local text key, see [ComboboxCommonOptions.textKeyField](../interfaces/ComboboxCommonOptions.md#textkeyfield), which
a lookup can also tell in its script, e.g. one of a table that keeps its texts as keys.

#### Returns

`string`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getTextKeyField`](ServiceLookupEditorBase.md#gettextkeyfield)

***

### getTypeDelay()

> `protected` **getTypeDelay**(): `any`

Defined in: [src/ui/editors/comboboxeditor.tsx:283](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L283)

Returns the type delay for searching.

#### Returns

`any`

The delay in milliseconds.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getTypeDelay`](ServiceLookupEditorBase.md#gettypedelay)

***

### hasAsyncSource()

> `protected` **hasAsyncSource**(): `boolean`

Defined in: [src/ui/editors/servicelookupeditor.ts:241](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/servicelookupeditor.ts#L241)

Whether the editor has an asynchronous item source.

#### Returns

`boolean`

True.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`hasAsyncSource`](ServiceLookupEditorBase.md#hasasyncsource)

***

### init()

> **init**(): `this`

Defined in: [src/ui/widgets/widget.ts:375](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L375)

Initializes the widget: one that defers its initialization (see [isDeferredInit](Widget.md#isdeferredinit)) starts it, and it may end
later, see [initAsync](#initasync); others are initialized by their constructors already.

#### Returns

`this`

This widget instance.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`init`](ServiceLookupEditorBase.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`ServiceLookupEditor`\<`P`, `TItem`\>\>

Defined in: [src/ui/widgets/widget.ts:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L388)

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`ServiceLookupEditor`\<`P`, `TItem`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`initAsync`](ServiceLookupEditorBase.md#initasync)

***

### initNewEntity()

> `protected` **initNewEntity**(`entity`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1471](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1471)

Initializes a new entity with cascade/filter values.

#### Parameters

##### entity

`TItem`

The new entity.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`initNewEntity`](ServiceLookupEditorBase.md#initnewentity)

***

### initNow()

> `protected` **initNow**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L146)

Starts the initialization of a widget that defers it, if it hasn't started, and tells whether it is
initialized now, e.g. as it had nothing to wait for. A method that needs the widget initialized waits for
[initAsync](#initasync) when it is not, e.g. `if (!this.initNow()) return void this.initAsync().then(...)`.

#### Returns

`boolean`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`initNow`](ServiceLookupEditorBase.md#initnow)

***

### inplaceCreateClick()

> `protected` **inplaceCreateClick**(`e`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1523](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1523)

Handles the in-place create button click.

#### Parameters

##### e

`Event`

The click event.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`inplaceCreateClick`](ServiceLookupEditorBase.md#inplacecreateclick)

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Defined in: [src/ui/widgets/widget.ts:462](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L462)

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`internalRenderContents`](ServiceLookupEditorBase.md#internalrendercontents)

***

### isAutoComplete()

> `protected` **isAutoComplete**(): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:872](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L872)

Whether arbitrary values are allowed.

#### Returns

`boolean`

True when auto-complete is enabled.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`isAutoComplete`](ServiceLookupEditorBase.md#isautocomplete)

***

### isMultiple()

> `protected` **isMultiple**(): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:409](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L409)

Whether multiple items can be selected.

#### Returns

`boolean`

True when multiple.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`isMultiple`](ServiceLookupEditorBase.md#ismultiple)

***

### itemCssClass()

> `protected` **itemCssClass**(`item`): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:777](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L777)

Returns the CSS class of an item, from the field that the editor or its source gives, see
[ComboboxCommonOptions.cssClassField](../interfaces/ComboboxCommonOptions.md#cssclassfield).

#### Parameters

##### item

`any`

#### Returns

`string`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`itemCssClass`](ServiceLookupEditorBase.md#itemcssclass)

***

### itemDisabled()

> `protected` **itemDisabled**(`item`): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:348](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L348)

Whether an item is disabled.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`boolean`

True when disabled.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`itemDisabled`](ServiceLookupEditorBase.md#itemdisabled)

***

### itemIcon()

> `protected` **itemIcon**(`item`): [`IconClassName`](../type-aliases/IconClassName.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:365](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L365)

Returns the icon of an item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

[`IconClassName`](../type-aliases/IconClassName.md)

The item icon.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`itemIcon`](ServiceLookupEditorBase.md#itemicon)

***

### itemId()

> `protected` **itemId**(`item`): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:317](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L317)

Returns the id of an item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`string`

The item id.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`itemId`](ServiceLookupEditorBase.md#itemid)

***

### itemText()

> `protected` **itemText**(`item`): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:337](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L337)

Returns the display text of an item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

`string`

The item text.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`itemText`](ServiceLookupEditorBase.md#itemtext)

***

### keepsUnlistedValues()

> `protected` **keepsUnlistedValues**(): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:736](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L736)

Whether values that are not in the list are kept, see [ComboboxCommonOptions.keepUnlistedValues](../interfaces/ComboboxCommonOptions.md#keepunlistedvalues).

#### Returns

`boolean`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`keepsUnlistedValues`](ServiceLookupEditorBase.md#keepsunlistedvalues)

***

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:487](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L487)

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`legacyTemplateRender`](ServiceLookupEditorBase.md#legacytemplaterender)

***

### localizeItemText()

> `protected` **localizeItemText**(`text`, `source?`): `string`

Defined in: [src/ui/editors/comboboxeditor.tsx:789](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L789)

Returns the text of an item, localized when the editor says which field of it holds the local text key, see
[ComboboxCommonOptions.textKeyField](../interfaces/ComboboxCommonOptions.md#textkeyfield). An item may have no text of its own, only the key, in which case its
text is what the key gives, and the key itself when there is no text for it, as a key is readable enough. A null
or an empty text is no text, which the styles show as an empty cell, not as a missing one.

#### Parameters

##### text

`string`

##### source?

`any`

#### Returns

`string`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`localizeItemText`](ServiceLookupEditorBase.md#localizeitemtext)

***

### mapItem()

> `protected` **mapItem**(`item`): [`ComboboxItem`](../interfaces/ComboboxItem.md)

Defined in: [src/ui/editors/comboboxeditor.tsx:376](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L376)

Maps an item to a combobox item.

#### Parameters

##### item

`TItem`

The item.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)

The combobox item.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`mapItem`](ServiceLookupEditorBase.md#mapitem)

***

### mapItems()

> `protected` **mapItems**(`items`): [`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>[]

Defined in: [src/ui/editors/comboboxeditor.tsx:392](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L392)

Maps a list of items to combobox items.

#### Parameters

##### items

`TItem`[]

The items.

#### Returns

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>[]

The combobox items.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`mapItems`](ServiceLookupEditorBase.md#mapitems)

***

### openDropdown()

> **openDropdown**(): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1601](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1601)

Opens the combobox dropdown.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`openDropdown`](ServiceLookupEditorBase.md#opendropdown)

***

### refreshSelection()

> `protected` **refreshSelection**(): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:515](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L515)

Shows the selection again after the texts of the items are changed.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`refreshSelection`](ServiceLookupEditorBase.md#refreshselection)

***

### render()

> **render**(): `any`

Defined in: [src/ui/widgets/widget.ts:449](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L449)

Returns the main element for this widget or the document fragment.
As widgets may get their elements from props unlike regular JSX widgets, 
this method should not be overridden. Override renderContents() instead.

#### Returns

`any`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`render`](ServiceLookupEditorBase.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Defined in: [src/ui/widgets/widget.ts:477](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L477)

Renders the widget's contents. Override this to provide custom content.

#### Returns

`any`

The rendered contents.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`renderContents`](ServiceLookupEditorBase.md#rendercontents)

***

### renderSelectionSummary()

> `protected` **renderSelectionSummary**(`items`, `container`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:607](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L607)

Renders the selection of a checklist in one element, e.g. "A, B, C +2", with the full list in its tooltip, or
the placeholder of the editor, with [ComboboxCommonOptions.placeholderIcon](../interfaces/ComboboxCommonOptions.md#placeholdericon), when nothing is selected.

#### Parameters

##### items

[`ComboboxItem`](../interfaces/ComboboxItem.md)\<`any`\>[]

##### container

`HTMLElement`

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`renderSelectionSummary`](ServiceLookupEditorBase.md#renderselectionsummary)

***

### set\_cascadeField()

> `protected` **set\_cascadeField**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1251](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1251)

Sets the cascade field name.

#### Parameters

##### value

`string`

The cascade field.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`set_cascadeField`](ServiceLookupEditorBase.md#set_cascadefield)

***

### set\_cascadeFrom()

> `protected` **set\_cascadeFrom**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1218](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1218)

Sets the cascade-from parent id.

#### Parameters

##### value

`string`

The parent id.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`set_cascadeFrom`](ServiceLookupEditorBase.md#set_cascadefrom)

***

### set\_cascadeValue()

> `protected` **set\_cascadeValue**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1281](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1281)

Sets the cascade value and refreshes items.

#### Parameters

##### value

`any`

The cascade value.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`set_cascadeValue`](ServiceLookupEditorBase.md#set_cascadevalue)

***

### set\_filterField()

> `protected` **set\_filterField**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1328](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1328)

Sets the filter field name.

#### Parameters

##### value

`string`

The filter field.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`set_filterField`](ServiceLookupEditorBase.md#set_filterfield)

***

### set\_filterValue()

> `protected` **set\_filterValue**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1358](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1358)

Sets the filter value and refreshes items.

#### Parameters

##### value

`any`

The filter value.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`set_filterValue`](ServiceLookupEditorBase.md#set_filtervalue)

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1156](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1156)

Sets whether the editor is read-only.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`set_readOnly`](ServiceLookupEditorBase.md#set_readonly)

***

### set\_value()

> **set\_value**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1031](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1031)

Sets the current value.

#### Parameters

##### value

`string`

The value to set.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`set_value`](ServiceLookupEditorBase.md#set_value)

***

### set\_values()

> `protected` **set\_values**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1102](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1102)

Sets the current values.

#### Parameters

##### value

`string`[]

The values to set.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`set_values`](ServiceLookupEditorBase.md#set_values)

***

### setCascadeFrom()

> `protected` **setCascadeFrom**(`value`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1178](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1178)

Sets the cascade-from parent id.

#### Parameters

##### value

`string`

The parent id.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`setCascadeFrom`](ServiceLookupEditorBase.md#setcascadefrom)

***

### setEditDialogReadOnly()

> `protected` **setEditDialogReadOnly**(`dialog`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1489](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1489)

Sets the edit dialog to read-only.

#### Parameters

##### dialog

`any`

The dialog.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`setEditDialogReadOnly`](ServiceLookupEditorBase.md#seteditdialogreadonly)

***

### setEditValue()

> **setEditValue**(`source`, `property`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:934](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L934)

Sets the edit value from a source object.

#### Parameters

##### source

`any`

The source object.

##### property

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`setEditValue`](ServiceLookupEditorBase.md#seteditvalue)

***

### setTermOnNewEntity()

> `protected` **setTermOnNewEntity**(`entity`, `term`, `dialog`): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1510](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1510)

Sets the search term on a new entity.

#### Parameters

##### entity

`TItem`

The new entity.

##### term

`string`

The search term.

##### dialog

`any`

The edit dialog.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`setTermOnNewEntity`](ServiceLookupEditorBase.md#settermonnewentity)

***

### syncOrAsyncThen()

> `protected` **syncOrAsyncThen**\<`T`\>(`syncMethod`, `asyncMethod`, `then`): `void`

Defined in: [src/ui/widgets/widget.ts:514](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L514)

Runs a method synchronously or asynchronously depending on the widget's
`useAsync` flag, then invokes a continuation.

#### Type Parameters

##### T

`T`

#### Parameters

##### syncMethod

() => `T`

The synchronous method to run.

##### asyncMethod

() => `PromiseLike`\<`T`\>

The asynchronous method to run.

##### then

(`v`) => `void`

The continuation invoked with the result.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`syncOrAsyncThen`](ServiceLookupEditorBase.md#syncorasyncthen)

***

### updateItems()

> `protected` **updateItems**(): `void`

Defined in: [src/ui/editors/comboboxeditor.tsx:1423](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L1423)

Refreshes the items in the editor.

#### Returns

`void`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`updateItems`](ServiceLookupEditorBase.md#updateitems)

***

### useCheckList()

> `protected` **useCheckList**(): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:525](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L525)

Whether the editor shows a multiple selection as a checklist, see [ComboboxCommonOptions.checkList](../interfaces/ComboboxCommonOptions.md#checklist).

#### Returns

`boolean`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`useCheckList`](ServiceLookupEditorBase.md#usechecklist)

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Defined in: [src/ui/widgets/widget.ts:525](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L525)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`useIdPrefix`](ServiceLookupEditorBase.md#useidprefix)

***

### useInplaceAdd()

> `protected` **useInplaceAdd**(): `boolean`

Defined in: [src/ui/editors/comboboxeditor.tsx:861](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L861)

Whether in-place add is enabled.

#### Returns

`boolean`

True when enabled.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`useInplaceAdd`](ServiceLookupEditorBase.md#useinplaceadd)

***

### create()

> `static` **create**\<`TWidget`, `P`\>(`params`): `TWidget`

Defined in: [src/ui/widgets/widget.ts:333](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L333)

Creates a widget instance from the given params, appending its element to
the container and invoking the init/init callbacks.

#### Type Parameters

##### TWidget

`TWidget` *extends* [`Widget`](Widget.md)\<`P`\>

##### P

`P`

#### Parameters

##### params

[`CreateWidgetParams`](../interfaces/CreateWidgetParams.md)\<`TWidget`, `P`\>

The widget creation params.

#### Returns

`TWidget`

The created widget instance.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`create`](ServiceLookupEditorBase.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLInputElement`

Defined in: [src/ui/editors/comboboxeditor.tsx:166](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L166)

Creates the default hidden input element for the combobox.

#### Returns

`HTMLInputElement`

The hidden input element.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`createDefaultElement`](ServiceLookupEditorBase.md#createdefaultelement)

***

### filterByText()

> `static` **filterByText**\<`TItem`\>(`items`, `getText`, `term`): `TItem`[]

Defined in: [src/ui/editors/comboboxeditor.tsx:989](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/comboboxeditor.tsx#L989)

Filters items by text, matching the term against the item text.

#### Type Parameters

##### TItem

`TItem`

#### Parameters

##### items

`TItem`[]

The items to filter.

##### getText

(`item`) => `string`

Callback that returns the text of an item.

##### term

`string`

The search term.

#### Returns

`TItem`[]

The filtered items.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`filterByText`](ServiceLookupEditorBase.md#filterbytext)

***

### getWidgetName()

> `static` **getWidgetName**(`type`): `string`

Defined in: [src/ui/widgets/widget.ts:256](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L256)

Returns the widget name for a type, used for association and unique names.

#### Parameters

##### type

`Function`

The widget type.

#### Returns

`string`

The widget name.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`getWidgetName`](ServiceLookupEditorBase.md#getwidgetname)

***

### isDeferredInit()

> `static` **isDeferredInit**(`type`, `requested?`): `boolean`

Defined in: [src/ui/widgets/widget.ts:118](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L118)

Gets whether a widget of a type defers its initialization to [deferredInit](#deferredinit), which [init](#init) or
[initAsync](#initasync) runs once all the constructors are done, and which may wait. It is as the DeferInitAttribute
(see Attributes.deferInit) of the type or a base class says, `true` for a class that overrides
[deferredInit](#deferredinit), else as [defaultDeferInit](Widget.md#defaultdeferinit) says. It throws when the type and its base classes say
conflicting things, e.g. a class has `false` but overrides [deferredInit](#deferredinit).

#### Parameters

##### type

`Function`

The widget type.

##### requested?

`boolean`

Whether the creator of the widget asks for it, see WidgetProps.deferInit, which counts
only for a class whose own attribute says `"optional"`.

#### Returns

`boolean`

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`isDeferredInit`](ServiceLookupEditorBase.md#isdeferredinit)

***

### registerClass()

> `protected` `static` **registerClass**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>

Defined in: [src/ui/widgets/widget.ts:538](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L538)

Registers this type as a class with the given type name.

#### Type Parameters

##### TypeName

`TypeName`

#### Parameters

##### typeName

[`StringLiteral`](../type-aliases/StringLiteral.md)\<`TypeName`\>

The type name to register.

##### intfAndAttr?

([`InterfaceType`](../type-aliases/InterfaceType.md) \| [`AttributeSpecifier`](../type-aliases/AttributeSpecifier.md))[]

Optional interfaces and attributes.

#### Returns

[`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`TypeName`\>

The class type info.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`registerClass`](ServiceLookupEditorBase.md#registerclass)

***

### registerEditor()

> `protected` `static` **registerEditor**\<`TypeName`\>(`typeName`, `intfAndAttr?`): [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`TypeName`\>

Defined in: [src/ui/widgets/widget.ts:553](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L553)

Registers this type as an editor with the given type name.

#### Type Parameters

##### TypeName

`TypeName`

#### Parameters

##### typeName

[`StringLiteral`](../type-aliases/StringLiteral.md)\<`TypeName`\>

The type name to register.

##### intfAndAttr?

([`InterfaceType`](../type-aliases/InterfaceType.md) \| [`AttributeSpecifier`](../type-aliases/AttributeSpecifier.md))[]

Optional interfaces and attributes.

#### Returns

[`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`TypeName`\>

The editor type info.

#### Inherited from

[`ServiceLookupEditorBase`](ServiceLookupEditorBase.md).[`registerEditor`](ServiceLookupEditorBase.md#registereditor)
