[@serenity-is/corelib](../README.md) / EntityDialog

# Class: EntityDialog\<TItem, P\>

Defined in: [src/ui/dialogs/entitydialog.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx)

Base dialog for editing entities, integrating property grids, save/delete
operations, localization, and toolbar buttons.

## Extends

- [`BaseDialog`](BaseDialog.md)\<`P`\>

## Implements

- [`IEditDialog`](IEditDialog.md)
- [`IReadOnly`](IReadOnly.md)

## Type Parameters

### TItem

`TItem`

Entity row type.

### P

`P` = \{ \}

Widget props type.

## Constructors

### Constructor

> **new EntityDialog**\<`TItem`, `P`\>(`props?`): `EntityDialog`\<`TItem`, `P`\>

Creates an entity dialog and loads property items.

#### Parameters

##### props?

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to the base dialog.

#### Returns

`EntityDialog`\<`TItem`, `P`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`constructor`](BaseDialog.md#constructor)

## Properties

### applyChangesButton

> `protected` **applyChangesButton**: [`Fluent`](../interfaces/Fluent.md)

***

### cloneButton

> `protected` **cloneButton**: [`Fluent`](../interfaces/Fluent.md)

***

### deleteButton

> `protected` **deleteButton**: [`Fluent`](../interfaces/Fluent.md)

***

### editButton

> `protected` **editButton**: [`Fluent`](../interfaces/Fluent.md)

***

### editClicked

> `protected` **editClicked**: `boolean`

***

### localizer

> `protected` **localizer**: [`EntityLocalizer`](EntityLocalizer.md)

***

### localizerButton

> `protected` **localizerButton**: [`Fluent`](../interfaces/Fluent.md)

***

### onAfterLoadEntity

> `readonly` **onAfterLoadEntity**: [`PubSub`](PubSub.md)\<[`EntityDialogEvent`](../interfaces/EntityDialogEvent.md)\>

Raised after this dialog loads an entity.

***

### propertyGrid

> `protected` **propertyGrid**: [`PropertyGrid`](PropertyGrid.md)

***

### propertyItemsData

> `protected` **propertyItemsData**: [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

***

### saveAndCloseButton

> `protected` **saveAndCloseButton**: [`Fluent`](../interfaces/Fluent.md)

***

### saveAndNewButton

> `protected` **saveAndNewButton**: [`Fluent`](../interfaces/Fluent.md)

***

### saveAndNextButton

> `protected` **saveAndNextButton**: [`Fluent`](../interfaces/Fluent.md)

***

### undeleteButton

> `protected` **undeleteButton**: [`Fluent`](../interfaces/Fluent.md)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Implementation of

[`IEditDialog`](IEditDialog.md).[`[Symbol.typeInfo]`](IEditDialog.md#symboltypeinfo)

#### Overrides

[`BaseDialog`](BaseDialog.md).[`[Symbol.typeInfo]`](BaseDialog.md#symboltypeinfo)

***

### defaultOptions

> `readonly` `static` **defaultOptions**: `object`

Settings for all entity dialogs, which an application sets in its script initialization. They are not merged
into the options of a dialog: each dialog reads them when it needs them. A dialog changes one for itself by
overriding the method that the setting names, e.g. `useSaveSplitButton` for `saveSplitButton`.

#### Type Declaration

##### applyChangesPlacement

`"hint"` \| `"toolbar"`

Where the dialogs with `buttonPlacement` have their apply changes button, which does not close the dialog like the
ones in the footer: `hint` has it as a small button in the hint of its hotkey at the start of the footer, e.g.
"Ctrl S to save & keep open", and as a button of the footer where the hint is not shown, e.g. on a phone. `toolbar`
has it as the first button of the toolbar, as an icon with a tooltip.
A dialog can tell it for itself by overriding `getApplyChangesPlacement`. Default is null, which is `hint`.

##### buttonPlacement

`boolean`

Whether the dialogs place their buttons like a modal with a header and a footer, also as a panel: the save
button, as a primary button, and a cancel button in the footer, the toolbar with the other buttons in the
title bar, next to the title, and the duplicate and delete buttons in the actions menu of the toolbar. See
also `applyChangesPlacement`. A
dialog can tell it for itself by overriding `useButtonPlacement`. Default is null, which is false.

##### entityToolbarButtons()

(`buttons`, `dialog`) => [`ToolButton`](../interfaces/ToolButton.md)[] \| `void`

Called with the standard toolbar buttons of each dialog, e.g. to give the apply changes button a title, a
button a hint or another icon, or to add or remove a button. It can change the buttons in place or return
other ones. It runs before the save button becomes a split button and before the buttons are placed in the
footer, title bar and actions menu, so a title given to the apply changes button is also its title as an item
of the split button, while `saveSplitButton` and `buttonPlacement` still decide where they are. The dialog is
the second argument; it is an `EntityGridDialog` for one, which shares these buttons. A dialog can still
override `getToolbarButtons` for itself. Default is null.

###### Parameters

###### buttons

[`ToolButton`](../interfaces/ToolButton.md)[]

###### dialog

`EntityDialog`\<`any`, `any`\>

###### Returns

[`ToolButton`](../interfaces/ToolButton.md)[] \| `void`

##### recordNavigation

`boolean`

Whether the dialogs that have a `navigationSource`, e.g. the grid they were opened from, have previous and
next record buttons that load the record before or after theirs in it. A dialog can tell it for itself by
overriding `useRecordNavigation`. Default is null, which is true.

##### saveSplitButton

`boolean`

Whether the save and apply changes buttons of the dialogs are one split button: its main part saves and
closes, and its arrow opens "Save & Keep Open", which is the apply changes button, "Save & New" and
"Save & Next". With `buttonPlacement`, "Save & Keep Open" is where `applyChangesPlacement` tells instead. A
dialog can tell it for itself by overriding `useSaveSplitButton`. Default is null, which is false.

##### smallFormFields

`number`

The most visible fields of a form that opens as a modal dialog, though the entity dialogs open as panels: a
dialog with no tabs and at most this many fields in its form, unless its class asks for a panel itself, i.e.
has a panel attribute of its own and not only the one of `EntityDialog`. Opening it with `dialogOpen(true)`,
or `openDialogAsPanel` of an inplace add, still makes it a panel. A dialog can tell it for itself by
overriding `getPreferPanel`. Default is null, which is 6; 0 turns it off.

##### unsavedChangesGuard

`boolean`

Whether the dialogs keep a record with unsaved changes from being left by mistake: closing such a dialog
shows "Keep editing" and "Discard changes" in place of its cancel button, with a message, and every
further try shakes "Discard changes"; a dialog with no cancel button in its footer asks to discard in a
confirmation. Leaving the page asks too. A dialog can tell it for itself by overriding
`useUnsavedChangesGuard`. Default is null, which is false. `EntityDialog.enableUnsavedChangesGuard` turns
it on with a handler that can leave some dialogs out.

***

### onAfterLoadEntity

> `readonly` `static` **onAfterLoadEntity**: [`PubSub`](PubSub.md)\<[`EntityDialogEvent`](../interfaces/EntityDialogEvent.md)\>

Static event raised after any entity dialog loads an entity, a new one or one by its id, once the dialog has
updated its interface for it.

## Accessors

### entity

#### Get Signature

> **get** **entity**(): `TItem`

Returns the current entity.

##### Returns

`TItem`

The entity.

#### Set Signature

> **set** `protected` **entity**(`value`): `void`

Sets the current entity.

##### Parameters

###### value

`TItem`

***

### entityId

#### Get Signature

> **get** **entityId**(): `any`

Returns the current entity id.

##### Returns

`any`

The entity id.

#### Set Signature

> **set** `protected` **entityId**(`value`): `void`

Sets the current entity id.

##### Parameters

###### value

`any`

***

### entityType

#### Get Signature

> **get** **entityType**(): `string`

The entity type of the dialog, e.g. "Northwind.Order", which is the class name of the dialog without its root
namespace and "Dialog" suffix, unless the dialog gives another one.

##### Returns

`string`

***

### navigationSource

#### Get Signature

> **get** **navigationSource**(): [`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

The list of records the dialog steps through with its previous and next record buttons, e.g. the grid or the
view it was opened from. An entity grid sets itself for the dialogs it opens, unless one is set already; null
for a dialog without these buttons. See also `useRecordNavigation`.

##### Returns

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

#### Set Signature

> **set** **navigationSource**(`value`): `void`

##### Parameters

###### value

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

***

### readOnly

#### Get Signature

> **get** **readOnly**(): `boolean`

Whether the dialog is in read-only mode.

##### Returns

`boolean`

#### Set Signature

> **set** **readOnly**(`value`): `void`

Sets whether the dialog is in read-only mode.

##### Parameters

###### value

`boolean`

***

### defaultLanguageList

#### Get Signature

> **get** `static` **defaultLanguageList**(): `string`[][]

Returns the default language list for localization.

##### Returns

`string`[][]

The default language list.

#### Set Signature

> **set** `static` **defaultLanguageList**(`value`): `void`

Sets the default language list for localization.

##### Parameters

###### value

`string`[][]

## Methods

### addUnsavedChangesCheck()

> **addUnsavedChangesCheck**(`check`): `void`

Adds a check of something that is edited in the dialog outside its form and saved on its own, e.g. a note that
is being written in a tab: while it returns true, the dialog has unsaved changes, see `hasUnsavedChanges`, also
right after its record is saved, and in view mode. It is only asked in a dialog that uses the guard, see
`useUnsavedChangesGuard`.

#### Parameters

##### check

() => `boolean`

Returns whether there is something that would be lost.

#### Returns

`void`

***

### afterInit()

> `protected` **afterInit**(): `void` \| `PromiseLike`\<`void`\>

Hook invoked after the dialog is initialized, which may be async in a dialog that defers its initialization, see
[Widget.isDeferredInit](Widget.md#isdeferredinit).

#### Returns

`void` \| `PromiseLike`\<`void`\>

***

### afterLoadEntity()

> `protected` **afterLoadEntity**(): `void`

Hook invoked after loading an entity; updates the interface and title.

#### Returns

`void`

***

### beforeLoadEntity()

> `protected` **beforeLoadEntity**(`entity`): `void`

Hook invoked before loading an entity; clears localization state.

#### Parameters

##### entity

`TItem`

The entity being loaded.

#### Returns

`void`

***

### canSaveAndNew()

> `protected` **canSaveAndNew**(): `boolean`

Whether the dialog offers "Save & New" for a new record, in the split save button. Override to return false
for a dialog whose new records can't be started by the dialog alone, e.g. one that is opened with values
that change from one record to the next.

#### Returns

`boolean`

***

### canSaveAndNext()

> `protected` **canSaveAndNext**(): `boolean`

Whether the dialog offers "Save & Next" in the split save button, which saves its record and loads the next
one of its `navigationSource`: while it edits a record that has one after it there. Override to return false
for a dialog that should not have it.

#### Returns

`boolean`

***

### commitEdits()

> `protected` **commitEdits**(): `Promise`\<`boolean`\>

Commits pending edits in the property grid.

#### Returns

`Promise`\<`boolean`\>

True when the commit succeeds.

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes a dialog that defers its initialization (see [Widget.isDeferredInit](Widget.md#isdeferredinit)): its form and localizer, with the
property items it loads asynchronously, and then [afterInit](#afterinit), either of which may be async.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`deferredInit`](BaseDialog.md#deferredinit)

***

### deleteHandler()

> `protected` **deleteHandler**(`options`, `callback`): `PromiseLike`\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

Executes the delete service call.

#### Parameters

##### options

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

Service options.

##### callback

(`response`) => `void`

Callback invoked on success.

#### Returns

`PromiseLike`\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

A promise resolving to the delete response.

***

### destroy()

> **destroy**(): `void`

Cleans up the property grid, localizer, and toolbar buttons.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`destroy`](BaseDialog.md#destroy)

***

### dialogClose()

> **dialogClose**(`result?`): `void`

Closes the dialog with the given result.

#### Parameters

##### result?

`string`

The close result.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`dialogClose`](BaseDialog.md#dialogclose)

***

### doDelete()

> `protected` **doDelete**(`callback`): `PromiseLike`\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

Deletes the current entity.

#### Parameters

##### callback

(`response`) => `void`

Callback invoked on success.

#### Returns

`PromiseLike`\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

A promise resolving to the delete response.

***

### ~~get\_entityId()~~

> `protected` **get\_entityId**(): `any`

#### Returns

`any`

#### Deprecated

use entityId

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Returns whether the dialog is in read-only mode.

#### Returns

`boolean`

True when read-only.

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`get_readOnly`](IReadOnly.md#get_readonly)

***

### getApplyChangesPlacement()

> `protected` **getApplyChangesPlacement**(): `"hint"` \| `"toolbar"`

Where the dialog has its apply changes button when it places its buttons in its footer and title bar, see
`EntityDialog.defaultOptions.applyChangesPlacement`, which a dialog can override for itself.

#### Returns

`"hint"` \| `"toolbar"`

***

### getCloningEntity()

> `protected` **getCloningEntity**(): `TItem`

Returns a clone of the current entity with identity and state fields removed. The fields of the upload editors
are left out, too, as their files belong to the current entity, and only new uploads are accepted for another one.

#### Returns

`TItem`

The cloning entity.

***

### getConcurrencyVersionProperty()

> `protected` **getConcurrencyVersionProperty**(): `string`

Returns the concurrency version property for the entity, if any.

#### Returns

`string`

The concurrency version property name.

***

### getCreateServiceMethod()

> `protected` **getCreateServiceMethod**(): `string`

Returns the create service method name.

#### Returns

`string`

The service method.

***

### getDeleteOptions()

> `protected` **getDeleteOptions**(`callback`): [`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

Returns the options for the delete service call.

#### Parameters

##### callback

(`response`) => `void`

Callback invoked on success.

#### Returns

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

Service options.

***

### getDeletePermission()

> `protected` **getDeletePermission**(): `string`

Returns the delete permission for the entity.

#### Returns

`string`

The delete permission, or undefined.

***

### getDeleteRequest()

> `protected` **getDeleteRequest**(): [`DeleteRequest`](../interfaces/DeleteRequest.md)

Returns the delete request for the current entity.

#### Returns

[`DeleteRequest`](../interfaces/DeleteRequest.md)

The delete request.

***

### getDeleteServiceMethod()

> `protected` **getDeleteServiceMethod**(): `string`

Returns the delete service method name.

#### Returns

`string`

The service method.

***

### getEntityNameFieldValue()

> `protected` **getEntityNameFieldValue**(): `any`

Returns the value of the entity name field.

#### Returns

`any`

The name field value.

***

### getEntitySingular()

> `protected` **getEntitySingular**(): `string`

Returns the localized singular name for the entity.

#### Returns

`string`

The entity singular name.

***

### getEntitySubtitle()

> `protected` **getEntitySubtitle**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Returns the subtitle shown under the title of the dialog, e.g. whose record it is. None by default.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

The subtitle, or null for none.

***

### getEntityTitle()

> `protected` **getEntityTitle**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Returns the title for the dialog based on the current mode.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

The dialog title.

***

### getEntityType()

> `protected` **getEntityType**(): `string`

Returns the entity type name derived from the dialog class name.

#### Returns

`string`

The entity type.

***

### getFormKey()

> `protected` **getFormKey**(): `string`

Returns the form key used to load property items.

#### Returns

`string`

The form key.

***

### getIdProperty()

> `protected` **getIdProperty**(): `string`

Returns the id property for the entity.

#### Returns

`string`

The id property name.

***

### getInsertPermission()

> `protected` **getInsertPermission**(): `string`

Returns the insert permission for the entity.

#### Returns

`string`

The insert permission, or undefined.

***

### getIsActiveProperty()

> `protected` **getIsActiveProperty**(): `string`

Returns the is-active property for the entity.

#### Returns

`string`

The is-active property name.

***

### getIsDeletedProperty()

> `protected` **getIsDeletedProperty**(): `string`

#### Returns

`string`

***

### getLanguages()

> `protected` **getLanguages**(): [`LanguageList`](../type-aliases/LanguageList.md)

Returns the list of languages for localization.

#### Returns

[`LanguageList`](../type-aliases/LanguageList.md)

The language list.

***

### getLoadByIdOptions()

> `protected` **getLoadByIdOptions**(`id`, `callback`): [`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Returns the options for the retrieve service call.

#### Parameters

##### id

`any`

The entity id to load.

##### callback

(`response`) => `void`

Callback invoked on success.

#### Returns

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Service options.

***

### getLoadByIdRequest()

> `protected` **getLoadByIdRequest**(`id`): [`RetrieveRequest`](../interfaces/RetrieveRequest.md)

Returns the retrieve request for an entity id.

#### Parameters

##### id

`any`

The entity id.

#### Returns

[`RetrieveRequest`](../interfaces/RetrieveRequest.md)

The retrieve request.

***

### getLocalizerOptions()

> `protected` **getLocalizerOptions**(): [`EntityLocalizerOptions`](../interfaces/EntityLocalizerOptions.md)

Returns the options for the entity localizer.

#### Returns

[`EntityLocalizerOptions`](../interfaces/EntityLocalizerOptions.md)

Localizer options.

***

### getLocalTextDbPrefix()

> `protected` **getLocalTextDbPrefix**(): `string`

Returns the local text database prefix for this dialog.

#### Returns

`string`

The local text db prefix.

***

### getLocalTextPrefix()

> `protected` **getLocalTextPrefix**(): `string`

Returns the local text prefix for this dialog.

#### Returns

`string`

The local text prefix.

***

### getNameProperty()

> `protected` **getNameProperty**(): `string`

Returns the name property for the entity.

#### Returns

`string`

The name property name.

***

### getPreferPanel()

> `protected` **getPreferPanel**(): `boolean` \| `undefined`

Whether the dialog opens as a panel when the one that opens it doesn't tell. A small form opens as a modal dialog,
unless the class asks for a panel itself, see `EntityDialog.defaultOptions.smallFormFields`.

#### Returns

`boolean` \| `undefined`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getPreferPanel`](BaseDialog.md#getpreferpanel)

***

### getPropertyGridOptions()

> `protected` **getPropertyGridOptions**(): [`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Returns the options for the property grid.

#### Returns

[`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Property grid options.

***

### getPropertyItems()

> `protected` **getPropertyItems**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Returns the property items for this dialog.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

The property items.

***

### getPropertyItemsData()

> `protected` **getPropertyItemsData**(): [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Loads the property items data, either from script data or local items.

#### Returns

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

The property items data.

***

### getPropertyItemsDataAsync()

> `protected` **getPropertyItemsDataAsync**(): `Promise`\<[`PropertyItemsData`](../interfaces/PropertyItemsData.md)\>

Asynchronously loads the property items data, which a dialog that defers its initialization uses. A subclass that
gives its items by overriding only the sync [getPropertyItemsData](#getpropertyitemsdata), or [getPropertyItems](#getpropertyitems) without a
script to load, gets them here too, as the sync loader would.

#### Returns

`Promise`\<[`PropertyItemsData`](../interfaces/PropertyItemsData.md)\>

A promise resolving to the property items data.

***

### getRecordNavigationButton()

> `protected` **getRecordNavigationButton**(): [`ToolButton`](../interfaces/ToolButton.md) \| `null`

Returns the button with the previous and next record buttons of the dialog, a `stepper` with where its record
is in its `navigationSource` between them, e.g. "3 of 120". It is shown while the record is in a list of more
than one. Like the other buttons of a dialog with its toolbar in its title bar, it is in the actions menu in a
narrow one; a dialog can return it with `inActionsMenu: false` to keep it there, or return null to have none.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md) \| `null`

***

### getRecordPosition()

> `protected` **getRecordPosition**(): [`RecordPosition`](../interfaces/RecordPosition.md) \| `null`

Returns where the record of the dialog is in its `navigationSource`; null when it has none, does not use it,
or has no record that is in it, e.g. a new one. A record that was in it and is not any more, e.g. as it does not
match the filters of the grid after a save, has an index of -1, and can still be stepped from.

#### Returns

[`RecordPosition`](../interfaces/RecordPosition.md) \| `null`

***

### getRetrieveServiceMethod()

> `protected` **getRetrieveServiceMethod**(): `string`

Returns the retrieve service method name.

#### Returns

`string`

The service method.

***

### getRowDefinition()

> `protected` **getRowDefinition**(): [`IRowDefinition`](../interfaces/IRowDefinition.md)

Returns the row definition for this dialog.

#### Returns

[`IRowDefinition`](../interfaces/IRowDefinition.md)

The row definition, or null.

***

### getSaveAndNewEntity()

> `protected` **getSaveAndNewEntity**(): `TItem`

Returns the entity "Save & New" loads after saving: a copy of what the dialog was opened with for its new
record, e.g. the ID of its master record, so the next one starts the same way.

#### Returns

`TItem`

***

### getSaveEntity()

> `protected` **getSaveEntity**(): `TItem`

Returns the entity populated from the property grid.

#### Returns

`TItem`

The saved entity.

***

### getSaveHotkeyHint()

> `protected` **getSaveHotkeyHint**(`hotkey`, `keepsOpen?`): [`RenderableContent`](../type-aliases/RenderableContent.md)

Returns the hint that tells the hotkey that saves beside the buttons in the footer, e.g. "Ctrl S
to save", for a dialog that has its save button there, see `useButtonPlacement`. It is asked when the
interface of the dialog is first updated, and when `keepsOpen` changes, and is hidden while the record can't be saved. The part of its text in
square brackets, e.g. "{0} to [save]", is a button that does what the hotkey does, when
`applyChangesPlacement` is `hint`. Override to return
null for a dialog without the hint, or something else to tell.

#### Parameters

##### hotkey

`string`

"mod+s" when the save button has it, else the first hotkey of the button, and null when it has none.

##### keepsOpen?

`boolean`

Whether the hotkey keeps the dialog open now, which it does not when only the save button is shown.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

***

### getSaveOptions()

> `protected` **getSaveOptions**(`callback`, `initiator?`): [`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

Returns the options for the save service call.

#### Parameters

##### callback

(`response`) => `void`

Callback invoked on success.

##### initiator?

[`SaveInitiator`](../type-aliases/SaveInitiator.md)

How the save was initiated.

#### Returns

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

Service options.

***

### getSaveRequest()

> `protected` **getSaveRequest**(): [`SaveRequest`](../interfaces/SaveRequest.md)\<`TItem`\>

Returns the save request for the current entity.

#### Returns

[`SaveRequest`](../interfaces/SaveRequest.md)\<`TItem`\>

The save request.

***

### getService()

> `protected` **getService**(): `string`

#### Returns

`string`

***

### getToolbarButtons()

> `protected` **getToolbarButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Returns the toolbar buttons for the entity dialog.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getToolbarButtons`](BaseDialog.md#gettoolbarbuttons)

***

### getUndeleteOptions()

> `protected` **getUndeleteOptions**(`callback?`): [`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

Returns the options for the undelete service call.

#### Parameters

##### callback?

(`response`) => `void`

Optional callback invoked on success.

#### Returns

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

Service options.

***

### getUndeletePermission()

> `protected` **getUndeletePermission**(): `string`

Returns the permission key required to undelete a row.

#### Returns

`string`

Undelete permission or undefined.

***

### getUndeleteRequest()

> `protected` **getUndeleteRequest**(): [`UndeleteRequest`](../interfaces/UndeleteRequest.md)

Returns the undelete request for the current entity.

#### Returns

[`UndeleteRequest`](../interfaces/UndeleteRequest.md)

The undelete request.

***

### getUndeleteServiceMethod()

> `protected` **getUndeleteServiceMethod**(): `string`

Returns the undelete service method name.

#### Returns

`string`

The service method.

***

### getUnsavedChangesState()

> `protected` **getUnsavedChangesState**(): `string`

Returns what tells the unsaved changes of the dialog: what it would save, as a string, which is compared with
the one taken when the record was loaded. Override to add what is edited outside the form.

#### Returns

`string`

***

### getUpdatePermission()

> `protected` **getUpdatePermission**(): `string`

Returns the update permission for the entity.

#### Returns

`string`

The update permission, or undefined.

***

### getUpdateServiceMethod()

> `protected` **getUpdateServiceMethod**(): `string`

Returns the update service method name.

#### Returns

`string`

The service method.

***

### hasDeletePermission()

> `protected` **hasDeletePermission**(): `boolean`

Whether the current user has delete permission.

#### Returns

`boolean`

True when permitted.

***

### hasInsertPermission()

> `protected` **hasInsertPermission**(): `boolean`

Whether the current user has insert permission.

#### Returns

`boolean`

True when permitted.

***

### hasSavePermission()

> `protected` **hasSavePermission**(): `boolean`

Whether the current user has save permission (insert or update).

#### Returns

`boolean`

True when permitted.

***

### hasUndeletePermission()

> `protected` **hasUndeletePermission**(): `boolean`

Checks whether the current user may undelete rows.

#### Returns

`boolean`

True when undeletion is allowed.

***

### hasUnsavedChanges()

> **hasUnsavedChanges**(): `boolean`

Whether the dialog has changes that are not saved. It is false for a dialog without the guard, see
`useUnsavedChangesGuard`, and after a save or a delete until a record is loaded again.

#### Returns

`boolean`

***

### hasUpdatePermission()

> `protected` **hasUpdatePermission**(): `boolean`

Whether the current user has update permission.

#### Returns

`boolean`

True when permitted.

***

### hideUnsavedChangesGuard()

> `protected` **hideUnsavedChangesGuard**(): `void`

Hides the guard of the unsaved changes, as "Keep editing" does.

#### Returns

`void`

***

### initDialog()

> `protected` **initDialog**(): `void`

Initializes the underlying dialog element.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`initDialog`](BaseDialog.md#initdialog)

***

### initLocalizer()

> `protected` **initLocalizer**(): `void`

Initializes the entity localizer.

#### Returns

`void`

***

### initPropertyGrid()

> `protected` **initPropertyGrid**(): `void`

Initializes the property grid from the PropertyGrid element.

#### Returns

`void`

***

### isCloneMode()

> `protected` **isCloneMode**(): `boolean`

Whether the dialog is in clone mode.

#### Returns

`boolean`

True when cloning.

***

### isDeleted()

> `protected` **isDeleted**(): `boolean`

Whether the current entity is soft-deleted.

#### Returns

`boolean`

True when deleted.

***

### isEditMode()

> `protected` **isEditMode**(): `boolean`

Whether the dialog is editing an existing entity.

#### Returns

`boolean`

True when editing.

***

### isNew()

> `protected` **isNew**(): `boolean`

Whether the dialog is creating a new entity.

#### Returns

`boolean`

True when new.

***

### isNewOrDeleted()

> `protected` **isNewOrDeleted**(): `boolean`

Whether the entity is new or soft-deleted.

#### Returns

`boolean`

True when new or deleted.

***

### isSmallForm()

> `protected` **isSmallForm**(): `boolean`

Whether the form is small enough to open as a modal dialog: no tabs, and at most
`EntityDialog.defaultOptions.smallFormFields` visible fields.

#### Returns

`boolean`

***

### isViewMode()

> `protected` **isViewMode**(): `boolean`

Whether the dialog is in view mode (read-only display of an existing entity).

#### Returns

`boolean`

True when in view mode.

***

### leaveGuarded()

> **leaveGuarded**(`leave?`, `result?`): `void`

Runs an action that leaves the record of the dialog, e.g. one that loads another record into it: at once when
there are no unsaved changes, and otherwise when "Discard changes" of the guard is clicked.

#### Parameters

##### leave?

() => `void`

The action; null closes the dialog.

##### result?

`string`

The result the dialog is closed with when there is no action.

#### Returns

`void`

***

### load()

> **load**(`entityOrId`, `done`, `fail?`): `PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Loads an entity or id into the dialog.

#### Parameters

##### entityOrId

`any`

Entity instance or identifier to load.

##### done

() => `void`

Callback invoked when loading completes.

##### fail?

(`ex`) => `void`

Optional callback invoked on failure.

#### Returns

`PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

A promise resolving to the retrieve response.

#### Implementation of

[`IEditDialog`](IEditDialog.md).[`load`](IEditDialog.md#load)

***

### loadById()

> **loadById**(`id`, `callback?`, `fail?`): `PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Loads an entity by id.

#### Parameters

##### id

`any`

The entity id.

##### callback?

(`response`) => `void`

Optional callback invoked on success.

##### fail?

() => `void`

Optional callback invoked on failure.

#### Returns

`PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

A promise resolving to the retrieve response.

***

### loadByIdAndOpenDialog()

> **loadByIdAndOpenDialog**(`entityId`, `asPanel?`, `callback?`, `fail?`): `PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Loads an entity by id and opens the dialog.

#### Parameters

##### entityId

`any`

The entity id to load.

##### asPanel?

`boolean`

When true, opens as a panel.

##### callback?

(`response`) => `void`

Optional callback invoked on success.

##### fail?

() => `void`

Optional callback invoked on failure.

#### Returns

`PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

A promise resolving to the retrieve response.

***

### loadByIdHandler()

> `protected` **loadByIdHandler**(`options`, `callback`, `fail`): `PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Executes the retrieve service call.

#### Parameters

##### options

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Service options.

##### callback

(`response`) => `void`

Callback invoked on success.

##### fail

() => `void`

Callback invoked on failure.

#### Returns

`PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

A promise resolving to the retrieve response.

***

### loadEntity()

> `protected` **loadEntity**(`entity`): `void`

Loads an entity into the property grid.

#### Parameters

##### entity

`TItem`

The entity to load.

#### Returns

`void`

***

### loadEntityAndOpenDialog()

> **loadEntityAndOpenDialog**(`entity`, `asPanel?`): `void`

Loads an entity and opens the dialog.

#### Parameters

##### entity

`TItem`

The entity to load.

##### asPanel?

`boolean`

When true, opens as a panel.

#### Returns

`void`

***

### loadNewAndOpenDialog()

> **loadNewAndOpenDialog**(`asPanel?`): `void`

Loads a new empty entity and opens the dialog.

#### Parameters

##### asPanel?

`boolean`

When true, opens as a panel.

#### Returns

`void`

***

### loadResponse()

> `protected` **loadResponse**(`data`): `void`

Loads a retrieve response into the dialog.

#### Parameters

##### data

`any`

The retrieve response data.

#### Returns

`void`

***

### mapSourceItem()

> `protected` **mapSourceItem**(`item`): [`PropertyItem`](../interfaces/PropertyItem.md)

Maps a property item to the item used in the localization grid. The default returns
the item as is (return null for the same effect). Override to clear or modify
permissions / insertable / updatable flags, or to exclude items by returning an item
with `localizable: false`.

#### Parameters

##### item

[`PropertyItem`](../interfaces/PropertyItem.md)

Property item.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)

The item to use, or null to use the item as is.

***

### navigateRecord()

> **navigateRecord**(`direction`): `void`

Loads the record before or after the one of the dialog in its `navigationSource`, after its unsaved changes
are discarded, if it has any, see `leaveGuarded`.

#### Parameters

##### direction

`-1` \| `1`

-1 for the record before it, 1 for the one after it.

#### Returns

`void`

***

### onDeleteSuccess()

> `protected` **onDeleteSuccess**(`response`): `void`

Hook invoked after a successful delete.

#### Parameters

##### response

[`DeleteResponse`](../interfaces/DeleteResponse.md)

The delete response.

#### Returns

`void`

***

### onDialogClose()

> `protected` **onDialogClose**(`result?`): `void`

Hook invoked when the dialog closes; destroys the dialog and removes its element.

#### Parameters

##### result?

`string`

The close result.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`onDialogClose`](BaseDialog.md#ondialogclose)

***

### onLoadingData()

> `protected` **onLoadingData**(`data`): `void`

Hook invoked when data starts loading.

#### Parameters

##### data

[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>

The retrieve response data.

#### Returns

`void`

***

### onSaveSuccess()

> `protected` **onSaveSuccess**(`response`, `initiator?`): `void`

Hook invoked after a successful save.

#### Parameters

##### response

[`SaveResponse`](../interfaces/SaveResponse.md)

The save response.

##### initiator?

[`SaveInitiator`](../type-aliases/SaveInitiator.md)

How the save was initiated.

#### Returns

`void`

***

### propertyItemsReady()

> `protected` **propertyItemsReady**(`itemsData`): `void` \| `PromiseLike`\<`void`\>

Called once property items are available; initializes the property grid and localizer.

#### Parameters

##### itemsData

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Property items data.

#### Returns

`void` \| `PromiseLike`\<`void`\>

***

### reloadById()

> `protected` **reloadById**(): `void`

Reloads the current entity by id.

#### Returns

`void`

***

### renderContents()

> `protected` **renderContents**(): `any`

Renders the dialog contents with toolbar, form, and property grid.

#### Returns

`any`

The rendered content.

#### Overrides

[`Widget`](Widget.md).[`renderContents`](Widget.md#rendercontents)

***

### resetUnsavedChanges()

> `protected` **resetUnsavedChanges**(): `void`

Takes what the dialog would save now as its saved state, so it has no unsaved changes until it is edited
again. It is called when a record is loaded; call it after changing the form in code, e.g. after a value is
saved by a service of its own and put into the form.

#### Returns

`void`

***

### retrieveLocalizations()

> `protected` **retrieveLocalizations**(): `Promise`\<`Record`\<`string`, `Partial`\<`TItem`\>\>\>

Retrieves existing localizations for the current entity.

#### Returns

`Promise`\<`Record`\<`string`, `Partial`\<`TItem`\>\>\>

A promise resolving to the localizations keyed by language.

***

### save()

> `protected` **save**(`callback?`, `initiator?`): `PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\> \| `false`

Validates and saves the entity.

#### Parameters

##### callback?

(`response`) => `void`

Optional callback invoked on success.

##### initiator?

[`SaveInitiator`](../type-aliases/SaveInitiator.md)

How the save was initiated.

#### Returns

`PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\> \| `false`

A promise resolving to the save response, or false when validation fails.

***

### save\_submitHandler()

> `protected` **save\_submitHandler**(`callback`, `initiator`): `PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

Submits the save after validation.

#### Parameters

##### callback

(`response`) => `void`

Callback invoked on success.

##### initiator

[`SaveInitiator`](../type-aliases/SaveInitiator.md)

How the save was initiated.

#### Returns

`PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

A promise resolving to the save response.

***

### saveHandler()

> `protected` **saveHandler**(`options`, `callback`, `initiator`): `PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

Executes the save service call. The button that saves is busy until the call ends, and the save buttons do nothing.

#### Parameters

##### options

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

Service options.

##### callback

(`response`) => `void`

Callback invoked on success.

##### initiator

[`SaveInitiator`](../type-aliases/SaveInitiator.md)

How the save was initiated.

#### Returns

`PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

A promise resolving to the save response.

***

### set\_readOnly()

> **set\_readOnly**(`value`): `void`

Sets whether the dialog is in read-only mode and updates the interface.

#### Parameters

##### value

`boolean`

True to enable read-only mode.

#### Returns

`void`

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`set_readOnly`](IReadOnly.md#set_readonly)

***

### showSaveSuccessMessage()

> `protected` **showSaveSuccessMessage**(`response`, `initiator?`): `void`

Shows a success message after saving.

#### Parameters

##### response

[`SaveResponse`](../interfaces/SaveResponse.md)

The save response.

##### initiator?

[`SaveInitiator`](../type-aliases/SaveInitiator.md)

How the save was initiated.

#### Returns

`void`

***

### undelete()

> `protected` **undelete**(`callback?`): `void` \| `PromiseLike`\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

Undeletes the current entity.

#### Parameters

##### callback?

(`response`) => `void`

Optional callback invoked on success.

#### Returns

`void` \| `PromiseLike`\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

Void or a promise resolving to the undelete response.

***

### undeleteHandler()

> `protected` **undeleteHandler**(`options`, `callback?`): `PromiseLike`\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

Executes the undelete service call.

#### Parameters

##### options

[`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

Service options.

##### callback?

(`response`) => `void`

Optional callback invoked on success.

#### Returns

`PromiseLike`\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

A promise resolving to the undelete response.

***

### updateInterface()

> `protected` **updateInterface**(): `void`

Updates the interface to reflect the current mode and permissions.

#### Returns

`void`

***

### updateTitle()

> `protected` **updateTitle**(): `void`

Updates the dialog title from the entity.

#### Returns

`void`

***

### useAsync()

> `protected` **useAsync**(): `boolean`

#### Returns

`boolean`

***

### useButtonPlacement()

> `protected` **useButtonPlacement**(): `boolean`

Whether the dialog places its buttons in its footer and title bar, see
`EntityDialog.defaultOptions.buttonPlacement`, which a dialog can override for itself.

#### Returns

`boolean`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`useButtonPlacement`](BaseDialog.md#usebuttonplacement)

***

### useRecordNavigation()

> `protected` **useRecordNavigation**(): `boolean`

Whether the dialog has previous and next record buttons while it has a `navigationSource`, which is by
`EntityDialog.defaultOptions.recordNavigation`, true by default; a dialog can override it for itself.

#### Returns

`boolean`

***

### useSaveSplitButton()

> `protected` **useSaveSplitButton**(): `boolean`

Whether the save and apply changes buttons are one split button, see
`EntityDialog.defaultOptions.saveSplitButton`, which a dialog can override for itself.

#### Returns

`boolean`

***

### useUnsavedChangesGuard()

> `protected` **useUnsavedChangesGuard**(): `boolean`

Whether the dialog keeps its record from being left with unsaved changes, see
`EntityDialog.defaultOptions.unsavedChangesGuard`, which a dialog can override for itself.

#### Returns

`boolean`

***

### useViewMode()

> `protected` **useViewMode**(): `boolean`

Whether view mode is enabled for this dialog.

#### Returns

`boolean`

True when view mode is used.

***

### validateBeforeSave()

> `protected` **validateBeforeSave**(): `boolean`

Validates the form before saving.

#### Returns

`boolean`

True when the form is valid.

***

### enableUnsavedChangesGuard()

> `static` **enableUnsavedChangesGuard**(`handler?`): `void`

Turns the guard of the unsaved changes on for the entity dialogs, see
`EntityDialog.defaultOptions.unsavedChangesGuard`. A handler can leave a dialog out by setting `cancel`, e.g.
by its type; a dialog class can do so itself by overriding `useUnsavedChangesGuard`.

#### Parameters

##### handler?

(`args`) => `void`

Called once for each dialog that is created.

#### Returns

`void`

## Inherited Members

From [`BaseDialog`](BaseDialog.md): [`addCssClass`](BaseDialog.md#addcssclass), [`arrange`](BaseDialog.md#arrange), [`autoDisposeWindow`](BaseDialog.md#autodisposewindow), [`dialog`](BaseDialog.md#dialog), [`dialogOpen`](BaseDialog.md#dialogopen), [`dialogTitle`](BaseDialog.md#dialogtitle), [`footerTools`](BaseDialog.md#footertools), [`getDialogButtons`](BaseDialog.md#getdialogbuttons), [`getDialogOptions`](BaseDialog.md#getdialogoptions), [`getInitialDialogTitle`](BaseDialog.md#getinitialdialogtitle), [`getSidePane`](BaseDialog.md#getsidepane), [`getValidatorOptions`](BaseDialog.md#getvalidatoroptions), [`handleResponsive`](BaseDialog.md#handleresponsive), [`initTabs`](BaseDialog.md#inittabs), [`initToolbar`](BaseDialog.md#inittoolbar), [`initUIDialog`](BaseDialog.md#inituidialog), [`initValidator`](BaseDialog.md#initvalidator), [`isStaticPanel`](BaseDialog.md#isstaticpanel), [`onAfterInit`](BaseDialog.md#onafterinit), [`onClose`](BaseDialog.md#onclose), [`onDialogOpen`](BaseDialog.md#ondialogopen), [`onOpen`](BaseDialog.md#onopen), [`placeButtons`](BaseDialog.md#placebuttons), [`placeSidePane`](BaseDialog.md#placesidepane), [`raiseAfterInit`](BaseDialog.md#raiseafterinit), [`resetValidation`](BaseDialog.md#resetvalidation), [`setSubtitle`](BaseDialog.md#setsubtitle), [`sidePane`](BaseDialog.md#sidepane), [`tabs`](BaseDialog.md#tabs), [`toolbar`](BaseDialog.md#toolbar), [`validateForm`](BaseDialog.md#validateform), [`validator`](BaseDialog.md#validator), [`createDefaultElement`](BaseDialog.md#createdefaultelement), [`onAfterInit`](BaseDialog.md#onafterinit-1)

From [`Widget`](Widget.md): [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
