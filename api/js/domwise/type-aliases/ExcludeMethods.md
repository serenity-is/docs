[@serenity-is/domwise](../README.md) / ExcludeMethods

# Type Alias: ExcludeMethods\<T\>

> **ExcludeMethods**\<`T`\> = `Pick`\<`T`, \{ \[`K` in keyof `T`\]: `T`\[`K`\] *extends* `Function` ? `never` : `K` \}\[keyof `T`\]\>

Defined in: [types/style-attributes.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/types/style-attributes.d.ts)

## Type Parameters

### T

`T`
