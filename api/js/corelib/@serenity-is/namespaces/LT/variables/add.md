[@serenity-is/corelib](../../../../README.md) / [LT](../README.md) / add

# Variable: ~~add()~~

> `const` **add**: (`obj`, `pre?`) => `void` = `addLocalText`

Defined in: [src/base/localtext.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/localtext.ts)

Alias for [addLocalText](../../../../functions/addLocalText.md).

Adds one or more entries to the global localization table.

## Parameters

### obj

`string` \| `Record`\<`string`, `string` \| `Record`\<`string`, `any`\>\>

Either a single key (string) whose value is `pre`, or a nested object map where leaf string values are stored under dot-joined keys (recursively). Pass `null`/`undefined`/empty to no-op.

### pre?

`string`

Prefix prepended to each key, or the value when `obj` is a string. Defaults to `""` for object mode.

## Returns

`void`

## Deprecated

Use [addLocalText](../../../../functions/addLocalText.md) directly.

## Remarks

The table is stored on the global object under localTextTableSymbol and is shared across the application. Nested objects are flattened with `.` separators (e.g. `{ a: { b: "x" } }` with `pre="Ns."` registers `"Ns.a.b"`).
An empty key has the text of the parent itself (e.g. `{ a: { "": "y", b: "x" } }` registers `"a"` and `"a.b"`).

## Example

```ts
addLocalText({ "Db.Northwind.CustomerName": "Customer Name" });
addLocalText("Db.Northwind.CustomerName", "Customer Name");
addLocalText({ Customer: { Name: "Name" } }, "Db.Northwind.");
```
