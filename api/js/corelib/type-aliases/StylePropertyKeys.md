[@serenity-is/corelib](../README.md) / StylePropertyKeys

# Type Alias: StylePropertyKeys

> **StylePropertyKeys** = \{ \[`K` in keyof `CSSStyleDeclaration`\]: `K` *extends* `string` ? `CSSStyleDeclaration`\[`K`\] *extends* `string` ? `K` : `never` : `never` \}\[keyof `CSSStyleDeclaration`\]

Defined in: [../domwise/dist/index.d.ts](https://github.com/serenity-is/serenity/blob/master/packages/domwise/dist/index.d.ts)

CSSStyleDeclaration contains methods, readonly properties and an index signature, which we all need to filter out.
