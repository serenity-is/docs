[@serenity-is/corelib](../README.md) / IEditDialog

# Abstract Class: IEditDialog

Defined in: [src/interfaces/ieditdialog.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/interfaces/ieditdialog.ts)

Type token for dialogs that can load an entity by id or instance.

## Constructors

### Constructor

> **new IEditDialog**(): `IEditDialog`

#### Returns

`IEditDialog`

## Properties

### \[typeInfo\]

> `static` **\[typeInfo\]**: [`InterfaceTypeInfo`](../type-aliases/InterfaceTypeInfo.md)\<`"Serenity."`\>

## Methods

### load()

> **load**(`entityOrId`, `done`, `fail?`): `PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`any`\>\>

Loads an entity into the dialog.

#### Parameters

##### entityOrId

`any`

Entity instance or primary key value.

##### done

() => `void`

Callback invoked after successful load.

##### fail?

(`p1`) => `void`

Optional callback invoked on failure.

#### Returns

`PromiseLike`\<[`RetrieveResponse`](../interfaces/RetrieveResponse.md)\<`any`\>\>

Promise-like for the retrieve response.
