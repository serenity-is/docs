[@serenity-is/corelib](../README.md) / FileUploadEditor

# Class: FileUploadEditor\<P\>

Defined in: [src/ui/editors/uploadeditors.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/uploadeditors.tsx)

An editor that uploads and displays a single file.

## Extends

- [`EditorWidget`](EditorWidget.md)\<`P`\>

## Extended by

- [`ImageUploadEditor`](ImageUploadEditor.md)

## Implements

- [`IReadOnly`](IReadOnly.md)
- [`IGetEditValue`](IGetEditValue.md)
- [`ISetEditValue`](ISetEditValue.md)
- [`IValidateRequired`](IValidateRequired.md)

## Type Parameters

### P

`P` *extends* [`FileUploadEditorOptions`](../interfaces/FileUploadEditorOptions.md) = [`FileUploadEditorOptions`](../interfaces/FileUploadEditorOptions.md)

Widget props type.

## Constructors

### Constructor

> **new FileUploadEditor**\<`P`\>(`props`): `FileUploadEditor`\<`P`\>

Creates a file upload editor.

#### Parameters

##### props

[`EditorProps`](../type-aliases/EditorProps.md)\<`P`\>

Widget props.

#### Returns

`FileUploadEditor`\<`P`\>

#### Overrides

[`EditorWidget`](EditorWidget.md).[`constructor`](EditorWidget.md#constructor)

## Properties

### compact

> `protected` **compact**: `boolean`

Whether the editor has no toolbar, but the drop box and the menu on the corner of the file.

***

### dropHint

> `protected` **dropHint**: `HTMLButtonElement`

***

### entity

> `protected` **entity**: [`UploadedFile`](../interfaces/UploadedFile.md)

***

### fileSymbols

> `protected` **fileSymbols**: `HTMLElement`

***

### hiddenInput

> `protected` **hiddenInput**: `HTMLInputElement`

***

### progress

> `protected` **progress**: `HTMLElement`

***

### toolbar

> `protected` **toolbar**: [`Toolbar`](Toolbar.md)

***

### uploadInput

> `protected` **uploadInput**: [`Fluent`](../interfaces/Fluent.md)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`EditorTypeInfo`](../type-aliases/EditorTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`[Symbol.typeInfo]`](IReadOnly.md#symboltypeinfo)

#### Overrides

[`EditorWidget`](EditorWidget.md).[`[Symbol.typeInfo]`](EditorWidget.md#symboltypeinfo)

***

### defaults

> `static` **defaults**: `Pick`\<[`FileUploadEditorOptions`](../interfaces/FileUploadEditorOptions.md), `"toolbar"`\> = `{}`

The defaults of the options of the single file and image upload editors, e.g. `toolbar`, which an option of an
editor overrides.

## Accessors

### value

#### Get Signature

> **get** **value**(): [`UploadedFile`](../interfaces/UploadedFile.md)

Returns the current uploaded file.

##### Returns

[`UploadedFile`](../interfaces/UploadedFile.md)

The uploaded file.

#### Set Signature

> **set** **value**(`v`): `void`

Sets the uploaded file.

##### Parameters

###### v

[`UploadedFile`](../interfaces/UploadedFile.md)

The uploaded file to set.

## Methods

### addFileButtonText()

> `protected` **addFileButtonText**(): `string`

Returns the text for the add-file button.

#### Returns

`string`

The button text.

***

### chooseFile()

> `protected` **chooseFile**(): `void`

Opens the file chooser, as the add file button does.

#### Returns

`void`

***

### dropHintDetail()

> `protected` **dropHintDetail**(): `string`

Returns the line under the text of the drop box, if any.

#### Returns

`string`

The detail of the drop hint, from the dropHintDetail option.

***

### dropHintText()

> `protected` **dropHintText**(): `string`

Returns the text that the editor shows while it has no file.

#### Returns

`string`

The text of the drop hint.

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Returns whether the editor is read-only.

#### Returns

`boolean`

True when read-only.

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`get_readOnly`](IReadOnly.md#get_readonly)

***

### get\_required()

> **get\_required**(): `boolean`

Returns whether the field is required.

#### Returns

`boolean`

True when required.

#### Implementation of

[`IValidateRequired`](IValidateRequired.md).[`get_required`](IValidateRequired.md#get_required)

***

### get\_value()

> **get\_value**(): [`UploadedFile`](../interfaces/UploadedFile.md)

Returns the current uploaded file.

#### Returns

[`UploadedFile`](../interfaces/UploadedFile.md)

The uploaded file, or null.

***

### getDefaultAllowNonImage()

> `protected` **getDefaultAllowNonImage**(): `boolean`

Returns whether non-image files are allowed by default.

#### Returns

`boolean`

True when non-image files are allowed.

***

### getEditValue()

> **getEditValue**(`property`, `target`): `void`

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

#### Implementation of

[`IGetEditValue`](IGetEditValue.md).[`getEditValue`](IGetEditValue.md#geteditvalue)

***

### getToolButtons()

> `protected` **getToolButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Returns the toolbar buttons for the editor.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

***

### getUploadInputOptions()

> `protected` **getUploadInputOptions**(): [`UploadInputOptions`](../interfaces/UploadInputOptions.md)

Returns the upload input options.

#### Returns

[`UploadInputOptions`](../interfaces/UploadInputOptions.md)

Upload input options.

***

### populate()

> `protected` **populate**(): `void`

Populates the file symbols from the current entity.

#### Returns

`void`

***

### removeFile()

> `protected` **removeFile**(): `void`

Removes the file, as the delete button and the remove button by the file do.

#### Returns

`void`

***

### renderFileMenu()

> `protected` **renderFileMenu**(): `HTMLElement`

Renders the menu on the corner of the file, when the editor has no toolbar, which replaces and removes it.

#### Returns

`HTMLElement`

The menu.

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Sets whether the editor is read-only.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`set_readOnly`](IReadOnly.md#set_readonly)

***

### set\_required()

> **set\_required**(`value`): `void`

Sets whether the field is required.

#### Parameters

##### value

`boolean`

True when required.

#### Returns

`void`

#### Implementation of

[`IValidateRequired`](IValidateRequired.md).[`set_required`](IValidateRequired.md#set_required)

***

### set\_value()

> **set\_value**(`value`): `void`

Sets the uploaded file.

#### Parameters

##### value

[`UploadedFile`](../interfaces/UploadedFile.md)

The uploaded file to set.

#### Returns

`void`

***

### setEditValue()

> **setEditValue**(`source`, `property`): `void`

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

#### Implementation of

[`ISetEditValue`](ISetEditValue.md).[`setEditValue`](ISetEditValue.md#seteditvalue)

***

### updateInterface()

> `protected` **updateInterface**(): `void`

Updates the interface to reflect the current state.

#### Returns

`void`

***

### useToolbar()

> `protected` **useToolbar**(`buttons`): `boolean`

Returns whether the editor shows its toolbar instead of the drop box and the buttons by the file, see
[FileUploadEditorOptions.toolbar](../interfaces/FileUploadEditorOptions.md#toolbar).

#### Parameters

##### buttons

[`ToolButton`](../interfaces/ToolButton.md)[]

The buttons of the toolbar, from getToolButtons.

#### Returns

`boolean`

True to show the toolbar.

## Inherited Members

From [`EditorWidget`](EditorWidget.md): [`readOnly`](EditorWidget.md#readonly)

From [`Widget`](Widget.md): [`addCssClass`](Widget.md#addcssclass), [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`deferredInit`](Widget.md#deferredinit), [`destroy`](Widget.md#destroy), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`createDefaultElement`](Widget.md#createdefaultelement), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
