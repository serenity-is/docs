[@serenity-is/corelib](../README.md) / UploadInputOptions

# Interface: UploadInputOptions

Defined in: [src/ui/helpers/uploadhelper.tsx:326](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L326)

Options for creating an upload input.

## Properties

### allowMultiple?

> `optional` **allowMultiple**: `boolean`

Defined in: [src/ui/helpers/uploadhelper.tsx:346](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L346)

Whether multiple files may be selected.

***

### container?

> `optional` **container**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Defined in: [src/ui/helpers/uploadhelper.tsx:330](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L330)

The container element to add the input to.

***

### fileDone()?

> `optional` **fileDone**: (`p1`, `p2`, `p3`) => `void`

Defined in: [src/ui/helpers/uploadhelper.tsx:358](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L358)

Callback invoked when a file upload completes.

#### Parameters

##### p1

[`UploadResponse`](UploadResponse.md)

##### p2

`string`

##### p3

`any`

#### Returns

`void`

***

### inputName?

> `optional` **inputName**: `string`

Defined in: [src/ui/helpers/uploadhelper.tsx:342](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L342)

The name of the input element.

***

### progress?

> `optional` **progress**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Defined in: [src/ui/helpers/uploadhelper.tsx:338](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L338)

The progress element.

***

### uploadIntent?

> `optional` **uploadIntent**: `string`

Defined in: [src/ui/helpers/uploadhelper.tsx:350](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L350)

An optional upload intent appended to the upload URL.

***

### uploadUrl?

> `optional` **uploadUrl**: `string`

Defined in: [src/ui/helpers/uploadhelper.tsx:354](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L354)

The upload URL. Defaults to the temporary upload endpoint.

***

### zone?

> `optional` **zone**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Defined in: [src/ui/helpers/uploadhelper.tsx:334](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx#L334)

The drop zone element.
