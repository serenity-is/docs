[@serenity-is/corelib](../README.md) / IDialog

# Abstract Class: IDialog

Defined in: [src/interfaces/idialog.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/idialog.ts)

Type token for dialog widgets. Implemented by dialogs that can be opened as modal or panel.

## Constructors

### Constructor

> **new IDialog**(): `IDialog`

#### Returns

`IDialog`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### dialogOpen()

> **dialogOpen**(`asPanel?`): `void`

Opens the dialog.

#### Parameters

##### asPanel?

`boolean`

When true, opens as an in-page panel instead of a modal dialog.

#### Returns

`void`
