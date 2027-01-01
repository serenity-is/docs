[@serenity-is/corelib](../README.md) / UploadInputOptions

# Interface: UploadInputOptions

Defined in: [src/ui/helpers/uploadhelper.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/uploadhelper.tsx)

Options for creating an upload input.

## Properties

### allowMultiple?

> `optional` **allowMultiple**: `boolean`

Whether multiple files may be selected.

***

### container?

> `optional` **container**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The container element to add the input to.

***

### fileDone()?

> `optional` **fileDone**: (`p1`, `p2`, `p3`) => `void`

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

The name of the input element.

***

### progress?

> `optional` **progress**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The progress element.

***

### uploadIntent?

> `optional` **uploadIntent**: `string`

An optional upload intent appended to the upload URL.

***

### uploadUrl?

> `optional` **uploadUrl**: `string`

The upload URL. Defaults to the temporary upload endpoint.

***

### zone?

> `optional` **zone**: `HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The drop zone element.
