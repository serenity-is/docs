[@serenity-is/corelib](../README.md) / TypeMemberKind

# Enumeration: TypeMemberKind

Defined in: [src/compat/system-compat.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/system-compat.ts)

Bitmask discriminating type-member kinds stored in [TypeMember.kind](../interfaces/TypeMember.md#kind).
Values are powers of two so they can be combined and filtered with bitwise operators.

## Enumeration Members

### field

> **field**: `4`

A plain field member.

***

### property

> **property**: `16`

A property member (with optional getter/setter).
