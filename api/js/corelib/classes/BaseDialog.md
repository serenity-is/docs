[@serenity-is/corelib](../README.md) / BaseDialog

# Class: BaseDialog\<P\>

Defined in: [src/ui/dialogs/basedialog.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/basedialog.tsx)

Base class for dialog widgets, providing dialog/modal/panel behavior,
validation, tabs, and toolbar integration.

## Extends

- [`Widget`](Widget.md)\<`P`\>

## Extended by

- [`ColumnPickerDialog`](ColumnPickerDialog.md)
- [`EntityDialog`](EntityDialog.md)
- [`FilterDialog`](FilterDialog.md)
- [`PropertyDialog`](PropertyDialog.md)

## Type Parameters

### P

`P`

Widget props type.

## Constructors

### Constructor

> **new BaseDialog**\<`P`\>(`props?`): `BaseDialog`\<`P`\>

Creates a base dialog widget.

#### Parameters

##### props?

[`WidgetProps`](../type-aliases/WidgetProps.md)\<`P`\>

Widget props forwarded to the base widget.

#### Returns

`BaseDialog`\<`P`\>

#### Overrides

[`Widget`](Widget.md).[`constructor`](Widget.md#constructor)

## Properties

### autoDisposeWindow

> `protected` **autoDisposeWindow**: `boolean`

Whether the options of the dialog ask for its window to be disposed when it is closed.

***

### dialog

> `protected` **dialog**: [`Dialog`](Dialog.md)

***

### footerTools

> `protected` **footerTools**: `HTMLElement`

The buttons of the toolbar whose `placement` is `footer`, which go into the footer of the dialog.

***

### onAfterInit

> `readonly` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DialogEvent`](../interfaces/DialogEvent.md)\>

Raised after this dialog is initialized.

***

### sidePane

> `protected` **sidePane**: `HTMLElement`

The pane beside the form, `aside.s-dialog-side-pane`, if [getSidePane](#getsidepane) returned one.

***

### tabs

> `protected` **tabs**: [`Fluent`](../interfaces/Fluent.md)\<`HTMLElement`\>

***

### toolbar

> `protected` **toolbar**: [`Toolbar`](Toolbar.md)

***

### validator

> `protected` **validator**: `any`

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`Widget`](Widget.md).[`[Symbol.typeInfo]`](Widget.md#symboltypeinfo)

***

### onAfterInit

> `readonly` `static` **onAfterInit**: [`PubSub`](PubSub.md)\<[`DialogEvent`](../interfaces/DialogEvent.md)\>

Static event raised after any dialog is initialized, e.g. when the form, the tabs and the toolbar of an entity
dialog are there, for a feature that adds a tab or a button to some dialogs, e.g. a help or an assistant.

## Accessors

### dialogTitle

#### Get Signature

> **get** **dialogTitle**(): `string`

Returns the current dialog title.

##### Returns

`string`

The dialog title.

#### Set Signature

> **set** **dialogTitle**(`value`): `void`

Sets the dialog title: a text, or an element or fragment, e.g. a text with a badge after it, whose text is
what the getter returns.

##### Parameters

###### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

## Methods

### addCssClass()

> `protected` **addCssClass**(): `void`

Hook for subclasses to add CSS classes; the class goes to the dialog/modal/panel element.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`addCssClass`](Widget.md#addcssclass)

***

### arrange()

> **arrange**(): `void`

Triggers layout on all elements that require it.

#### Returns

`void`

***

### deferredInit()

> `protected` **deferredInit**(): `void` \| `PromiseLike`\<`void`\>

Initializes a dialog that defers its initialization (see [Widget.isDeferredInit](Widget.md#isdeferredinit)): its contents, and then what
the constructor does for the others.

#### Returns

`void` \| `PromiseLike`\<`void`\>

#### Overrides

[`Widget`](Widget.md).[`deferredInit`](Widget.md#deferredinit)

***

### destroy()

> **destroy**(): `void`

Cleans up tabs, toolbar, validator, and dialog resources.

#### Returns

`void`

#### Overrides

[`Widget`](Widget.md).[`destroy`](Widget.md#destroy)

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

***

### dialogOpen()

> **dialogOpen**(`asPanel?`): `void`

Opens the dialog, optionally as a panel.

#### Parameters

##### asPanel?

`boolean`

When true, opens as a panel instead of a modal dialog.

#### Returns

`void`

***

### getDialogButtons()

> `protected` **getDialogButtons**(): [`DialogButton`](../interfaces/DialogButton.md)[]

Returns the dialog buttons for this dialog.

#### Returns

[`DialogButton`](../interfaces/DialogButton.md)[]

Dialog button definitions.

***

### getDialogOptions()

> `protected` **getDialogOptions**(): [`DialogOptions`](../interfaces/DialogOptions.md)

Returns the options used to create the underlying dialog.

#### Returns

[`DialogOptions`](../interfaces/DialogOptions.md)

Dialog options.

***

### getInitialDialogTitle()

> `protected` **getInitialDialogTitle**(): `string`

Returns the initial dialog title.

#### Returns

`string`

The initial title text.

***

### getPreferPanel()

> `protected` **getPreferPanel**(): `boolean` \| `undefined`

Whether the dialog opens as a panel when the one that opens it doesn't tell, see `dialogOpen`. It is the value of
the `PanelAttribute` of the class by default.

#### Returns

`boolean` \| `undefined`

True for a panel, false for a modal dialog, undefined to leave it to the dialog provider.

***

### getSidePane()

> `protected` **getSidePane**(): `Exclude`\<[`RenderableContent`](../type-aliases/RenderableContent.md), `string`\> \| `null`

Returns the content of a pane that is shown beside the form of the dialog, e.g. a summary of the record that
stays in view while its tabs are switched; null, the default, for a dialog without one. It is called once, when
the dialog is created, so a pane whose content changes returns an element and updates what is in it.

#### Returns

`Exclude`\<[`RenderableContent`](../type-aliases/RenderableContent.md), `string`\> \| `null`

***

### getToolbarButtons()

> `protected` **getToolbarButtons**(): [`ToolButton`](../interfaces/ToolButton.md)[]

Returns the toolbar buttons for this dialog.

#### Returns

[`ToolButton`](../interfaces/ToolButton.md)[]

Tool button definitions.

***

### getValidatorOptions()

> `protected` **getValidatorOptions**(): `any`

Returns the validator options for the form.

#### Returns

`any`

Validator options.

***

### handleResponsive()

> `protected` **handleResponsive**(): `void`

Handles responsive layout for the dialog.

#### Returns

`void`

***

### initDialog()

> `protected` **initDialog**(): `void`

Initializes the underlying dialog element.

#### Returns

`void`

***

### initTabs()

> `protected` **initTabs**(): `void`

Initializes the tabs from the Tabs element.

#### Returns

`void`

***

### initToolbar()

> `protected` **initToolbar**(): `void`

Initializes the toolbar from the Toolbar element.

#### Returns

`void`

***

### initUIDialog()

> `protected` **initUIDialog**(): `void`

Initializes jQuery UI dialog-specific behavior.

#### Returns

`void`

***

### initValidator()

> `protected` **initValidator**(): `void`

Initializes the form validator.

#### Returns

`void`

***

### isStaticPanel()

> `protected` **isStaticPanel**(): `boolean`

Whether the dialog renders as a static panel.

#### Returns

`boolean`

True when static.

***

### onClose()

> **onClose**(`handler`, `opt?`): `void`

Attaches a dialog/modal/panel close event handler. See Dialog.close for more info.

#### Parameters

##### handler

(`result?`, `e?`) => `void`

##### opt?

`object`

###### before?

`boolean`

###### oneOff?

`boolean`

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

***

### onDialogOpen()

> `protected` **onDialogOpen**(): `void`

Hook invoked when the dialog opens; focuses the first input and arranges layout.

#### Returns

`void`

***

### onOpen()

> **onOpen**(`handler`, `opt?`): `void`

Attaches a dialog/modal/panel open event handler. See Dialog.open for more info.

#### Parameters

##### handler

(`e?`) => `void`

##### opt?

`object`

###### before?

`boolean`

###### oneOff?

`boolean`

#### Returns

`void`

***

### placeButtons()

> `protected` **placeButtons**(): `void`

Puts the buttons whose `placement` is `footer` into the footer of the dialog, and the toolbar into its title
bar if [useButtonPlacement](#usebuttonplacement) tells so. It is called once, when the dialog is created, as a modal or a panel.

#### Returns

`void`

***

### placeSidePane()

> `protected` **placeSidePane**(): `void`

Puts the pane [getSidePane](#getsidepane) returns into the body of the dialog, after its form, and marks the body with
`s-has-side-pane`. Its content is in `div.s-dialog-side-pane-content`. The themes lay them out side by side.

#### Returns

`void`

***

### raiseAfterInit()

> `protected` **raiseAfterInit**(): `void`

Raises [onAfterInit](#onafterinit) of the class and of the dialog, once. A dialog that raises it itself, e.g. PropertyDialog, calls
it when its initialization ends; others may call it at the end of their constructor, else it is called when the
dialog is opened first.

#### Returns

`void`

***

### resetValidation()

> `protected` **resetValidation**(): `void`

Resets all validation state.

#### Returns

`void`

***

### setSubtitle()

> **setSubtitle**(`value`): `void`

Sets a short subtitle under the title of the dialog, e.g. whose record it is, see `Dialog.subtitle`.

#### Parameters

##### value

[`RenderableContent`](../type-aliases/RenderableContent.md)

The subtitle, or null or an empty string to remove it.

#### Returns

`void`

***

### useButtonPlacement()

> `protected` **useButtonPlacement**(): `boolean`

Whether the dialog has its toolbar in its title bar, next to its title, instead of above its form, so that with
the buttons whose `placement` is `footer` it looks like a modal with a header and a footer, also as a panel.
It is false by default; an entity dialog tells it by `EntityDialog.defaultOptions.buttonPlacement`.

#### Returns

`boolean`

***

### validateForm()

> `protected` **validateForm**(): `boolean`

Validates the form.

#### Returns

`boolean`

True when the form is valid.

***

### createDefaultElement()

> `static` **createDefaultElement**(): `HTMLDivElement`

Creates the default DOM element for a widget.

#### Returns

`HTMLDivElement`

A new `div` element.

#### Overrides

[`Widget`](Widget.md).[`createDefaultElement`](Widget.md#createdefaultelement)

## Inherited Members

From [`Widget`](Widget.md): [`addValidationRule`](Widget.md#addvalidationrule), [`afterRender`](Widget.md#afterrender), [`byId`](Widget.md#byid), [`change`](Widget.md#change), [`changeSelect2`](Widget.md#changeselect2), [`domNode`](Widget.md#domnode), [`element`](Widget.md#element), [`findById`](Widget.md#findbyid), [`getCssClass`](Widget.md#getcssclass), [`getCustomAttribute`](Widget.md#getcustomattribute), [`getGridField`](Widget.md#getgridfield), [`idPrefix`](Widget.md#idprefix), [`init`](Widget.md#init), [`initAsync`](Widget.md#initasync), [`initialized`](Widget.md#initialized), [`initNow`](Widget.md#initnow), [`internalRenderContents`](Widget.md#internalrendercontents), [`legacyTemplateRender`](Widget.md#legacytemplaterender), [`options`](Widget.md#options), [`props`](Widget.md#props), [`render`](Widget.md#render), [`renderContents`](Widget.md#rendercontents), [`syncOrAsyncThen`](Widget.md#syncorasyncthen), [`uniqueName`](Widget.md#uniquename), [`useIdPrefix`](Widget.md#useidprefix), [`usesDeferredInit`](Widget.md#usesdeferredinit), [`create`](Widget.md#create), [`defaultDeferInit`](Widget.md#defaultdeferinit), [`getWidgetName`](Widget.md#getwidgetname), [`isComponent`](Widget.md#iscomponent), [`isDeferredInit`](Widget.md#isdeferredinit), [`registerClass`](Widget.md#registerclass), [`registerEditor`](Widget.md#registereditor)
