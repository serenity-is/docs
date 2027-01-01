[@serenity-is/corelib](../README.md) / EntityDialog

# Class: EntityDialog\<TItem, P\>

Defined in: [src/ui/dialogs/entitydialog.tsx:119](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L119)

Base dialog for editing entities, integrating property grids, save/delete
operations, localization, and toolbar buttons.

## Extends

- [`BaseDialog`](BaseDialog.md)\<`P`\>

## Type Parameters

### TItem

`TItem`

Entity row type.

### P

`P` = \{ \}

Widget props type.

## Implements

- [`IEditDialog`](IEditDialog.md)
- [`IReadOnly`](IReadOnly.md)

## Constructors

### Constructor

> **new EntityDialog**\<`TItem`, `P`\>(`props?`): `EntityDialog`\<`TItem`, `P`\>

Defined in: [src/ui/dialogs/entitydialog.tsx:413](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L413)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:380](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L380)

***

### autoDisposeWindow

> `protected` **autoDisposeWindow**: `boolean`

Defined in: [src/ui/dialogs/basedialog.tsx:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L35)

Whether the options of the dialog ask for its window to be disposed when it is closed.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`autoDisposeWindow`](BaseDialog.md#autodisposewindow)

***

### cloneButton

> `protected` **cloneButton**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:395](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L395)

***

### deleteButton

> `protected` **deleteButton**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:393](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L393)

***

### dialog

> `protected` **dialog**: [`Dialog`](Dialog.md)

Defined in: [src/ui/dialogs/basedialog.tsx:27](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L27)

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`dialog`](BaseDialog.md#dialog)

***

### domNode

> `readonly` **domNode**: `HTMLElement`

Defined in: [src/ui/widgets/widget.ts:98](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L98)

The DOM node this widget is bound to.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`domNode`](BaseDialog.md#domnode)

***

### editButton

> `protected` **editButton**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:396](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L396)

***

### editClicked

> `protected` **editClicked**: `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2202](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2202)

***

### footerTools

> `protected` **footerTools**: `HTMLElement`

Defined in: [src/ui/dialogs/basedialog.tsx:307](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L307)

The buttons of the toolbar whose `placement` is `footer`, which go into the footer of the dialog.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`footerTools`](BaseDialog.md#footertools)

***

### idPrefix

> `readonly` **idPrefix**: `string`

Defined in: [src/ui/widgets/widget.ts:96](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L96)

The id prefix used for this widget's child element ids.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`idPrefix`](BaseDialog.md#idprefix)

***

### localizer

> `protected` **localizer**: [`EntityLocalizer`](EntityLocalizer.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:398](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L398)

***

### localizerButton

> `protected` **localizerButton**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:399](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L399)

***

### onAfterInit

> `readonly` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DialogEvent`](../interfaces/DialogEvent.md)\>

Defined in: [src/ui/dialogs/basedialog.tsx:38](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L38)

Raised after this dialog is initialized.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`onAfterInit`](BaseDialog.md#onafterinit)

***

### onAfterLoadEntity

> `readonly` **onAfterLoadEntity**: [`PubSub`](PubSub.md)\<[`EntityDialogEvent`](../interfaces/EntityDialogEvent.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:407](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L407)

Raised after this dialog loads an entity.

***

### options

> `protected` `readonly` **options**: [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:92](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L92)

The widget's options/props.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`options`](BaseDialog.md#options)

***

### propertyGrid

> `protected` **propertyGrid**: [`PropertyGrid`](PropertyGrid.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:126](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L126)

***

### propertyItemsData

> `protected` **propertyItemsData**: [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:125](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L125)

***

### saveAndCloseButton

> `protected` **saveAndCloseButton**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:379](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L379)

***

### saveAndNewButton

> `protected` **saveAndNewButton**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:381](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L381)

***

### saveAndNextButton

> `protected` **saveAndNextButton**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:382](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L382)

***

### sidePane

> `protected` **sidePane**: `HTMLElement`

Defined in: [src/ui/dialogs/basedialog.tsx:381](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L381)

The pane beside the form, `aside.s-dialog-side-pane`, if [getSidePane](#getsidepane) returned one.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`sidePane`](BaseDialog.md#sidepane)

***

### tabs

> `protected` **tabs**: [`Fluent`](../interfaces/Fluent.md)\<`HTMLElement`\>

Defined in: [src/ui/dialogs/basedialog.tsx:24](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L24)

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`tabs`](BaseDialog.md#tabs)

***

### toolbar

> `protected` **toolbar**: [`Toolbar`](Toolbar.md)

Defined in: [src/ui/dialogs/basedialog.tsx:25](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L25)

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`toolbar`](BaseDialog.md#toolbar)

***

### undeleteButton

> `protected` **undeleteButton**: [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:394](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L394)

***

### uniqueName

> `readonly` **uniqueName**: `string`

Defined in: [src/ui/widgets/widget.ts:94](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L94)

A unique name for this widget instance, used for event namespacing.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`uniqueName`](BaseDialog.md#uniquename)

***

### validator

> `protected` **validator**: `any`

Defined in: [src/ui/dialogs/basedialog.tsx:26](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L26)

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`validator`](BaseDialog.md#validator)

***

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

Defined in: [src/ui/dialogs/entitydialog.tsx:120](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L120)

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`[typeInfo]`](IReadOnly.md#typeinfo)

#### Overrides

[`BaseDialog`](BaseDialog.md).[`[typeInfo]`](BaseDialog.md#typeinfo)

***

### defaultDeferInit

> `static` **defaultDeferInit**: `boolean` = `false`

Defined in: [src/ui/widgets/widget.ts:106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L106)

Whether the classes that neither have a DeferInitAttribute (see Attributes.deferInit) nor override
[deferredInit](#deferredinit), nor have a base class that says `true` or `false`, defer their initialization; false by
default. An application whose widgets are written for deferred
initialization turns it on in its script init, before any widget is created.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`defaultDeferInit`](BaseDialog.md#defaultdeferinit)

***

### defaultOptions

> `readonly` `static` **defaultOptions**: `object`

Defined in: [src/ui/dialogs/entitydialog.tsx:133](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L133)

Settings for all entity dialogs, which an application sets in its script initialization. They are not merged
into the options of a dialog: each dialog reads them when it needs them. A dialog changes one for itself by
overriding the method that the setting names, e.g. `useSaveSplitButton` for `saveSplitButton`.

#### applyChangesPlacement

> **applyChangesPlacement**: `"toolbar"` \| `"hint"`

Where the dialogs with `buttonPlacement` have their apply changes button, which does not close the dialog like the
ones in the footer: `hint` has it as a small button in the hint of its hotkey at the start of the footer, e.g.
"Ctrl S to save & keep open", and as a button of the footer where the hint is not shown, e.g. on a phone. `toolbar`
has it as the first button of the toolbar, as an icon with a tooltip.
A dialog can tell it for itself by overriding `getApplyChangesPlacement`. Default is null, which is `hint`.

#### buttonPlacement

> **buttonPlacement**: `boolean`

Whether the dialogs place their buttons like a modal with a header and a footer, also as a panel: the save
button, as a primary button, and a cancel button in the footer, the toolbar with the other buttons in the
title bar, next to the title, and the duplicate and delete buttons in the actions menu of the toolbar. See
also `applyChangesPlacement`. A
dialog can tell it for itself by overriding `useButtonPlacement`. Default is null, which is false.

#### entityToolbarButtons()

> **entityToolbarButtons**: (`buttons`, `dialog`) => `void` \| [`ToolButton`](../interfaces/ToolButton.md)[]

Called with the standard toolbar buttons of each dialog, e.g. to give the apply changes button a title, a
button a hint or another icon, or to add or remove a button. It can change the buttons in place or return
other ones. It runs before the save button becomes a split button and before the buttons are placed in the
footer, title bar and actions menu, so a title given to the apply changes button is also its title as an item
of the split button, while `saveSplitButton` and `buttonPlacement` still decide where they are. The dialog is
the second argument; it is an `EntityGridDialog` for one, which shares these buttons. A dialog can still
override `getToolbarButtons` for itself. Default is null.

##### Parameters

###### buttons

[`ToolButton`](../interfaces/ToolButton.md)[]

###### dialog

`EntityDialog`\<`any`, `any`\>

##### Returns

`void` \| [`ToolButton`](../interfaces/ToolButton.md)[]

#### recordNavigation

> **recordNavigation**: `boolean`

Whether the dialogs that have a `navigationSource`, e.g. the grid they were opened from, have previous and
next record buttons that load the record before or after theirs in it. A dialog can tell it for itself by
overriding `useRecordNavigation`. Default is null, which is true.

#### saveSplitButton

> **saveSplitButton**: `boolean`

Whether the save and apply changes buttons of the dialogs are one split button: its main part saves and
closes, and its arrow opens "Save & Keep Open", which is the apply changes button, "Save & New" and
"Save & Next". With `buttonPlacement`, "Save & Keep Open" is where `applyChangesPlacement` tells instead. A
dialog can tell it for itself by overriding `useSaveSplitButton`. Default is null, which is false.

#### smallFormFields

> **smallFormFields**: `number`

The most visible fields of a form that opens as a modal dialog, though the entity dialogs open as panels: a
dialog with no tabs and at most this many fields in its form, unless its class asks for a panel itself, i.e.
has a panel attribute of its own and not only the one of `EntityDialog`. Opening it with `dialogOpen(true)`,
or `openDialogAsPanel` of an inplace add, still makes it a panel. A dialog can tell it for itself by
overriding `getPreferPanel`. Default is null, which is 6; 0 turns it off.

#### unsavedChangesGuard

> **unsavedChangesGuard**: `boolean`

Whether the dialogs keep a record with unsaved changes from being left by mistake: closing such a dialog
shows "Keep editing" and "Discard changes" in place of its cancel button, with a message, and every
further try shakes "Discard changes"; a dialog with no cancel button in its footer asks to discard in a
confirmation. Leaving the page asks too. A dialog can tell it for itself by overriding
`useUnsavedChangesGuard`. Default is null, which is false. `EntityDialog.enableUnsavedChangesGuard` turns
it on with a handler that can leave some dialogs out.

***

### isComponent

> `readonly` `static` **isComponent**: `true` = `true`

Defined in: [src/ui/widgets/widget.ts:530](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L530)

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`isComponent`](BaseDialog.md#iscomponent)

***

### onAfterInit

> `readonly` `static` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DialogEvent`](../interfaces/DialogEvent.md)\>

Defined in: [src/ui/dialogs/basedialog.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L33)

Static event raised after any dialog is initialized, e.g. when the form, the tabs and the toolbar of an entity
dialog are there, for a feature that adds a tab or a button to some dialogs, e.g. a help or an assistant.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`onAfterInit`](BaseDialog.md#onafterinit-1)

***

### onAfterLoadEntity

> `readonly` `static` **onAfterLoadEntity**: [`PubSub`](PubSub.md)\<[`EntityDialogEvent`](../interfaces/EntityDialogEvent.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:405](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L405)

Static event raised after any entity dialog loads an entity, a new one or one by its id, once the dialog has
updated its interface for it.

## Accessors

### dialogTitle

#### Get Signature

> **get** **dialogTitle**(): `string`

Defined in: [src/ui/dialogs/basedialog.tsx:480](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L480)

Returns the current dialog title.

##### Returns

`string`

The dialog title.

#### Set Signature

> **set** **dialogTitle**(`value`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:488](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L488)

Sets the dialog title: a text, or an element or fragment, e.g. a text with a badge after it, whose text is
what the getter returns.

##### Parameters

###### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

##### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`dialogTitle`](BaseDialog.md#dialogtitle)

***

### element

#### Get Signature

> **get** **element**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:216](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L216)

Returns a Fluent(this.domNode) object

##### Returns

[`Fluent`](../interfaces/Fluent.md)

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`element`](BaseDialog.md#element)

***

### entity

#### Get Signature

> **get** **entity**(): `TItem`

Defined in: [src/ui/dialogs/entitydialog.tsx:542](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L542)

Returns the current entity.

##### Returns

`TItem`

The entity.

#### Set Signature

> **set** **entity**(`value`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:547](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L547)

Sets the current entity.

##### Parameters

###### value

`TItem`

##### Returns

`void`

***

### entityId

#### Get Signature

> **get** **entityId**(): `any`

Defined in: [src/ui/dialogs/entitydialog.tsx:560](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L560)

Returns the current entity id.

##### Returns

`any`

The entity id.

#### Set Signature

> **set** **entityId**(`value`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:565](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L565)

Sets the current entity id.

##### Parameters

###### value

`any`

##### Returns

`void`

***

### entityType

#### Get Signature

> **get** **entityType**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:456](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L456)

The entity type of the dialog, e.g. "Northwind.Order", which is the class name of the dialog without its root
namespace and "Dialog" suffix, unless the dialog gives another one.

##### Returns

`string`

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

[`BaseDialog`](BaseDialog.md).[`initialized`](BaseDialog.md#initialized)

***

### navigationSource

#### Get Signature

> **get** **navigationSource**(): [`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:233](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L233)

The list of records the dialog steps through with its previous and next record buttons, e.g. the grid or the
view it was opened from. An entity grid sets itself for the dialogs it opens, unless one is set already; null
for a dialog without these buttons. See also `useRecordNavigation`.

##### Returns

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

#### Set Signature

> **set** **navigationSource**(`value`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:237](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L237)

##### Parameters

###### value

[`RecordNavigationSource`](../interfaces/RecordNavigationSource.md)

##### Returns

`void`

***

### props

#### Get Signature

> **get** **props**(): [`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Defined in: [src/ui/widgets/widget.ts:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L503)

Returns the widget's props/options.

##### Returns

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`props`](BaseDialog.md#props)

***

### readOnly

#### Get Signature

> **get** **readOnly**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2093](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2093)

Whether the dialog is in read-only mode.

##### Returns

`boolean`

#### Set Signature

> **set** **readOnly**(`value`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:2098](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2098)

Sets whether the dialog is in read-only mode.

##### Parameters

###### value

`boolean`

##### Returns

`void`

***

### usesDeferredInit

#### Get Signature

> **get** `protected` **usesDeferredInit**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L129)

Whether this widget defers its initialization, see [isDeferredInit](Widget.md#isdeferredinit).

##### Returns

`boolean`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`usesDeferredInit`](BaseDialog.md#usesdeferredinit)

***

### defaultLanguageList

#### Get Signature

> **get** `static` **defaultLanguageList**(): `string`[][]

Defined in: [src/ui/dialogs/entitydialog.tsx:2244](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2244)

Returns the default language list for localization.

##### Returns

`string`[][]

The default language list.

#### Set Signature

> **set** `static` **defaultLanguageList**(`value`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:2249](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2249)

Sets the default language list for localization.

##### Parameters

###### value

`string`[][]

##### Returns

`void`

## Methods

### addCssClass()

> `protected` **addCssClass**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:127](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L127)

Hook for subclasses to add CSS classes; the class goes to the dialog/modal/panel element.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`addCssClass`](BaseDialog.md#addcssclass)

***

### addUnsavedChangesCheck()

> **addUnsavedChangesCheck**(`check`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1039](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1039)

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

[`BaseDialog`](BaseDialog.md).[`addValidationRule`](BaseDialog.md#addvalidationrule)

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

[`BaseDialog`](BaseDialog.md).[`addValidationRule`](BaseDialog.md#addvalidationrule)

***

### afterInit()

> `protected` **afterInit**(): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/dialogs/entitydialog.tsx:478](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L478)

Hook invoked after the dialog is initialized, which may be async in a dialog that defers its initialization, see
[Widget.isDeferredInit](Widget.md#isdeferredinit).

#### Returns

`void` \| `PromiseLike`\<`void`\>

***

### afterLoadEntity()

> `protected` **afterLoadEntity**(): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1219](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1219)

Hook invoked after loading an entity; updates the interface and title.

#### Returns

`void`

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

[`BaseDialog`](BaseDialog.md).[`afterRender`](BaseDialog.md#afterrender)

***

### arrange()

> **arrange**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:437](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L437)

Triggers layout on all elements that require it.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`arrange`](BaseDialog.md#arrange)

***

### beforeLoadEntity()

> `protected` **beforeLoadEntity**(`entity`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1212](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1212)

Hook invoked before loading an entity; clears localization state.

#### Parameters

##### entity

`TItem`

The entity being loaded.

#### Returns

`void`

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

[`BaseDialog`](BaseDialog.md).[`byId`](BaseDialog.md#byid)

***

### canSaveAndNew()

> `protected` **canSaveAndNew**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:1681](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1681)

Whether the dialog offers "Save & New" for a new record, in the split save button. Override to return false
for a dialog whose new records can't be started by the dialog alone, e.g. one that is opened with values
that change from one record to the next.

#### Returns

`boolean`

***

### canSaveAndNext()

> `protected` **canSaveAndNext**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:1799](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1799)

Whether the dialog offers "Save & Next" in the split save button, which saves its record and loads the next
one of its `navigationSource`: while it edits a record that has one after it there. Override to return false
for a dialog that should not have it.

#### Returns

`boolean`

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

[`BaseDialog`](BaseDialog.md).[`change`](BaseDialog.md#change)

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

[`BaseDialog`](BaseDialog.md).[`changeSelect2`](BaseDialog.md#changeselect2)

***

### commitEdits()

> `protected` **commitEdits**(): `Promise`\<`boolean`\>

Defined in: [src/ui/dialogs/entitydialog.tsx:1473](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1473)

Commits pending edits in the property grid.

#### Returns

`Promise`\<`boolean`\>

True when the commit succeeds.

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/dialogs/entitydialog.tsx:425](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L425)

Initializes a dialog that defers its initialization (see [Widget.isDeferredInit](Widget.md#isdeferredinit)): its form and localizer, with the
property items it loads asynchronously, and then [afterInit](#afterinit), either of which may be async.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`BaseDialog`](BaseDialog.md).[`deferredInit`](BaseDialog.md#deferredinit)

***

### deleteHandler()

> `protected` **deleteHandler**(`options`, `callback`): `PromiseLike`\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:697](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L697)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:518](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L518)

Cleans up the property grid, localizer, and toolbar buttons.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`destroy`](BaseDialog.md#destroy)

***

### dialogClose()

> **dialogClose**(`result?`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1140](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1140)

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

### dialogOpen()

> **dialogOpen**(`asPanel?`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:223](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L223)

Opens the dialog, optionally as a panel.

#### Parameters

##### asPanel?

`boolean`

When true, opens as a panel instead of a modal dialog.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`dialogOpen`](BaseDialog.md#dialogopen)

***

### doDelete()

> `protected` **doDelete**(`callback`): `PromiseLike`\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:714](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L714)

Deletes the current entity.

#### Parameters

##### callback

(`response`) => `void`

Callback invoked on success.

#### Returns

`PromiseLike`\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

A promise resolving to the delete response.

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

[`BaseDialog`](BaseDialog.md).[`findById`](BaseDialog.md#findbyid)

***

### ~~get\_entityId()~~

> `protected` **get\_entityId**(): `any`

Defined in: [src/ui/dialogs/entitydialog.tsx:552](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L552)

#### Returns

`any`

#### Deprecated

use entityId

***

### get\_readOnly()

> **get\_readOnly**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2106](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2106)

Returns whether the dialog is in read-only mode.

#### Returns

`boolean`

True when read-only.

#### Implementation of

[`IReadOnly`](IReadOnly.md).[`get_readOnly`](IReadOnly.md#get_readonly)

***

### getApplyChangesPlacement()

> `protected` **getApplyChangesPlacement**(): `"toolbar"` \| `"hint"`

Defined in: [src/ui/dialogs/entitydialog.tsx:1672](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1672)

Where the dialog has its apply changes button when it places its buttons in its footer and title bar, see
`EntityDialog.defaultOptions.applyChangesPlacement`, which a dialog can override for itself.

#### Returns

`"toolbar"` \| `"hint"`

***

### getCloningEntity()

> `protected` **getCloningEntity**(): `TItem`

Defined in: [src/ui/dialogs/entitydialog.tsx:1986](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1986)

Returns a clone of the current entity with identity and state fields removed. The fields of the upload editors
are left out, too, as their files belong to the current entity, and only new uploads are accepted for another one.

#### Returns

`TItem`

The cloning entity.

***

### getConcurrencyVersionProperty()

> `protected` **getConcurrencyVersionProperty**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:870](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L870)

Returns the concurrency version property for the entity, if any.

#### Returns

`string`

The concurrency version property name.

***

### getCreateServiceMethod()

> `protected` **getCreateServiceMethod**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:1493](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1493)

Returns the create service method name.

#### Returns

`string`

The service method.

***

### getCssClass()

> `protected` **getCssClass**(): `string`

Defined in: [src/ui/widgets/widget.ts:231](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L231)

Returns the CSS class(es) applied to the widget's DOM node.

#### Returns

`string`

The space-separated CSS class string.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`getCssClass`](BaseDialog.md#getcssclass)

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

[`BaseDialog`](BaseDialog.md).[`getCustomAttribute`](BaseDialog.md#getcustomattribute)

***

### getDeleteOptions()

> `protected` **getDeleteOptions**(`callback`): [`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`DeleteResponse`](../interfaces/DeleteResponse.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:672](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L672)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:2146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2146)

Returns the delete permission for the entity.

#### Returns

`string`

The delete permission, or undefined.

***

### getDeleteRequest()

> `protected` **getDeleteRequest**(): [`DeleteRequest`](../interfaces/DeleteRequest.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:661](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L661)

Returns the delete request for the current entity.

#### Returns

[`DeleteRequest`](../interfaces/DeleteRequest.md)

The delete request.

***

### getDeleteServiceMethod()

> `protected` **getDeleteServiceMethod**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:705](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L705)

Returns the delete service method name.

#### Returns

`string`

The service method.

***

### getDialogButtons()

> `protected` **getDialogButtons**(): [`DialogButton`](../interfaces/DialogButton.md)[]

Defined in: [src/ui/dialogs/basedialog.tsx:464](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L464)

Returns the dialog buttons for this dialog.

#### Returns

[`DialogButton`](../interfaces/DialogButton.md)[]

Dialog button definitions.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`getDialogButtons`](BaseDialog.md#getdialogbuttons)

***

### getDialogOptions()

> `protected` **getDialogOptions**(): [`DialogOptions`](../interfaces/DialogOptions.md)

Defined in: [src/ui/dialogs/basedialog.tsx:160](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L160)

Returns the options used to create the underlying dialog.

#### Returns

[`DialogOptions`](../interfaces/DialogOptions.md)

Dialog options.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`getDialogOptions`](BaseDialog.md#getdialogoptions)

***

### getEntityNameFieldValue()

> `protected` **getEntityNameFieldValue**(): `any`

Defined in: [src/ui/dialogs/entitydialog.tsx:573](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L573)

Returns the value of the entity name field.

#### Returns

`any`

The name field value.

***

### getEntitySingular()

> `protected` **getEntitySingular**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:807](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L807)

Returns the localized singular name for the entity.

#### Returns

`string`

The entity singular name.

***

### getEntitySubtitle()

> `protected` **getEntitySubtitle**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:602](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L602)

Returns the subtitle shown under the title of the dialog, e.g. whose record it is. None by default.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

The subtitle, or null for none.

***

### getEntityTitle()

> `protected` **getEntityTitle**(): [`RenderableContent`](../type-aliases/RenderableContent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:581](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L581)

Returns the title for the dialog based on the current mode.

#### Returns

[`RenderableContent`](../type-aliases/RenderableContent.md)

The dialog title.

***

### getEntityType()

> `protected` **getEntityType**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:740](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L740)

Returns the entity type name derived from the dialog class name.

#### Returns

`string`

The entity type.

***

### getFormKey()

> `protected` **getFormKey**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:765](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L765)

Returns the form key used to load property items.

#### Returns

`string`

The form key.

***

### getGridField()

> **getGridField**(): [`Fluent`](../interfaces/Fluent.md)

Defined in: [src/ui/widgets/widget.ts:302](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L302)

Returns the closest `.field` element containing the widget's DOM node.

#### Returns

[`Fluent`](../interfaces/Fluent.md)

A [Fluent](../functions/Fluent.md) wrapper for the grid field.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`getGridField`](BaseDialog.md#getgridfield)

***

### getIdProperty()

> `protected` **getIdProperty**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:837](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L837)

Returns the id property for the entity.

#### Returns

`string`

The id property name.

***

### getInitialDialogTitle()

> `protected` **getInitialDialogTitle**(): `string`

Defined in: [src/ui/dialogs/basedialog.tsx:135](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L135)

Returns the initial dialog title.

#### Returns

`string`

The initial title text.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`getInitialDialogTitle`](BaseDialog.md#getinitialdialogtitle)

***

### getInsertPermission()

> `protected` **getInsertPermission**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:2130](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2130)

Returns the insert permission for the entity.

#### Returns

`string`

The insert permission, or undefined.

***

### getIsActiveProperty()

> `protected` **getIsActiveProperty**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:854](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L854)

Returns the is-active property for the entity.

#### Returns

`string`

The is-active property name.

***

### getIsDeletedProperty()

> `protected` **getIsDeletedProperty**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:862](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L862)

#### Returns

`string`

***

### getLanguages()

> `protected` **getLanguages**(): [`LanguageList`](../type-aliases/LanguageList.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:1378](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1378)

Returns the list of languages for localization.

#### Returns

[`LanguageList`](../type-aliases/LanguageList.md)

The language list.

***

### getLoadByIdOptions()

> `protected` **getLoadByIdOptions**(`id`, `callback`): [`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Defined in: [src/ui/dialogs/entitydialog.tsx:1260](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1260)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1278](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1278)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1346](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1346)

Returns the options for the entity localizer.

#### Returns

[`EntityLocalizerOptions`](../interfaces/EntityLocalizerOptions.md)

Localizer options.

***

### getLocalTextDbPrefix()

> `protected` **getLocalTextDbPrefix**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:778](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L778)

Returns the local text database prefix for this dialog.

#### Returns

`string`

The local text db prefix.

***

### getLocalTextPrefix()

> `protected` **getLocalTextPrefix**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:794](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L794)

Returns the local text prefix for this dialog.

#### Returns

`string`

The local text prefix.

***

### getNameProperty()

> `protected` **getNameProperty**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:820](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L820)

Returns the name property for the entity.

#### Returns

`string`

The name property name.

***

### getPreferPanel()

> `protected` **getPreferPanel**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:491](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L491)

Whether the dialog opens as a panel when the one that opens it doesn't tell. A small form opens as a modal dialog,
unless the class asks for a panel itself, see `EntityDialog.defaultOptions.smallFormFields`.

#### Returns

`boolean`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getPreferPanel`](BaseDialog.md#getpreferpanel)

***

### getPropertyGridOptions()

> `protected` **getPropertyGridOptions**(): [`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:1456](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1456)

Returns the options for the property grid.

#### Returns

[`PropertyGridOptions`](../interfaces/PropertyGridOptions.md)

Property grid options.

***

### getPropertyItems()

> `protected` **getPropertyItems**(): [`PropertyItem`](../interfaces/PropertyItem.md)[]

Defined in: [src/ui/dialogs/entitydialog.tsx:1409](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1409)

Returns the property items for this dialog.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)[]

The property items.

***

### getPropertyItemsData()

> `protected` **getPropertyItemsData**(): [`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:1417](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1417)

Loads the property items data, either from script data or local items.

#### Returns

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

The property items data.

***

### getPropertyItemsDataAsync()

> `protected` **getPropertyItemsDataAsync**(): `Promise`\<[`PropertyItemsData`](../interfaces/PropertyItemsData.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:1438](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1438)

Asynchronously loads the property items data, which a dialog that defers its initialization uses. A subclass that
gives its items by overriding only the sync [getPropertyItemsData](#getpropertyitemsdata), or [getPropertyItems](#getpropertyitems) without a
script to load, gets them here too, as the sync loader would.

#### Returns

`Promise`\<[`PropertyItemsData`](../interfaces/PropertyItemsData.md)\>

A promise resolving to the property items data.

***

### getRecordNavigationButton()

> `protected` **getRecordNavigationButton**(): [`ToolButton`](../interfaces/ToolButton.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:341](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L341)

Returns the button with the previous and next record buttons of the dialog, a `stepper` with where its record
is in its `navigationSource` between them, e.g. "3 of 120". It is shown while the record is in a list of more
than one. Like the other buttons of a dialog with its toolbar in its title bar, it is in the actions menu in a
narrow one; a dialog can return it with `inActionsMenu: false` to keep it there, or return null to have none.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)

***

### getRecordPosition()

> `protected` **getRecordPosition**(): [`RecordPosition`](../interfaces/RecordPosition.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:262](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L262)

Returns where the record of the dialog is in its `navigationSource`; null when it has none, does not use it,
or has no record that is in it, e.g. a new one. A record that was in it and is not any more, e.g. as it does not
match the filters of the grid after a save, has an index of -1, and can still be stepped from.

#### Returns

[`RecordPosition`](../interfaces/RecordPosition.md)

***

### getRetrieveServiceMethod()

> `protected` **getRetrieveServiceMethod**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:1295](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1295)

Returns the retrieve service method name.

#### Returns

`string`

The service method.

***

### getRowDefinition()

> `protected` **getRowDefinition**(): [`IRowDefinition`](../interfaces/IRowDefinition.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:730](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L730)

Returns the row definition for this dialog.

#### Returns

[`IRowDefinition`](../interfaces/IRowDefinition.md)

The row definition, or null.

***

### getSaveAndNewEntity()

> `protected` **getSaveAndNewEntity**(): `TItem`

Defined in: [src/ui/dialogs/entitydialog.tsx:1689](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1689)

Returns the entity "Save & New" loads after saving: a copy of what the dialog was opened with for its new
record, e.g. the ID of its master record, so the next one starts the same way.

#### Returns

`TItem`

***

### getSaveEntity()

> `protected` **getSaveEntity**(): `TItem`

Defined in: [src/ui/dialogs/entitydialog.tsx:1535](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1535)

Returns the entity populated from the property grid.

#### Returns

`TItem`

The saved entity.

***

### getSaveHotkeyHint()

> `protected` **getSaveHotkeyHint**(`hotkey`, `keepsOpen?`): [`RenderableContent`](../type-aliases/RenderableContent.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:1813](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1813)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1511](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1511)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1562](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1562)

Returns the save request for the current entity.

#### Returns

[`SaveRequest`](../interfaces/SaveRequest.md)\<`TItem`\>

The save request.

***

### getService()

> `protected` **getService**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:876](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L876)

#### Returns

`string`

***

### getSidePane()

> `protected` **getSidePane**(): `HTMLElement` \| `DocumentFragment` \| `SVGElement` \| `MathMLElement`

Defined in: [src/ui/dialogs/basedialog.tsx:376](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L376)

Returns the content of a pane that is shown beside the form of the dialog, e.g. a summary of the record that
stays in view while its tabs are switched; null, the default, for a dialog without one. It is called once, when
the dialog is created, so a pane whose content changes returns an element and updates what is in it.

#### Returns

`HTMLElement` \| `DocumentFragment` \| `SVGElement` \| `MathMLElement`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`getSidePane`](BaseDialog.md#getsidepane)

***

### getToolbarButtons()

> `protected` **getToolbarButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Defined in: [src/ui/dialogs/entitydialog.tsx:1697](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1697)

Returns the toolbar buttons for the entity dialog.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`getToolbarButtons`](BaseDialog.md#gettoolbarbuttons)

***

### getUndeleteOptions()

> `protected` **getUndeleteOptions**(`callback?`): [`ServiceOptions`](../interfaces/ServiceOptions.md)\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:2045](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2045)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:2163](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2163)

Returns the permission key required to undelete a row.

#### Returns

`string`

Undelete permission or undefined.

***

### getUndeleteRequest()

> `protected` **getUndeleteRequest**(): [`UndeleteRequest`](../interfaces/UndeleteRequest.md)

Defined in: [src/ui/dialogs/entitydialog.tsx:2036](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2036)

Returns the undelete request for the current entity.

#### Returns

[`UndeleteRequest`](../interfaces/UndeleteRequest.md)

The undelete request.

***

### getUndeleteServiceMethod()

> `protected` **getUndeleteServiceMethod**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:2076](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2076)

Returns the undelete service method name.

#### Returns

`string`

The service method.

***

### getUnsavedChangesState()

> `protected` **getUnsavedChangesState**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:1000](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1000)

Returns what tells the unsaved changes of the dialog: what it would save, as a string, which is compared with
the one taken when the record was loaded. Override to add what is edited outside the form.

#### Returns

`string`

***

### getUpdatePermission()

> `protected` **getUpdatePermission**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:2138](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2138)

Returns the update permission for the entity.

#### Returns

`string`

The update permission, or undefined.

***

### getUpdateServiceMethod()

> `protected` **getUpdateServiceMethod**(): `string`

Defined in: [src/ui/dialogs/entitydialog.tsx:1501](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1501)

Returns the update service method name.

#### Returns

`string`

The service method.

***

### getValidatorOptions()

> `protected` **getValidatorOptions**(): `any`

Defined in: [src/ui/dialogs/basedialog.tsx:404](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L404)

Returns the validator options for the form.

#### Returns

`any`

Validator options.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`getValidatorOptions`](BaseDialog.md#getvalidatoroptions)

***

### handleResponsive()

> `protected` **handleResponsive**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:520](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L520)

Handles responsive layout for the dialog.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`handleResponsive`](BaseDialog.md#handleresponsive)

***

### hasDeletePermission()

> `protected` **hasDeletePermission**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2154](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2154)

Whether the current user has delete permission.

#### Returns

`boolean`

True when permitted.

***

### hasInsertPermission()

> `protected` **hasInsertPermission**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2180](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2180)

Whether the current user has insert permission.

#### Returns

`boolean`

True when permitted.

***

### hasSavePermission()

> `protected` **hasSavePermission**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2198](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2198)

Whether the current user has save permission (insert or update).

#### Returns

`boolean`

True when permitted.

***

### hasUndeletePermission()

> `protected` **hasUndeletePermission**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2171](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2171)

Checks whether the current user may undelete rows.

#### Returns

`boolean`

True when undeletion is allowed.

***

### hasUnsavedChanges()

> **hasUnsavedChanges**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:1023](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1023)

Whether the dialog has changes that are not saved. It is false for a dialog without the guard, see
`useUnsavedChangesGuard`, and after a save or a delete until a record is loaded again.

#### Returns

`boolean`

***

### hasUpdatePermission()

> `protected` **hasUpdatePermission**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2189](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2189)

Whether the current user has update permission.

#### Returns

`boolean`

True when permitted.

***

### hideUnsavedChangesGuard()

> `protected` **hideUnsavedChangesGuard**(): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1146](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1146)

Hides the guard of the unsaved changes, as "Keep editing" does.

#### Returns

`void`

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

[`BaseDialog`](BaseDialog.md).[`init`](BaseDialog.md#init)

***

### initAsync()

> **initAsync**(): `Promise`\<`EntityDialog`\<`TItem`, `P`\>\>

Defined in: [src/ui/widgets/widget.ts:388](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L388)

Initializes the widget once and waits until it is initialized: one that defers its initialization (see
[isDeferredInit](Widget.md#isdeferredinit)) runs its [deferredInit](#deferredinit), the first time it is called; others are initialized by their
constructors.

#### Returns

`Promise`\<`EntityDialog`\<`TItem`, `P`\>\>

A promise of this widget, which is rejected when its initialization fails.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`initAsync`](BaseDialog.md#initasync)

***

### initDialog()

> `protected` **initDialog**(): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1156](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1156)

Initializes the underlying dialog element.

#### Returns

`void`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`initDialog`](BaseDialog.md#initdialog)

***

### initLocalizer()

> `protected` **initLocalizer**(): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1369](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1369)

Initializes the entity localizer.

#### Returns

`void`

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

[`BaseDialog`](BaseDialog.md).[`initNow`](BaseDialog.md#initnow)

***

### initPropertyGrid()

> `protected` **initPropertyGrid**(): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1397](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1397)

Initializes the property grid from the PropertyGrid element.

#### Returns

`void`

***

### initTabs()

> `protected` **initTabs**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:510](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L510)

Initializes the tabs from the Tabs element.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`initTabs`](BaseDialog.md#inittabs)

***

### initToolbar()

> `protected` **initToolbar**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:312](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L312)

Initializes the toolbar from the Toolbar element.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`initToolbar`](BaseDialog.md#inittoolbar)

***

### initUIDialog()

> `protected` **initUIDialog**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:205](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L205)

Initializes jQuery UI dialog-specific behavior.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`initUIDialog`](BaseDialog.md#inituidialog)

***

### initValidator()

> `protected` **initValidator**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:411](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L411)

Initializes the form validator.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`initValidator`](BaseDialog.md#initvalidator)

***

### internalRenderContents()

> **internalRenderContents**(): `void`

Defined in: [src/ui/widgets/widget.ts:462](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L462)

Renders the widget's contents and runs any queued after-render callbacks.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`internalRenderContents`](BaseDialog.md#internalrendercontents)

***

### isCloneMode()

> `protected` **isCloneMode**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:610](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L610)

Whether the dialog is in clone mode.

#### Returns

`boolean`

True when cloning.

***

### isDeleted()

> `protected` **isDeleted**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:626](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L626)

Whether the current entity is soft-deleted.

#### Returns

`boolean`

True when deleted.

***

### isEditMode()

> `protected` **isEditMode**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:618](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L618)

Whether the dialog is editing an existing entity.

#### Returns

`boolean`

True when editing.

***

### isNew()

> `protected` **isNew**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:645](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L645)

Whether the dialog is creating a new entity.

#### Returns

`boolean`

True when new.

***

### isNewOrDeleted()

> `protected` **isNewOrDeleted**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:653](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L653)

Whether the entity is new or soft-deleted.

#### Returns

`boolean`

True when new or deleted.

***

### isSmallForm()

> `protected` **isSmallForm**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:503](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L503)

Whether the form is small enough to open as a modal dialog: no tabs, and at most
`EntityDialog.defaultOptions.smallFormFields` visible fields.

#### Returns

`boolean`

***

### isStaticPanel()

> `protected` **isStaticPanel**(): `boolean`

Defined in: [src/ui/dialogs/basedialog.tsx:143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L143)

Whether the dialog renders as a static panel.

#### Returns

`boolean`

True when static.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`isStaticPanel`](BaseDialog.md#isstaticpanel)

***

### isViewMode()

> `protected` **isViewMode**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2209](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2209)

Whether the dialog is in view mode (read-only display of an existing entity).

#### Returns

`boolean`

True when in view mode.

***

### leaveGuarded()

> **leaveGuarded**(`leave?`, `result?`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1064](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1064)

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

### legacyTemplateRender()

> `protected` **legacyTemplateRender**(): `boolean`

Defined in: [src/ui/widgets/widget.ts:487](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L487)

Renders the widget from a legacy `getTemplate` string, if defined.

#### Returns

`boolean`

True if a legacy template was rendered.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`legacyTemplateRender`](BaseDialog.md#legacytemplaterender)

***

### load()

> **load**(`entityOrId`, `done`, `fail?`): `PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>\>

Defined in: [src/ui/dialogs/entitydialog.tsx:890](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L890)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1306](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1306)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1232](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1232)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1317](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1317)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1196](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1196)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:944](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L944)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:934](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L934)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:953](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L953)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1390](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1390)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:280](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L280)

Loads the record before or after the one of the dialog in its `navigationSource`, after its unsaved changes
are discarded, if it has any, see `leaveGuarded`.

#### Parameters

##### direction

1 for the record before it, 1 for the one after it.

`-1` | `1`

#### Returns

`void`

***

### onClose()

> **onClose**(`handler`, `opt?`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:280](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L280)

Attaches a dialog/modal/panel close event handler. See Dialog.close for more info.

#### Parameters

##### handler

(`result?`, `e?`) => `void`

##### opt?

###### before?

`boolean`

###### oneOff?

`boolean`

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`onClose`](BaseDialog.md#onclose)

***

### onDeleteSuccess()

> `protected` **onDeleteSuccess**(`response`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:723](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L723)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1129)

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

### onDialogOpen()

> `protected` **onDialogOpen**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:272](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L272)

Hook invoked when the dialog opens; focuses the first input and arranges layout.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`onDialogOpen`](BaseDialog.md#ondialogopen)

***

### onLoadingData()

> `protected` **onLoadingData**(`data`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1251](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1251)

Hook invoked when data starts loading.

#### Parameters

##### data

[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`TItem`\>

The retrieve response data.

#### Returns

`void`

***

### onOpen()

> **onOpen**(`handler`, `opt?`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:285](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L285)

Attaches a dialog/modal/panel open event handler. See Dialog.open for more info.

#### Parameters

##### handler

(`e?`) => `void`

##### opt?

###### before?

`boolean`

###### oneOff?

`boolean`

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`onOpen`](BaseDialog.md#onopen)

***

### onSaveSuccess()

> `protected` **onSaveSuccess**(`response`, `initiator?`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1578](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1578)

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

### placeButtons()

> `protected` **placeButtons**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:348](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L348)

Puts the buttons whose `placement` is `footer` into the footer of the dialog, and the toolbar into its title
bar if [useButtonPlacement](#usebuttonplacement) tells so. It is called once, when the dialog is created, as a modal or a panel.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`placeButtons`](BaseDialog.md#placebuttons)

***

### placeSidePane()

> `protected` **placeSidePane**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:387](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L387)

Puts the pane [getSidePane](#getsidepane) returns into the body of the dialog, after its form, and marks the body with
`s-has-side-pane`. Its content is in `div.s-dialog-side-pane-content`. The themes lay them out side by side.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`placeSidePane`](BaseDialog.md#placesidepane)

***

### propertyItemsReady()

> `protected` **propertyItemsReady**(`itemsData`): `void` \| `PromiseLike`\<`void`\>

Defined in: [src/ui/dialogs/entitydialog.tsx:464](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L464)

Called once property items are available; initializes the property grid and localizer.

#### Parameters

##### itemsData

[`PropertyItemsData`](../interfaces/PropertyItemsData.md)

Property items data.

#### Returns

`void` \| `PromiseLike`\<`void`\>

***

### raiseAfterInit()

> `protected` **raiseAfterInit**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:254](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L254)

Raises [onAfterInit](BaseDialog.md#onafterinit-1) of the class and of the dialog, once. A dialog that raises it itself, e.g. PropertyDialog, calls
it when its initialization ends; others may call it at the end of their constructor, else it is called when the
dialog is opened first.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`raiseAfterInit`](BaseDialog.md#raiseafterinit)

***

### reloadById()

> `protected` **reloadById**(): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1287](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1287)

Reloads the current entity by id.

#### Returns

`void`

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

[`BaseDialog`](BaseDialog.md).[`render`](BaseDialog.md#render)

***

### renderContents()

> `protected` **renderContents**(): `any`

Defined in: [src/ui/dialogs/entitydialog.tsx:2225](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2225)

Renders the dialog contents with toolbar, form, and property grid.

#### Returns

`any`

The rendered content.

#### Overrides

[`BaseDialog`](BaseDialog.md).[`renderContents`](BaseDialog.md#rendercontents)

***

### resetUnsavedChanges()

> `protected` **resetUnsavedChanges**(): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1014](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1014)

Takes what the dialog would save now as its saved state, so it has no unsaved changes until it is edited
again. It is called when a record is loaded; call it after changing the form in code, e.g. after a value is
saved by a service of its own and put into the form.

#### Returns

`void`

***

### resetValidation()

> `protected` **resetValidation**(): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:422](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L422)

Resets all validation state.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`resetValidation`](BaseDialog.md#resetvalidation)

***

### retrieveLocalizations()

> `protected` **retrieveLocalizations**(): `Promise`\<`Record`\<`string`, `Partial`\<`TItem`\>\>\>

Defined in: [src/ui/dialogs/entitydialog.tsx:1327](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1327)

Retrieves existing localizations for the current entity.

#### Returns

`Promise`\<`Record`\<`string`, `Partial`\<`TItem`\>\>\>

A promise resolving to the localizations keyed by language.

***

### save()

> `protected` **save**(`callback?`, `initiator?`): `false` \| `PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:1606](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1606)

Validates and saves the entity.

#### Parameters

##### callback?

(`response`) => `void`

Optional callback invoked on success.

##### initiator?

[`SaveInitiator`](../type-aliases/SaveInitiator.md)

How the save was initiated.

#### Returns

`false` \| `PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

A promise resolving to the save response, or false when validation fails.

***

### save\_submitHandler()

> `protected` **save\_submitHandler**(`callback`, `initiator`): `PromiseLike`\<[`SaveResponse`](../interfaces/SaveResponse.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:1588](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1588)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:1619](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1619)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:2114](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2114)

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

### setSubtitle()

> **setSubtitle**(`value`): `void`

Defined in: [src/ui/dialogs/basedialog.tsx:502](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L502)

Sets a short subtitle under the title of the dialog, e.g. whose record it is, see `Dialog.subtitle`.

#### Parameters

##### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

The subtitle, or null or an empty string to remove it.

#### Returns

`void`

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`setSubtitle`](BaseDialog.md#setsubtitle)

***

### showSaveSuccessMessage()

> `protected` **showSaveSuccessMessage**(`response`, `initiator?`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:1648](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1648)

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

[`BaseDialog`](BaseDialog.md).[`syncOrAsyncThen`](BaseDialog.md#syncorasyncthen)

***

### undelete()

> `protected` **undelete**(`callback?`): `void` \| `PromiseLike`\<[`UndeleteResponse`](../interfaces/UndeleteResponse.md)\>

Defined in: [src/ui/dialogs/entitydialog.tsx:2085](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2085)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:2068](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2068)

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

Defined in: [src/ui/dialogs/entitydialog.tsx:2021](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2021)

Updates the interface to reflect the current mode and permissions.

#### Returns

`void`

***

### updateTitle()

> `protected` **updateTitle**(): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:593](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L593)

Updates the dialog title from the entity.

#### Returns

`void`

***

### useAsync()

> `protected` **useAsync**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:511](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L511)

#### Returns

`boolean`

***

### useButtonPlacement()

> `protected` **useButtonPlacement**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:1664](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1664)

Whether the dialog places its buttons in its footer and title bar, see
`EntityDialog.defaultOptions.buttonPlacement`, which a dialog can override for itself.

#### Returns

`boolean`

#### Overrides

[`BaseDialog`](BaseDialog.md).[`useButtonPlacement`](BaseDialog.md#usebuttonplacement)

***

### useIdPrefix()

> `protected` **useIdPrefix**(): [`IdPrefixType`](../type-aliases/IdPrefixType.md)

Defined in: [src/ui/widgets/widget.ts:525](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widget.ts#L525)

Returns an id prefix helper for resolving child element ids.

#### Returns

[`IdPrefixType`](../type-aliases/IdPrefixType.md)

An [IdPrefixType](../type-aliases/IdPrefixType.md) proxy for this widget's id prefix.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`useIdPrefix`](BaseDialog.md#useidprefix)

***

### useRecordNavigation()

> `protected` **useRecordNavigation**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:253](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L253)

Whether the dialog has previous and next record buttons while it has a `navigationSource`, which is by
`EntityDialog.defaultOptions.recordNavigation`, true by default; a dialog can override it for itself.

#### Returns

`boolean`

***

### useSaveSplitButton()

> `protected` **useSaveSplitButton**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:1656](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1656)

Whether the save and apply changes buttons are one split button, see
`EntityDialog.defaultOptions.saveSplitButton`, which a dialog can override for itself.

#### Returns

`boolean`

***

### useUnsavedChangesGuard()

> `protected` **useUnsavedChangesGuard**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:986](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L986)

Whether the dialog keeps its record from being left with unsaved changes, see
`EntityDialog.defaultOptions.unsavedChangesGuard`, which a dialog can override for itself.

#### Returns

`boolean`

***

### useViewMode()

> `protected` **useViewMode**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:2217](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L2217)

Whether view mode is enabled for this dialog.

#### Returns

`boolean`

True when view mode is used.

***

### validateBeforeSave()

> `protected` **validateBeforeSave**(): `boolean`

Defined in: [src/ui/dialogs/entitydialog.tsx:1485](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L1485)

Validates the form before saving.

#### Returns

`boolean`

True when the form is valid.

***

### validateForm()

> `protected` **validateForm**(): `boolean`

Defined in: [src/ui/dialogs/basedialog.tsx:430](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L430)

Validates the form.

#### Returns

`boolean`

True when the form is valid.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`validateForm`](BaseDialog.md#validateform)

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

[`BaseDialog`](BaseDialog.md).[`create`](BaseDialog.md#create)

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLDivElement`

Defined in: [src/ui/dialogs/basedialog.tsx:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx#L22)

Creates the default DOM element for a widget.

#### Returns

`HTMLDivElement`

A new `div` element.

#### Inherited from

[`BaseDialog`](BaseDialog.md).[`createDefaultElement`](BaseDialog.md#createdefaultelement)

***

### enableUnsavedChangesGuard()

> `static` **enableUnsavedChangesGuard**(`handler?`): `void`

Defined in: [src/ui/dialogs/entitydialog.tsx:200](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitydialog.tsx#L200)

Turns the guard of the unsaved changes on for the entity dialogs, see
`EntityDialog.defaultOptions.unsavedChangesGuard`. A handler can leave a dialog out by setting `cancel`, e.g.
by its type; a dialog class can do so itself by overriding `useUnsavedChangesGuard`.

#### Parameters

##### handler?

(`args`) => `void`

Called once for each dialog that is created.

#### Returns

`void`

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

[`BaseDialog`](BaseDialog.md).[`getWidgetName`](BaseDialog.md#getwidgetname)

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

[`BaseDialog`](BaseDialog.md).[`isDeferredInit`](BaseDialog.md#isdeferredinit)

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

[`BaseDialog`](BaseDialog.md).[`registerClass`](BaseDialog.md#registerclass)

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

[`BaseDialog`](BaseDialog.md).[`registerEditor`](BaseDialog.md#registereditor)
