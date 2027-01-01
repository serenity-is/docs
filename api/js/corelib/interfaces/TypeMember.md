[@serenity-is/corelib](../README.md) / TypeMember

# Interface: TypeMember

Defined in: [src/compat/system-compat.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/system-compat.ts)

Describes a single type member collected via the legacy [addTypeMember](../functions/addTypeMember.md) / option-decorator mechanism.
Preserved for backward compatibility; prefer Symbol.metadata / `Symbol.typeInfo` where possible.

## Properties

### attr?

> `optional` **attr**: `any`[]

Optional attribute/metadata objects attached to the member.

***

### getter?

> `optional` **getter**: `string`

Optional getter method name for property members.

***

### kind

> **kind**: [`TypeMemberKind`](../enumerations/TypeMemberKind.md)

Bitmask indicating the member kind (field vs. property).

***

### name

> **name**: `string`

Member name (field or property name).

***

### setter?

> `optional` **setter**: `string`

Optional setter method name for property members.
