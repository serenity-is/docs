[@serenity-is/corelib](../README.md) / BaseTypeRegistry

# Abstract Class: BaseTypeRegistry\<TType\>

Defined in: [src/types/basetyperegistry.ts:10](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L10)

Base class for type registries that manage registration and lookup of user-defined types.
Provides common functionality for finding types by key, lazy loading, and root namespace searching.

Subclasses should override [isMatchingType](#ismatchingtype) to define which types they handle,
and [loadError](#loaderror) to provide appropriate error messages.

## Type Parameters

### TType

`TType`

## Constructors

### Constructor

> **new BaseTypeRegistry**\<`TType`\>(`options`): `BaseTypeRegistry`\<`TType`\>

Defined in: [src/types/basetyperegistry.ts:22](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L22)

Creates a new type registry instance.

#### Parameters

##### options

Configuration options for the registry

###### defaultSuffix?

`string`

Default suffix to strip from type names

###### loadKind?

`string`

The kind of loading for lazy type loading

#### Returns

`BaseTypeRegistry`\<`TType`\>

## Properties

### defaultSuffix

> `protected` **defaultSuffix**: `string`

Defined in: [src/types/basetyperegistry.ts:14](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L14)

Default suffix to strip from type names (e.g., "Editor", "Dialog")

***

### loadKind

> `protected` **loadKind**: `string`

Defined in: [src/types/basetyperegistry.ts:12](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L12)

The kind of loading this registry performs for lazy loading

***

### registeredTypes

> `protected` **registeredTypes**: `object`

Defined in: [src/types/basetyperegistry.ts:16](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L16)

Cache of registered types indexed by their keys

#### Index Signature

\[`key`: `string`\]: `TType`

## Methods

### get()

> **get**(`key`): `TType`

Defined in: [src/types/basetyperegistry.ts:115](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L115)

Gets a type by key, throwing an error if not found.

#### Parameters

##### key

`string`

The key to look up

#### Returns

`TType`

The found type

#### Throws

When the type is not found

***

### getOrLoad()

> **getOrLoad**(`key`): `TType` \| `PromiseLike`\<`TType`\>

Defined in: [src/types/basetyperegistry.ts:129](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L129)

Gets a type by key, attempting lazy loading if not found.

#### Parameters

##### key

`string`

The key to look up

#### Returns

`TType` \| `PromiseLike`\<`TType`\>

The found type or a promise that resolves to it

#### Throws

When the type cannot be found or loaded

***

### getSecondaryTypeKey()

> `protected` **getSecondaryTypeKey**(`type`): `string`

Defined in: [src/types/basetyperegistry.ts:38](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L38)

Gets a secondary type key for the given type.
Only enums override this to provide legacy enum key support.

#### Parameters

##### type

`any`

The type to get a secondary key for

#### Returns

`string`

The secondary key, or undefined if none

***

### init()

> `protected` **init**(): `void`

Defined in: [src/types/basetyperegistry.ts:85](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L85)

Initializes the registry by scanning the global type registry
and building the local cache of matching types.

#### Returns

`void`

***

### isAvailable()

> **isAvailable**(`key`): `boolean`

Defined in: [src/types/basetyperegistry.ts:213](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L213)

Checks whether a type seems to be available, either as it is already registered or as `Config.lazyTypeLoader`
says it can load it, without loading it. A lazy type may still turn out to be of another kind once it is loaded.

#### Parameters

##### key

`string`

The key to look up

#### Returns

`boolean`

True if the type seems to be available

***

### isMatchingType()

> `protected` **isMatchingType**(`type`): `boolean`

Defined in: [src/types/basetyperegistry.ts:48](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L48)

Determines if the given type matches the criteria for this registry.
Subclasses should override this to define which types they handle.

#### Parameters

##### type

`any`

The type to check

#### Returns

`boolean`

True if the type matches this registry's criteria

***

### loadError()

> `abstract` `protected` **loadError**(`key`): `void`

Defined in: [src/types/basetyperegistry.ts:57](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L57)

Called when a type cannot be found or loaded.
Subclasses must implement this to provide appropriate error messages.

#### Parameters

##### key

`string`

The key that could not be found

#### Returns

`void`

***

### reset()

> **reset**(): `void`

Defined in: [src/types/basetyperegistry.ts:149](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L149)

Clears the registry cache, forcing re-initialization on next access.

#### Returns

`void`

***

### searchSystemTypes()

> `protected` **searchSystemTypes**(`key`): `TType`

Defined in: [src/types/basetyperegistry.ts:64](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L64)

Searches for a type in the global type registry and root namespaces.

#### Parameters

##### key

`string`

The key to search for

#### Returns

`TType`

The found type, or null if not found

***

### tryGet()

> **tryGet**(`key`): `TType`

Defined in: [src/types/basetyperegistry.ts:158](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L158)

Attempts to get a type by key without throwing errors.

#### Parameters

##### key

`string`

The key to look up

#### Returns

`TType`

The found type, or null if not found

***

### tryGetOrLoad()

> **tryGetOrLoad**(`key`): `TType` \| `PromiseLike`\<`TType`\>

Defined in: [src/types/basetyperegistry.ts:226](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/types/basetyperegistry.ts#L226)

Attempts to get a type by key, with lazy loading support.

#### Parameters

##### key

`string`

The key to look up

#### Returns

`TType` \| `PromiseLike`\<`TType`\>

The found type, a promise that resolves to it, or null if not found
