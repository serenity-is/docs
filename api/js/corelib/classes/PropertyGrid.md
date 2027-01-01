[@serenity-is/corelib](../README.md) / PropertyGrid

# Class: PropertyGrid\<P\>

Defined in: [src/ui/widgets/propertygrid.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx)

A widget that renders a set of [PropertyItem](../interfaces/PropertyItem.md)s as a form, organizing
them into categories and/or tabs, and manages loading/saving values to and
from the underlying editors.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`PropertyGridOptions`](../interfaces/PropertyGridOptions.md) = [`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Widget props type, constrained to [PropertyGridOptions](../interfaces/PropertyGridOptions.md).

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

***

### defaultOptions

> `readonly` `static` **defaultOptions**: `object`

The defaults of the options of the property grids of an application, which a script that runs before they are
created may change, e.g. `PropertyGrid.defaultOptions.labelPlacement = "top";`

#### Type Declaration

##### labelPlacement

`"side"` \| `"top"`

Where the labels of the fields are when a property grid does not say: beside the editors unless set to "top".

## Accessors

### value

#### Get Signature

> **get** **value**(): `any`

Gets the current values of all editors as an object.

##### Returns

`any`

#### Set Signature

> **set** **value**(`val`): `void`

Loads values from an object into all editors.

##### Parameters

###### val

`any`

The object containing values to load.

## Methods

### attachValidationRules()

> `protected` **attachValidationRules**(`fieldElement`): `void`

Adds the validation rules of a field, see [PropertyItem.validationRules](../interfaces/PropertyItem.md#validationrules), to the element of its editor as a
custom rule of the validator, once its editor is loaded. The editor has to be one the validator validates, i.e. an
input, a select or a text area, like for the required fields.

#### Parameters

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field.

#### Returns

`void`

***

### canModifyItem()

> `protected` **canModifyItem**(`item`): `boolean`

Determines whether a property item may be modified in the current mode.

#### Parameters

##### item

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item to check.

#### Returns

`boolean`

True if the item can be modified.

***

### checkValidationRules()

> `protected` **checkValidationRules**(`fieldElement`): `string` \| `null`

Checks the value of a field by its validation rules, unless it is read only, as its value can't be changed then.
Hidden fields are not validated by the validator.

#### Parameters

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field.

#### Returns

`string` \| `null`

The message of the first rule its value is not valid by, or null.

***

### commitEdits()

> **commitEdits**(): `Promise`\<`boolean`\>

Commits pending edits on all editors that support it.

#### Returns

`Promise`\<`boolean`\>

True if all commits succeeded, false if any editor rejected.

***

### destroy()

> **destroy**(): `void`

Destroys all field editors and clears the grid contents.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

***

### enumerateItems()

> **enumerateItems**(`callback`): `void`

Invokes a callback for each rendered field with its property item and
editor widget.

#### Parameters

##### callback

(`p1`, `p2`) => `void`

Callback receiving the property item and editor widget.

#### Returns

`void`

***

### get\_editors()

> **get\_editors**(): [`Widget`](Widget.md)\<`any`\>[]

Returns the editor widgets for all rendered fields.

#### Returns

[`Widget`](Widget.md)\<`any`\>[]

Array of editor widgets.

***

### get\_idPrefix()

> **get\_idPrefix**(): `string`

Returns the id prefix used by this grid.

#### Returns

`string`

The id prefix.

***

### get\_items()

> **get\_items**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Returns the property items for all rendered fields.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

Array of property items.

***

### get\_mode()

> **get\_mode**(): [`PropertyGridMode`](../enumerations/PropertyGridMode.md)

Returns the current grid mode (insert or update).

#### Returns

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The current [PropertyGridMode](../enumerations/PropertyGridMode.md).

***

### getConditionStates()

> `protected` **getConditionStates**(): `Map`\<[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md), [`PropertyFieldConditionState`](../interfaces/PropertyFieldConditionState.md)\>

Gets what the conditions make of the fields that have some, for the current values of the fields. A field hidden by
its own condition also hides the fields whose visibility conditions are on it, as they depend on a field that can't
be seen.

#### Returns

`Map`\<[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md), [`PropertyFieldConditionState`](../interfaces/PropertyFieldConditionState.md)\>

The states by the field elements.

***

### getConditionValue()

> `protected` **getConditionValue**(`name`): `any`

Gets the current value of a field, for the conditions of the others, which is undefined when there is no such
field, or its editor is not loaded yet.

#### Parameters

##### name

`string`

The name of the field.

#### Returns

`any`

***

### getEditorsLoading()

> **getEditorsLoading**(): `Promise`\<`void`\> \| `null`

Gets a promise for the editors that are still loading, as their types are loaded on demand, e.g. a lazily loaded
editor, or as they defer their initialization, e.g. loading their lookups, see [PropertyGridOptions.deferInit](../interfaces/PropertyGridOptions.md#deferinit). The
values can't be saved, see [save](#save), until they are loaded.

#### Returns

`Promise`\<`void`\> \| `null`

The promise, or null when all the editors are loaded.

***

### hasConditions()

> `protected` **hasConditions**(): `boolean`

Gets whether any field has conditions on the values of the others.

#### Returns

`boolean`

***

### hasPendingEdits()

> **hasPendingEdits**(): `boolean`

Whether an editor has edits that would be lost when the form is left, as the value of the form does not have them
yet, e.g. a grid with a cell that is still edited. It asks the editors that have a `hasPendingEdits` method, which is
for the ones that also have `commitEdits`.

#### Returns

`boolean`

***

### load()

> **load**(`source`): `void`

Loads values from a source object into all field editors.

#### Parameters

##### source

`any`

The source object to read values from.

#### Returns

`void`

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the property grid contents, building categories/tabs and loading
the initial value.

#### Returns

`any`

The rendered contents.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### save()

> **save**(`target?`): `any`

Saves all field editor values into a target object.

#### Parameters

##### target?

`any`

Optional target object; a new object is created if omitted.

#### Returns

`any`

The object containing the saved values.

***

### set\_mode()

> **set\_mode**(`value`): `void`

Sets the grid mode and refreshes the interface.

#### Parameters

##### value

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The new [PropertyGridMode](../enumerations/PropertyGridMode.md).

#### Returns

`void`

***

### updateConditionContainers()

> `protected` **updateConditionContainers**(): `void`

Hides the categories and the tabs whose fields are all hidden, when they have a field with a visibility condition,
so the others are left as they were.

#### Returns

`void`

***

### updateConditions()

> **updateConditions**(): `void`

Updates the fields whose conditions changed by the current values of the fields, and the categories and tabs
they are in. A field whose conditions didn't change is left as it is, e.g. one a dialog made read only itself.
It is called as the values change, and can be called after setting the value of an editor in code, which
doesn't tell it.

#### Returns

`void`

***

### updateFieldElement()

> `protected` **updateFieldElement**(`fieldElement`): `void`

Updates a single field element in the current mode.

#### Parameters

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field element to update.

#### Returns

`void`

***

### updateInterface()

> **updateInterface**(): `void`

Refreshes the read-only/required state and visibility of all fields, including what their conditions make of them.

#### Returns

`void`

***

### canModifyItem()

> `static` **canModifyItem**(`item`, `mode?`): `boolean`

Determines whether a property item may be modified in the given mode,
taking insert/update permissions into account.

#### Parameters

##### item

[`PropertyItem`](../interfaces/PropertyItem.md)

The property item to check.

##### mode?

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The grid mode; defaults to update semantics when omitted.

#### Returns

`boolean`

True if the item can be modified.

***

### loadFieldValue()

> `static` **loadFieldValue**(`source`, `fieldElement`, `mode?`): `void`

Loads a field's value from a source object into its editor, applying
defaults in insert mode.

#### Parameters

##### source

`any`

The source object to read values from.

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field element whose editor receives the value.

##### mode?

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The grid mode, used to apply insert defaults.

#### Returns

`void`

***

### saveFieldValue()

> `static` **saveFieldValue**(`target`, `fieldElement`, `canModify?`): `void`

Saves a field's editor value into a target object when the item is
modifiable.

#### Parameters

##### target

`any`

The target object to write values into.

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field element whose editor value is saved.

##### canModify?

`boolean`

Whether the item may be modified; defaults to the
  result of [PropertyGrid.canModifyItem](#canmodifyitem).

#### Returns

`void`

***

### updateFieldElement()

> `static` **updateFieldElement**(`fieldElement`, `mode?`, `canModify?`, `conditions?`): `void`

Updates a field element's editor read-only/required state and visibility
based on the item and mode.

#### Parameters

##### fieldElement

[`PropertyFieldElement`](../type-aliases/PropertyFieldElement.md)

The field element to update.

##### mode?

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The grid mode.

##### canModify?

`boolean`

Whether the item may be modified.

##### conditions?

[`PropertyFieldConditionState`](../interfaces/PropertyFieldConditionState.md)

What the conditions of the field make of it, which only add to the rest, e.g. a field hidden
  by a permission stays hidden.

#### Returns

`void`

## Inherited Members

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`constructor`](Widget.md#constructor), [`deferredInit`](Widget.md#deferredinit), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
