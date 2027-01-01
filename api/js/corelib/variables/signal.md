[@serenity-is/corelib](../README.md) / signal

# Variable: signal

> `const` **signal**: \{ \<`T`\>(`value`, `options?`): [`Signal`](../interfaces/Signal.md)\<`T`\>; \<`T`\>(): [`Signal`](../interfaces/Signal.md)\<`T` \| `undefined`\>; \}

Defined in: [../domwise/dist/index.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/dist/index.d.ts)

Creates a new writable signal with an optional initial value.
Re-exported from `@preact/signals-core` with typed overloads.

## Example

```ts
const count = signal(0);
count.value++;
```

## Call Signature

> **signal**\<`T`\>(`value`, `options?`): [`Signal`](../interfaces/Signal.md)\<`T`\>

### Type Parameters

#### T

`T`

Type of the signal's value.

### Parameters

#### value

`T`

Optional initial value for the signal. When omitted the signal starts as `undefined`.

#### options?

[`SignalOptions`](../interfaces/SignalOptions.md)\<`T`\>

Optional signal options (`watched`, `unwatched`, `name`).

### Returns

[`Signal`](../interfaces/Signal.md)\<`T`\>

A writable `Signal<T>`.

## Call Signature

> **signal**\<`T`\>(): [`Signal`](../interfaces/Signal.md)\<`T` \| `undefined`\>

### Type Parameters

#### T

`T` = `undefined`

Type of the signal's value.

### Returns

[`Signal`](../interfaces/Signal.md)\<`T` \| `undefined`\>

A writable `Signal<T>`.
