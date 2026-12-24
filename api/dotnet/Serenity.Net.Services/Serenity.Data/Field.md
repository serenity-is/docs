# Field class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Base Field class.

```csharp
public abstract class Field : IFieldWithJoinInfo
```

## Public Members

| name | description |
| --- | --- |
| [AutoTextKey](Field/AutoTextKey.md) { get; } | Gets the automatic text key. |
| [Caption](Field/Caption.md) { get; set; } | Gets or sets the caption. |
| [ColumnAlias](Field/ColumnAlias.md) { get; } | Gets the column alias. Can be equal to the property name or the name. |
| [Comparer](Field/Comparer.md) { get; } | Gets the comparer used by [`IndexCompare`](./Field/IndexCompare.md) when no comparer is passed explicitly. Set the protected `comparer` field during field initialization to configure it. |
| [Criteria](Field/Criteria.md) { get; } | Gets the criteria object wrapping this field, it is cached for reuse. |
| [CustomAttributes](Field/CustomAttributes.md) { get; set; } | Gets or sets the custom attributes. |
| [DefaultValue](Field/DefaultValue.md) { get; set; } | Gets or sets the default value. |
| [Expression](Field/Expression.md) { get; set; } | Gets or sets the expression (can be equal to the name if there is no expression). |
| [Fields](Field/Fields.md) { get; } | Gets the fields. |
| [Flags](Field/Flags.md) { get; set; } | Gets or sets the flags. |
| [ForeignField](Field/ForeignField.md) { get; set; } | Gets or sets the foreign field. |
| [ForeignJoinAlias](Field/ForeignJoinAlias.md) { get; set; } | Gets or sets the foreign join alias. |
| [ForeignTable](Field/ForeignTable.md) { get; set; } | Gets or sets the foreign table. |
| [Index](Field/Index.md) { get; } | Gets the index. |
| [InsertPermission](Field/InsertPermission.md) { get; set; } | Gets or sets the insert permission. |
| [IsLookup](Field/IsLookup.md) { get; } | Gets if this field is one with a LookupInclude attribute or an ID or Name field. |
| [IsReadPermissionInherited](Field/IsReadPermissionInherited.md) { get; } | Gets whether [`ReadPermission`](./Field/ReadPermission.md) is only the one of the source of a joined field, see [`OriginAttribute`](../Serenity.Data.Mapping/OriginAttribute.md), as neither the field nor its row has one for it. Unlike a permission of its own, it doesn't open the field to a user who only has the lookup permission of the row. |
| [Join](Field/Join.md) { get; } | Gets the join. |
| [JoinAlias](Field/JoinAlias.md) { get; } | Gets the join alias. |
| [MinSelectLevel](Field/MinSelectLevel.md) { get; set; } | Gets or sets the minimum select level. |
| [Name](Field/Name.md) { get; } | Gets the column name. |
| [NaturalOrder](Field/NaturalOrder.md) { get; set; } | Gets or sets the natural order. |
| [Origin](Field/Origin.md) { get; } | Gets the origin. |
| [PropertyName](Field/PropertyName.md) { get; set; } | Gets or sets the name of the property. |
| [PublicName](Field/PublicName.md) { get; } | Gets the public name which is property name or name of the field. |
| [ReadPermission](Field/ReadPermission.md) { get; set; } | Gets or sets the read permission. |
| [ReferencedAliases](Field/ReferencedAliases.md) { get; set; } | Gets or sets the referenced aliases. |
| [Scale](Field/Scale.md) { get; set; } | Gets or sets the scale. |
| [Size](Field/Size.md) { get; set; } | Gets the size. |
| [TextualField](Field/TextualField.md) { get; set; } | Gets or sets the textual field. |
| [Type](Field/Type.md) { get; } | Gets the type. |
| [UpdatePermission](Field/UpdatePermission.md) { get; set; } | Gets or sets the update permission. |
| abstract [ValueType](Field/ValueType.md) { get; } | Gets the type of the value. |
| [AsInvariant](Field/AsInvariant.md)(…) | Sets the value of this field in specified row as object using ConvertValue with InvariantCulture. |
| [AsObject](Field/AsObject.md)(…) | Gets the value of this row as an object. |
| abstract [AsObject](Field/AsObject.md)(…) | Sets the value of this field in specified row as object. |
| abstract [AsObjectNoCheck](Field/AsObjectNoCheck.md)(…) | Gets the value of this field in specified row as object, skipping check for assignment even if TrackWithChecks is true. Use at your own risk! |
| virtual [AsSqlValue](Field/AsSqlValue.md)(…) | Gets the value of this row as an SQL value. |
| [Contains](Field/Contains.md)(…) | Creates a new "the Field CONTAINS mask" criteria. |
| abstract [ConvertValue](Field/ConvertValue.md)(…) | Converts the value. |
| abstract [Copy](Field/Copy.md)(…) | Copies the specified source. |
| [CopyNoAssignment](Field/CopyNoAssignment.md)(…) | Copies the field value without marking the target as assigned. |
| [EndsWith](Field/EndsWith.md)(…) | Creates a new "the Field ENDS WITH mask" criteria. |
| override [Equals](Field/Equals.md)(…) | Determines whether the specified Object, is equal to this instance. |
| abstract [GetFromReader](Field/GetFromReader.md)(…) | Gets field value from a data reader. |
| override [GetHashCode](Field/GetHashCode.md)() | Returns a hash code for this instance. |
| [GetTitle](Field/GetTitle.md)(…) | Gets the title. |
| [In&lt;T&gt;](Field/In.md)(…) | Creates a new "the Field IN (values...)" criteria. |
| abstract [IndexCompare](Field/IndexCompare.md)(…) | Compares the field values for two rows for an ascending index sort using the specified comparer, falling back to [`Comparer`](./Field/Comparer.md) when it is null. |
| [IsNotNull](Field/IsNotNull.md)() | Creates a new "the Field IS NOT NULL" criteria. |
| [IsNull](Field/IsNull.md)() | Creates a new "the Field IS NULL" criteria. |
| [IsNull](Field/IsNull.md)(…) | Determines whether the specified row is null. This method checks for assignment if TrackWithChecks is true and may throw an exception if the field is unassigned. Use IsNullNoCheck to skip that check. |
| abstract [IsNullNoCheck](Field/IsNullNoCheck.md)(…) | Gets if the field value is null without checking for assignment. |
| [Like](Field/Like.md)(…) | Creates a new "the Field LIKE mask" criteria. |
| [LikeEscaped](Field/LikeEscaped.md)(…) | Creates a new "the Field LIKE mask ESCAPE 'x'" criteria. The mask must already be escaped (see [`EscapeLikeWildcards`](./Criteria/EscapeLikeWildcards.md)). |
| [NotContains](Field/NotContains.md)(…) | Creates a new "the Field NOT CONTAINS mask" criteria. |
| [NotIn&lt;T&gt;](Field/NotIn.md)(…) | Creates a new "the Field NOT IN (values...)" criteria. |
| [NotLike](Field/NotLike.md)(…) | Creates a new "the Field NOT LIKE mask" criteria. |
| [NotLikeEscaped](Field/NotLikeEscaped.md)(…) | Creates a new "the Field NOT LIKE mask ESCAPE 'x'" criteria. The mask must already be escaped (see [`EscapeLikeWildcards`](./Criteria/EscapeLikeWildcards.md)). |
| [StartsWith](Field/StartsWith.md)(…) | Creates a new "the Field STARTS WITH mask" criteria. |
| override [ToString](Field/ToString.md)() | Converts to string. |
| abstract [ValueFromJson](Field/ValueFromJson.md)(…) | Deserializes this field's value from JSON. (2 methods) |
| abstract [ValueToJson](Field/ValueToJson.md)(…) | Serializes this field's value to JSON. (2 methods) |
| [operator ==](Field/op_Equality.md) | Implements the operator ==. (11 operators) |
| [operator &gt;](Field/op_GreaterThan.md) | Implements the operator &gt;. (10 operators) |
| [operator &gt;=](Field/op_GreaterThanOrEqual.md) | Implements the operator &gt;=. (10 operators) |
| [operator !=](Field/op_Inequality.md) | Implements the operator !=. (11 operators) |
| [operator &lt;](Field/op_LessThan.md) | Implements the operator &lt;. (10 operators) |
| [operator &lt;=](Field/op_LessThanOrEqual.md) | Implements the operator &lt;=. (10 operators) |

## Protected Members

| name | description |
| --- | --- |
| [Field](Field/Field.md)(…) | Initializes a new instance of the [`Field`](./Field.md) class. |
| [comparer](Field/comparer.md) | The comparer used by [`IndexCompare`](./Field/IndexCompare.md) by default. |
| virtual [OnRowInitialization](Field/OnRowInitialization.md)() | Called when the row is initialized. |
| static [JsonUnexpectedToken](Field/JsonUnexpectedToken.md)(…) | Throws an exception for an unexpected JSON token when deserializing a row. |
| static [UnexpectedJsonToken](Field/UnexpectedJsonToken.md)(…) | Throws an exception for an unexpected JSON token when deserializing a row. |

## See Also

* interface [IFieldWithJoinInfo](./IFieldWithJoinInfo.md)
* **Source:** *[Field.CriteriaOperators.cs](https://github.com/serenity-is/Serenity/blob/489f72f785a9733fa81e465e1a3854209296a6c0/src/services/Entity/FieldTypes/Field.CriteriaOperators.cs)*