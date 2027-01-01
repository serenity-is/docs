[@serenity-is/corelib](../README.md) / ColumnPickerDialog

# Class: ColumnPickerDialog\<P\>

Defined in: [src/ui/datagrid/columnpickerdialog.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/columnpickerdialog.tsx)

Dialog that lets users show/hide, reorder, and pin grid columns.

## Extends

- [`BaseDialog`](BaseDialog.md)\<`P`\>

## Type Parameters

### P

`P` *extends* [`ColumnPickerDialogOptions`](../interfaces/ColumnPickerDialogOptions.md) = [`ColumnPickerDialogOptions`](../interfaces/ColumnPickerDialogOptions.md)

Options type for the dialog.

## Constructors

### Constructor

> **new ColumnPickerDialog**\<`P`\>(`opt`): `ColumnPickerDialog`\<`P`\>

Creates a column picker dialog.

#### Parameters

##### opt

`P`

Options for the dialog.

#### Returns

`ColumnPickerDialog`\<`P`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`constructor`](BaseDialog.md#constructor)

## Properties

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`[Symbol.typeInfo]`](BaseDialog.md#symboltypeinfo)

## Methods

### canResetAllSettings()

> `protected` **canResetAllSettings**(): `boolean`

Whether the grid of the picker can reset all its settings, see DataGrid.resetSettings.

#### Returns

`boolean`

***

### createColumnItems()

> `protected` **createColumnItems**(): `void`

Creates the list items for all columns.

#### Returns

`void`

***

### createSearch()

> `protected` **createSearch**(`div`): `void`

Creates the quick search input in the dialog.

#### Parameters

##### div

`HTMLElement`

Container element for the search bar.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Cleans up handlers and delegates to the base destroy.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`destroy`](BaseDialog.md#destroy)

***

### getDialogButtons()

> `protected` **getDialogButtons**(): [`DialogButton`](../interfaces/DialogButton.md)[]

Returns no dialog buttons; the picker uses its own controls.

#### Returns

[`DialogButton`](../interfaces/DialogButton.md)[]

Null.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getDialogButtons`](BaseDialog.md#getdialogbuttons)

***

### getDialogOptions()

> `protected` **getDialogOptions**(): [`DialogOptions`](../interfaces/DialogOptions.md)

Returns the dialog options, sized for the column picker.

#### Returns

[`DialogOptions`](../interfaces/DialogOptions.md)

Dialog options.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getDialogOptions`](BaseDialog.md#getdialogoptions)

***

### handleResetAllSettings()

> `protected` **handleResetAllSettings**(`e`): `void`

Resets all the settings of the grid, not only its columns, after a confirmation, and closes the picker, see
DataGrid.resetSettings.

#### Parameters

##### e

`Event`

#### Returns

`void`

***

### handleRestoreDefaults()

> `protected` **handleRestoreDefaults**(): `void`

Restores the default column order and visibility.

#### Returns

`void`

***

### handleSearch()

> `protected` **handleSearch**(`args`): `void`

Filters the column list based on the search query.

#### Parameters

##### args

[`QuickSearchArgs`](../interfaces/QuickSearchArgs.md)

Quick search arguments.

#### Returns

`void`

***

### handleToggleAllClick()

> `protected` **handleToggleAllClick**(): `void`

Handles clicks on the toggle-all checkbox.

#### Returns

`void`

***

### handleToggleClick()

> `protected` **handleToggleClick**(`e`): `void`

Handles clicks on a column's visibility toggle.

#### Parameters

##### e

`MouseEvent`

Mouse event.

#### Returns

`void`

***

### onChange()

> `protected` **onChange**(`args`): `PromiseLike`\<`any`\>

Invokes the change callback with the given arguments.

#### Parameters

##### args

[`ColumnPickerChangeArgs`](../type-aliases/ColumnPickerChangeArgs.md)

Change arguments.

#### Returns

`PromiseLike`\<`any`\>

Result of the change callback.

***

### onDialogOpen()

> `protected` **onDialogOpen**(): `void`

Called when the dialog opens; builds the column list and focuses search.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`onDialogOpen`](BaseDialog.md#ondialogopen)

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the dialog contents.

#### Returns

`any`

The rendered dialog content.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### reorderColumns()

> `protected` **reorderColumns**(`columnIds`, `setVisible?`, `restoredDefaults?`): `void`

Reorders columns using the configured handler.

#### Parameters

##### columnIds

`string`[]

New column order.

##### setVisible?

`string`[]

Optional column ids to set visible.

##### restoredDefaults?

`boolean`

Whether this reorder restores defaults.

#### Returns

`void`

***

### toggleColumns()

> `protected` **toggleColumns**(`columnIds`, `show?`): `Column`[]

Toggles visibility of the specified columns.

#### Parameters

##### columnIds

`string`[]

Column ids to toggle.

##### show?

`boolean`

Whether to show (true) or hide (false) the columns; defaults to toggling.

#### Returns

`Column`[]

The columns whose visibility changed.

***

### updateToggleAllValue()

> `protected` **updateToggleAllValue**(): `boolean`

Updates the toggle-all checkbox to reflect the current visibility state.

#### Returns

`boolean`

The new checked state of the toggle-all checkbox.

***

### createToolButton()

> `static` **createToolButton**(`optOrDataGrid`): [`ToolButton`](../interfaces/ToolButton.md)

Creates a toolbar button that opens the column picker dialog.

#### Parameters

##### optOrDataGrid

[`IDataGrid`](../interfaces/IDataGrid.md) \| [`ColumnPickerDialogOptions`](../interfaces/ColumnPickerDialogOptions.md)

Options or a data grid to derive options from.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)

Tool button definition.

***

### openDialog()

> `static` **openDialog**(`opt`): `void`

Opens a column picker dialog with the given options.

#### Parameters

##### opt

[`ColumnPickerDialogOptions`](../interfaces/ColumnPickerDialogOptions.md)

Options for the dialog.

#### Returns

`void`

## Inherited Members

From [`BaseDialog`](BaseDialog.md): [`addCssClass`](BaseDialog.md#addcssclass), [`arrange`](BaseDialog.md#arrange), [`autoDisposeWindow`](BaseDialog.md#autodisposewindow), [`deferredInit`](BaseDialog.md#deferredinit), [`dialog`](BaseDialog.md#dialog), [`dialogClose`](BaseDialog.md#dialogclose), [`dialogOpen`](BaseDialog.md#dialogopen), [`dialogTitle`](BaseDialog.md#dialogtitle), [`footerTools`](BaseDialog.md#footertools), [`getInitialDialogTitle`](BaseDialog.md#getinitialdialogtitle), [`getPreferPanel`](BaseDialog.md#getpreferpanel), [`getSidePane`](BaseDialog.md#getsidepane), [`getToolbarButtons`](BaseDialog.md#gettoolbarbuttons), [`getValidatorOptions`](BaseDialog.md#getvalidatoroptions), [`handleResponsive`](BaseDialog.md#handleresponsive), [`initDialog`](BaseDialog.md#initdialog), [`initTabs`](BaseDialog.md#inittabs), [`initToolbar`](BaseDialog.md#inittoolbar), [`initUIDialog`](BaseDialog.md#inituidialog), [`initValidator`](BaseDialog.md#initvalidator), [`isStaticPanel`](BaseDialog.md#isstaticpanel), [`onAfterInit`](BaseDialog.md#onafterinit), [`onClose`](BaseDialog.md#onclose), [`onDialogClose`](BaseDialog.md#ondialogclose), [`onOpen`](BaseDialog.md#onopen), [`placeButtons`](BaseDialog.md#placebuttons), [`placeSidePane`](BaseDialog.md#placesidepane), [`raiseAfterInit`](BaseDialog.md#raiseafterinit), [`resetValidation`](BaseDialog.md#resetvalidation), [`setSubtitle`](BaseDialog.md#setsubtitle), [`sidePane`](BaseDialog.md#sidepane), [`tabs`](BaseDialog.md#tabs), [`toolbar`](BaseDialog.md#toolbar), [`useButtonPlacement`](BaseDialog.md#usebuttonplacement), [`validateForm`](BaseDialog.md#validateform), [`validator`](BaseDialog.md#validator), [`createDefaultElement`](BaseDialog.md#createdefaultelement), [`onAfterInit`](BaseDialog.md#onafterinit-1)

From [`Widget`](Widget.md): [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
