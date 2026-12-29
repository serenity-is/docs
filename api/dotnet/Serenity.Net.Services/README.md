# Serenity.Net.Services assembly

## Serenity namespace

| public type | description |
| --- | --- |
| static class [ArgumentChecks](./Serenity/ArgumentChecks.md) | Argument check helpers for validating that non-null values obtained from members (e.g. `request.Entity`) are not null, returning the value when it is not. Prefer ArgumentNullException static `ThrowIfNull` when checking an actual method parameter, as that keeps the parameter name recognized by CA2208 and null-state flow analysis. |
| static class [ArgumentExceptions](./Serenity/ArgumentExceptions.md) | This class contains methods for creating ArgumentException and subclasses while avoiding analyzer warnings regarding mismatched argument names. |
| enum [CaptureOperationType](./Serenity/CaptureOperationType.md) | Contains capture logging operation types |
| interface [ICriteria](./Serenity/ICriteria.md) | Shared criteria interface. |
| struct [OptionalValue&lt;T&gt;](./Serenity/OptionalValue-1.md) | An optional value returned by some methods like interceptors. It can be used to indicate that the result is optional and if default is returned, the operation should continue normally. |
| static class [PrefixHelper](./Serenity/PrefixHelper.md) | Contains static methods to determine prefix length for a list E.g. to find the prefix that all the columns of a table have |

## Serenity.ComponentModel namespace

| public type | description |
| --- | --- |
| class [AddBehaviorAttribute](./Serenity.ComponentModel/AddBehaviorAttribute.md) | Attaches an explicit behavior to a class or property. |

## Serenity.Data namespace

| public type | description |
| --- | --- |
| class [AIAssistantDataAttribute](./Serenity.Data/AIAssistantDataAttribute.md) | Lets the assistant read the records of the entity for the users who can read them, to answer their questions. The records come from the list handler of the row, with the permissions of the user. What only the endpoint of the row has, e.g. another permission on its action, does not apply, so don't add it to a row like that. |
| class [AIAssistantIncludeAttribute](./Serenity.Data/AIAssistantIncludeAttribute.md) | Lets the assistant read, filter, sort, group and sum by the property of a row that has an [`AIAssistantDataAttribute`](./Serenity.Data/AIAssistantDataAttribute.md). Its values are sent to the provider of the model, only for the users who have the permission to read them. The ID and the name of the record are always included, so they don't need it. This feature is only available in premium app. |
| class [Alias](./Serenity.Data/Alias.md) | Used to define aliases like (T0). |
| static class [AliasedFields](./Serenity.Data/AliasedFields.md) | Contains extension methods to create aliased fields. |
| static class [AliasExtensions](./Serenity.Data/AliasExtensions.md) | Contains extension methods for Alias objects. |
| abstract class [BaseCriteria](./Serenity.Data/BaseCriteria.md) | The base criteria object type, from which all criteria types derive. |
| abstract class [BaseCriteriaVisitor](./Serenity.Data/BaseCriteriaVisitor.md) | A visitor implementation for BaseCriteria object trees. |
| class [BinaryCriteria](./Serenity.Data/BinaryCriteria.md) | Binary criteria object, which has two operands and a operator. |
| class [BooleanField](./Serenity.Data/BooleanField.md) | Field with a boolean value. |
| static class [BracketLocator](./Serenity.Data/BracketLocator.md) | Contains helper methods for locating / replacing brackets in an SQL expression. |
| class [ByteArrayField](./Serenity.Data/ByteArrayField.md) | Field with a byte[] value. |
| class [CaptureLogAttribute](./Serenity.Data/CaptureLogAttribute.md) | Enables capture logging for a row type. |
| class [ComparerAttribute](./Serenity.Data/ComparerAttribute.md) | Specifies the comparer used to compare the values of a row's fields (for example, for change detection or dirty tracking). Can be applied to a row class to affect all of its fields, or to a single field property to override the row, connection or global setting. |
| static class [ComparerResolver](./Serenity.Data/ComparerResolver.md) | Parses comparer specifications like "Ordinal", "OrdinalIgnoreCase", "CurrentCulture", "CurrentCultureIgnoreCase", "tr-TR", "tr-TR:IgnoreCase" or "tr-TR:IgnoreCase:IgnoreAccents" into a StringComparer. |
| static class [ConnectionExtensions](./Serenity.Data/ConnectionExtensions.md) | Contains DB connection related extensions. |
| class [ConnectionKeyFallbackAttribute](./Serenity.Data/ConnectionKeyFallbackAttribute.md) | Declares a fallback connection key for a logical connection key. When a connection key is not present in configuration, the fallback connection key is used. |
| class [ConnectionStringEntry](./Serenity.Data/ConnectionStringEntry.md) | A connection string setting. |
| class [ConnectionStringInfo](./Serenity.Data/ConnectionStringInfo.md) | Contains a connection string, its key, and provider name. |
| class [ConnectionStringOptions](./Serenity.Data/ConnectionStringOptions.md) | Connection string options. |
| static class [ConnectionStringsExtensions](./Serenity.Data/ConnectionStringsExtensions.md) | Contains connection string extensions. |
| class [ConstantCriteria](./Serenity.Data/ConstantCriteria.md) | A constant criteria object, which only contains a value expression that would be converted to its string representation in SQL, not a parameterized value. |
| class [Criteria](./Serenity.Data/Criteria.md) | An object that is used to create criteria by employing the operator overloading features of the C# language, instead of using string based criteria. |
| class [CriteriaFieldExpressionReplacer](./Serenity.Data/CriteriaFieldExpressionReplacer.md) | Converts field names in a criteria to their corresponding SQL field expressions. |
| enum [CriteriaOperator](./Serenity.Data/CriteriaOperator.md) | Set of criteria operator types |
| class [CrossApply](./Serenity.Data/CrossApply.md) | CROSS APPLY type of join. |
| class [CustomClassField&lt;TValue&gt;](./Serenity.Data/CustomClassField-1.md) | Base class for custom fields with reference type values. |
| class [DataAuditLogAttribute](./Serenity.Data/DataAuditLogAttribute.md) | Indicates whether the entity is audit logged: with no argument or true, it is, and with false, it is not, e.g. a table of a log or a queue when the audit log logs all the entities but the ones that opt out. The configuration of the audit log can still include or exclude an entity whatever its attribute says. This feature is only available in premium app. |
| class [DatabaseAliasAttribute](./Serenity.Data/DatabaseAliasAttribute.md) | Determines database alias, used for unit test database contexts. |
| class [DatabaseCaretReferences](./Serenity.Data/DatabaseCaretReferences.md) | Helper class for replacing database caret references in format [^ConnectionKey] in SQL expressions. |
| static class [DataReaderExtensions](./Serenity.Data/DataReaderExtensions.md) | Extension methods for IDataReader objects. |
| record [DataTranslation](./Serenity.Data/DataTranslation.md) | A translation of a field of a record in [`DataTranslationTable`](./Serenity.Data/DataTranslationTable.md). |
| record [DataTranslationAudit](./Serenity.Data/DataTranslationAudit.md) | Who changes a translation in [`DataTranslationTable`](./Serenity.Data/DataTranslationTable.md) and when. |
| enum [DataTranslationIdKind](./Serenity.Data/DataTranslationIdKind.md) | The kind of the ID of a row whose translations are in the shared table, which decides the column of [`DataTranslationTable`](./Serenity.Data/DataTranslationTable.md) its ID is kept in. |
| static class [DataTranslationLanguages](./Serenity.Data/DataTranslationLanguages.md) | Gives the languages the translations of [`DataTranslationTable`](./Serenity.Data/DataTranslationTable.md) are looked up in: a language, then its fallback languages, e.g. "de-DE" and then "de", without the invariant language. |
| static class [DataTranslationStore](./Serenity.Data/DataTranslationStore.md) | Reads and writes the translations of the records of rows with a [`SharedLocalizationAttribute`](./Serenity.Data/SharedLocalizationAttribute.md) in [`DataTranslationTable`](./Serenity.Data/DataTranslationTable.md), on the connection of their database. |
| static class [DataTranslationTable](./Serenity.Data/DataTranslationTable.md) | The names of the shared table that keeps the translations of the rows with a [`SharedLocalizationAttribute`](./Serenity.Data/SharedLocalizationAttribute.md), one row per record, field and language, in the database of those rows. |
| class [DateOnlyField](./Serenity.Data/DateOnlyField.md) | Field with a DateOnly value. |
| enum [DateParts](./Serenity.Data/DateParts.md) | DateParts type. |
| class [DateTimeField](./Serenity.Data/DateTimeField.md) | Field with a DateTime value. |
| class [DateTimeKindAttribute](./Serenity.Data/DateTimeKindAttribute.md) | Determines Time kind for a DateTime field. |
| class [DateTimeOffsetField](./Serenity.Data/DateTimeOffsetField.md) | Field with a DateTimeOffset value. |
| class [DecimalField](./Serenity.Data/DecimalField.md) | Field with a Decimal value. |
| class [DefaultConnectionStrings](./Serenity.Data/DefaultConnectionStrings.md) | The default connection string source. |
| class [DefaultRowFieldsProvider](./Serenity.Data/DefaultRowFieldsProvider.md) | Default row fields instance provider, that resolves row fields instances using ActivatorUtilities.CreateInstance through a IServiceProvider. |
| class [DefaultRowTypeRegistry](./Serenity.Data/DefaultRowTypeRegistry.md) | Default row type registry |
| class [DefaultSensitiveTableRegistry](./Serenity.Data/DefaultSensitiveTableRegistry.md) | The default [`ISensitiveTableRegistry`](./Serenity.Data/ISensitiveTableRegistry.md), with the tables of the rows with [`SensitiveTableAttribute`](./Serenity.Data/SensitiveTableAttribute.md) and the patterns of the [`SensitiveTablesAttribute`](./Serenity.Data/SensitiveTablesAttribute.md)s of the assemblies of the type source. A pattern without a schema matches the table in any schema, or in a database without schemas, case insensitively, as the schema may be the name of the user or the database, e.g. in Oracle. |
| class [DefaultSqlConnections](./Serenity.Data/DefaultSqlConnections.md) | The default connection factory. |
| class [DefaultSqlDialectMapper](./Serenity.Data/DefaultSqlDialectMapper.md) | Default implementation of [`ISqlDialectMapper`](./Serenity.Data/ISqlDialectMapper.md) that maps well-known provider names and dialect type names to their corresponding [`ISqlDialect`](./Serenity.Data/ISqlDialect.md). |
| class [DeltaLister&lt;TItem&gt;](./Serenity.Data/DeltaLister-1.md) | Helper class to find differences between two lists for updating. |
| [Flags] enum [DeltaOptions](./Serenity.Data/DeltaOptions.md) | Delta options flags. |
| class [DialectExpressionSelector](./Serenity.Data/DialectExpressionSelector.md) | Selects field expressions based on dialect |
| static class [DisplayOrderHelper](./Serenity.Data/DisplayOrderHelper.md) | A static class with helper functions to update display orders of all records or groups of records in a table. |
| class [DoubleField](./Serenity.Data/DoubleField.md) | Field with a Double value. |
| class [EmitFieldTypeAttribute](./Serenity.Data/EmitFieldTypeAttribute.md) | Declares that the field generated for this template property should be of type specified. |
| class [EmitNameAttribute](./Serenity.Data/EmitNameAttribute.md) | Declares that the property generated for this template property should have the specified name, instead of the auto generated one. |
| static class [EntityConnectionExtensions](./Serenity.Data/EntityConnectionExtensions.md) | Contains extension methods to perform entity CRUD operations directly on connections. Please note that all these methods operate on a low level, and none of them call service behaviors or performs service validations. |
| static class [EntityFieldExtensions](./Serenity.Data/EntityFieldExtensions.md) | Contains static extension methods for Field objects. |
| class [EntityNotesAttribute](./Serenity.Data/EntityNotesAttribute.md) | Indicates whether the records of the entity have notes, a conversation of the users about a record, e.g. in the Notes tab of its dialog: with no argument or true, they have, and with false, they have not. The configuration of the notes can still include or exclude an entity whatever its attribute says. This feature is only available in premium app. |
| static class [EntityQueryExtensions](./Serenity.Data/EntityQueryExtensions.md) | Extensions for objects implementing the [`IFilterableQuery`](./Serenity.Data/IFilterableQuery.md) interface. |
| static class [EntitySettings](./Serenity.Data/EntitySettings.md) | Global settings for entities. |
| static class [EntitySqlHelper](./Serenity.Data/EntitySqlHelper.md) | Contains extension methods to query entities directly. |
| static class [EntitySqlQueryExtensions](./Serenity.Data/EntitySqlQueryExtensions.md) | Extensions for [`SqlQuery`](./Serenity.Data/SqlQuery.md) related to entities. |
| static class [EntitySqlQueryProjection](./Serenity.Data/EntitySqlQueryProjection.md) | Extensions for SQL query projections. |
| class [EnumField&lt;TEnum&gt;](./Serenity.Data/EnumField-1.md) | Field with an Enum value. |
| enum [ExpectedRows](./Serenity.Data/ExpectedRows.md) | Expected number of rows enumeration for SQL Update / Delete operations. This enumeration is used to avoid updating/deleting multiple records by mistake when one forgets to add a WHERE statement. |
| class [FallbackRowFieldsProvider](./Serenity.Data/FallbackRowFieldsProvider.md) | Fallback row fields provider for cases where a IServiceProvider is not available. |
| abstract class [Field](./Serenity.Data/Field.md) | Base Field class. |
| struct [FieldExpressionPair](./Serenity.Data/FieldExpressionPair.md) | A pair of a field name and its SQL value expression. |
| [Flags] enum [FieldFlags](./Serenity.Data/FieldFlags.md) | Flags that determine basic properties of a field |
| enum [FieldType](./Serenity.Data/FieldType.md) | Enumeration of field types. |
| static class [FilterableQueryExtensions](./Serenity.Data/FilterableQueryExtensions.md) | Extensions for objects implementing [`IFilterableQuery`](./Serenity.Data/IFilterableQuery.md). |
| class [FirebirdDialect](./Serenity.Data/FirebirdDialect.md) | SQL dialect for Firebird. |
| abstract class [FunctionCallCriteria](./Serenity.Data/FunctionCallCriteria.md) | Criteria object that identifies a function call. |
| static class [FunctionCallCriteriaFactory](./Serenity.Data/FunctionCallCriteriaFactory.md) | Resolves function-call nodes read from criteria JSON. |
| abstract class [GenericClassField&lt;TValue&gt;](./Serenity.Data/GenericClassField-1.md) | Base class for fields with reference type values. |
| abstract class [GenericValueField&lt;TValue&gt;](./Serenity.Data/GenericValueField-1.md) | Base class for fields with a value type value. |
| class [GlobalSearchAttribute](./Serenity.Data/GlobalSearchAttribute.md) | Lets the users find the records of the entity with the search box of the application, e.g. the one in the sidebar. The records are searched with the list handler of the row, by its quick search fields, for the users who have its read permission. Don't add it to a row whose endpoint has rules that its list handler doesn't have, e.g. another permission, as they don't apply to the search box. This feature is only available in premium app. |
| class [GuidField](./Serenity.Data/GuidField.md) | Field with a Guid value. |
| interface [IAlias](./Serenity.Data/IAlias.md) | Interface for table aliases. |
| interface [ICaptureLogHandler](./Serenity.Data/ICaptureLogHandler.md) | Capture logging handler abstraction |
| interface [ICaptureLogRow](./Serenity.Data/ICaptureLogRow.md) | Interface for capture logging row types |
| interface [IConcurrencyVersionRow](./Serenity.Data/IConcurrencyVersionRow.md) | Interface for rows that support optimistic concurrency via a version / rowversion field. |
| interface [IConnectionKeyFallbacks](./Serenity.Data/IConnectionKeyFallbacks.md) | Abstraction to access connection key fallbacks. |
| interface [IConnectionProfiler](./Serenity.Data/IConnectionProfiler.md) | An interface used to abstract profilers like Mini Profiler. |
| interface [IConnectionString](./Serenity.Data/IConnectionString.md) | Contains a connection string, its key and provider name. |
| interface [IConnectionStrings](./Serenity.Data/IConnectionStrings.md) | Abstraction to access connection strings along with dialect and provider information. |
| interface [IDeleteLogRow](./Serenity.Data/IDeleteLogRow.md) | Interface for rows that have DeleteUserId and DeleteDate fields. |
| interface [IDisplayNameRow](./Serenity.Data/IDisplayNameRow.md) | An interface to provide access to a display name field. |
| interface [IDisplayOrderRow](./Serenity.Data/IDisplayOrderRow.md) | Basic interface for rows that have a display order field and provides a default sorting order. |
| class [IdPropertyAttribute](./Serenity.Data/IdPropertyAttribute.md) | Determines that the attached property is the ID field of the table. |
| interface [IEditableRow](./Serenity.Data/IEditableRow.md) | Methods and properties of a row to support editing in desktop applications, grids, and similar scenarios. |
| interface [IEmailRow](./Serenity.Data/IEmailRow.md) | An interface that provides access to the email field. |
| interface [IEntity](./Serenity.Data/IEntity.md) | An interface for entities with a Table property. |
| interface [IEntityWithJoins](./Serenity.Data/IEntityWithJoins.md) | Interface for an entity with join information. |
| interface [IEnumTypeField](./Serenity.Data/IEnumTypeField.md) | Interface for fields with an enum type property. |
| interface [IField](./Serenity.Data/IField.md) | Field object abstraction for SQL query. |
| interface [IFieldWithJoinInfo](./Serenity.Data/IFieldWithJoinInfo.md) | Interface for a field with join and referenced join alias information. |
| interface [IFilterableQuery](./Serenity.Data/IFilterableQuery.md) | Interface for query classes (e.g. SqlSelect, SqlUpdate) having a where method to filter records. |
| interface [IGetExpressionByName](./Serenity.Data/IGetExpressionByName.md) | Interface for query classes (e.g. SqlQuery) that can return expression given column name. |
| interface [IHasActualConnection](./Serenity.Data/IHasActualConnection.md) | Interface for types that have an [`ActualConnection`](./Serenity.Data/IHasActualConnection/ActualConnection.md) property of type IDbConnection. |
| interface [IHasActualTransaction](./Serenity.Data/IHasActualTransaction.md) | Interface for types that have an [`ActualTransaction`](./Serenity.Data/IHasActualTransaction/ActualTransaction.md) property of type IDbTransaction. |
| interface [IHasCommandTimeout](./Serenity.Data/IHasCommandTimeout.md) | Interface for types that have a [`CommandTimeout`](./Serenity.Data/IHasCommandTimeout/CommandTimeout.md) property that determines the default command timeout for that connection. |
| interface [IHasConnectionStateChange](./Serenity.Data/IHasConnectionStateChange.md) | Interface for types that have a connection [`StateChange`](./Serenity.Data/IHasConnectionStateChange/StateChange.md) event (e.g. a connection). |
| interface [IHasCurrentTransaction](./Serenity.Data/IHasCurrentTransaction.md) | Interface for types that have a [`CurrentTransaction`](./Serenity.Data/IHasCurrentTransaction/CurrentTransaction.md) property of type IDbTransaction. |
| interface [IHasDialect](./Serenity.Data/IHasDialect.md) | Interface for types that have a [`Dialect`](./Serenity.Data/IHasDialect/Dialect.md) property of type [`ISqlDialect`](./Serenity.Data/ISqlDialect.md). |
| interface [IHasLogger](./Serenity.Data/IHasLogger.md) | Interface for types that have a [`Logger`](./Serenity.Data/IHasLogger/Logger.md) property. |
| interface [IHasOpenedOnce](./Serenity.Data/IHasOpenedOnce.md) | Interface for types that have an [`OpenedOnce`](./Serenity.Data/IHasOpenedOnce/OpenedOnce.md) property that determines if the connection has been opened at least once. |
| interface [IHaveJoins](./Serenity.Data/IHaveJoins.md) | Interface for row type that provides a list of its joins. |
| interface [IIdRow](./Serenity.Data/IIdRow.md) | Basic interface for rows that have an ID field. You should put the [IdProperty] attribute on the corresponding field. |
| interface [IInsertDateRow](./Serenity.Data/IInsertDateRow.md) | Interface for rows that have an InsertDate field. |
| interface [IInsertLogRow](./Serenity.Data/IInsertLogRow.md) | Interface for rows that have InsertUserId and InsertDate fields. |
| interface [IInsertUserIdRow](./Serenity.Data/IInsertUserIdRow.md) | Interface for rows that have an InsertUserId field. |
| interface [IIsActiveDeletedRow](./Serenity.Data/IIsActiveDeletedRow.md) | Marks an [`IIsActiveRow`](./Serenity.Data/IIsActiveRow.md) where -1 is used as the deleted value. |
| interface [IIsActiveRow](./Serenity.Data/IIsActiveRow.md) | Interface for an entity with an active field. |
| interface [IIsDeletedRow](./Serenity.Data/IIsDeletedRow.md) | Determines that this row uses soft delete and the field that holds this flag. |
| interface [ILocalizationRow](./Serenity.Data/ILocalizationRow.md) | Interface for rows with a CultureId field |
| interface [ILoggingRow](./Serenity.Data/ILoggingRow.md) | A combination of [`IUpdateLogRow`](./Serenity.Data/IUpdateLogRow.md) and [`IInsertLogRow`](./Serenity.Data/IInsertLogRow.md). |
| interface [IMustRemoveT0](./Serenity.Data/IMustRemoveT0.md) | Obsolete interface. |
| interface [INameRow](./Serenity.Data/INameRow.md) | Marks a row as having a Name field (e.g. description for the row). You should put the [NameProperty] attribute on the corresponding field. |
| class [InnerJoin](./Serenity.Data/InnerJoin.md) | INNER JOIN type. |
| class [InstanceNameAttribute](./Serenity.Data/InstanceNameAttribute.md) | Determines non-plural name for an entity. |
| class [Int16Field](./Serenity.Data/Int16Field.md) | Field with an Int16 value. |
| class [Int32Field](./Serenity.Data/Int32Field.md) | Field with an Int32 value. |
| class [Int64Field](./Serenity.Data/Int64Field.md) | Field with an Int64 value. |
| record [InterceptExecuteNonQueryArgs](./Serenity.Data/InterceptExecuteNonQueryArgs.md) | Arguments for intercepting a non-query SQL operation. |
| record [InterceptExecuteReaderArgs](./Serenity.Data/InterceptExecuteReaderArgs.md) | Arguments for intercepting a SQL reader operation. |
| record [InterceptExecuteScalarArgs](./Serenity.Data/InterceptExecuteScalarArgs.md) | Arguments for intercepting a scalar SQL operation. |
| record [InterceptFindRowArgs](./Serenity.Data/InterceptFindRowArgs.md) | Arguments for intercepting an entity find operation. |
| record [InterceptListRowsArgs](./Serenity.Data/InterceptListRowsArgs.md) | Arguments for intercepting an entity list or count operation. |
| record [InterceptManipulateRowArgs](./Serenity.Data/InterceptManipulateRowArgs.md) | Arguments for intercepting an entity row manipulation operation. |
| abstract record [InterceptOperationArgs](./Serenity.Data/InterceptOperationArgs.md) | Base arguments shared by intercepted operations. |
| abstract record [InterceptSqlOperationArgs](./Serenity.Data/InterceptSqlOperationArgs.md) | Base arguments shared by SQL interceptor operations. |
| interface [IParentIdRow](./Serenity.Data/IParentIdRow.md) | Interface for rows that have a ParentId field. |
| interface [IPasswordRow](./Serenity.Data/IPasswordRow.md) | An interface that provides access to the password hash and salt fields. |
| interface [IProjectedQuery&lt;TResult&gt;](./Serenity.Data/IProjectedQuery-1.md) | A reusable projected query that can be executed with per-call parameter overrides. |
| interface [IQueryWithParams](./Serenity.Data/IQueryWithParams.md) | Interface for objects setting parameters by PARAM method (like SqlInsert, SqlUpdate, SqlDelete...). |
| interface [IRow&lt;TFields&gt;](./Serenity.Data/IRow-1.md) | Base interface for Rows with a known Fields type |
| interface [IRow](./Serenity.Data/IRow.md) | Row interface |
| interface [IRowFieldsProvider](./Serenity.Data/IRowFieldsProvider.md) | Abstraction for row fields instance providers |
| interface [IRowOperationInterceptor](./Serenity.Data/IRowOperationInterceptor.md) | An interface that allows you to intercept SQL operations on entities. Note that this does not intercept all SQL operations, only the ones that are done through EntityConnectionExtensions. This interface should be implemented by the mock connection class used in tests. |
| interface [IRowTypeRegistry](./Serenity.Data/IRowTypeRegistry.md) | Abstraction for row type registry. |
| interface [ISensitiveTableRegistry](./Serenity.Data/ISensitiveTableRegistry.md) | The tables that hold sensitive or internal data, which the features that browse or query the tables of a database, like the Data Explorer and the SQL datasets, leave out by default. Each module declares its own, with [`SensitiveTableAttribute`](./Serenity.Data/SensitiveTableAttribute.md) on its rows and [`SensitiveTablesAttribute`](./Serenity.Data/SensitiveTablesAttribute.md) on its assembly. |
| interface [ISetFieldByStatement](./Serenity.Data/ISetFieldByStatement.md) | Interface for objects setting values by SetTo method (like SqlInsert, SqlUpdate...). |
| interface [ISqlConnections](./Serenity.Data/ISqlConnections.md) | An interface used to abstract SQL connections. |
| interface [ISqlDialect](./Serenity.Data/ISqlDialect.md) | Abstraction for SQL dialect, e.g. syntax for different SQL server types and connection settings. |
| interface [ISqlDialectMapper](./Serenity.Data/ISqlDialectMapper.md) | Maps a dialect or provider name to an [`ISqlDialect`](./Serenity.Data/ISqlDialect.md) instance. |
| interface [ISqlExpressionTranslator](./Serenity.Data/ISqlExpressionTranslator.md) | An interface that custom [`ISqlDialect`](./Serenity.Data/ISqlDialect.md) types can implement to change the generated expressions for dynamic expressions like `ConcatExpressionAttribute`. Implementors should return `null` if they cannot handle the given expression type. |
| interface [ISqlOperationInterceptor](./Serenity.Data/ISqlOperationInterceptor.md) | An interface that makes it possible to intercept basic SQL operations on connections (e.g. SqlHelper extensions) mostly for testing purposes. Note that this does not intercept all SQL operations, only the ones that are done through SqlHelper extensions. It does not intercept Dapper operations, for example. This interface should be implemented by the mock connection class used in tests. |
| interface [ISqlQuery](./Serenity.Data/ISqlQuery.md) | SqlQuery interface. |
| interface [ISqlQueryExtensible](./Serenity.Data/ISqlQueryExtensible.md) | Extensible SQL query interface. Used to abstract Serenity.Data.Row dependency from SqlQuery. |
| interface [ISqlQueryToString](./Serenity.Data/ISqlQueryToString.md) | Interface for types that can convert an [`ISqlQuery`](./Serenity.Data/ISqlQuery.md) to its string representation. |
| interface [IUnitOfWork](./Serenity.Data/IUnitOfWork.md) | An interface to implement the unit of work pattern, e.g. a transaction. |
| interface [IUpdateDateRow](./Serenity.Data/IUpdateDateRow.md) | Interface for rows that have an UpdateDate field. |
| interface [IUpdateLogRow](./Serenity.Data/IUpdateLogRow.md) | Interface for rows that have UpdateUserId and UpdateDate fields. |
| interface [IUpdateUserIdRow](./Serenity.Data/IUpdateUserIdRow.md) | Interface for rows that have an UpdateUserId field. |
| abstract class [Join](./Serenity.Data/Join.md) | Corresponds to an SQL JOIN (INNER, OUTER, CROSS etc.). |
| class [JoinAliasLocator](./Serenity.Data/JoinAliasLocator.md) | Locates alias references in an SQL expression. |
| class [JsonCriteriaConverter](./Serenity.Data/JsonCriteriaConverter.md) | Serializes and deserializes a [`BaseCriteria`](./Serenity.Data/BaseCriteria.md) object. |
| class [JsonField&lt;TValue&gt;](./Serenity.Data/JsonField-1.md) | Field with a JSON value. |
| class [JsonRowConverter](./Serenity.Data/JsonRowConverter.md) | Serialize/deserialize a row |
| class [JsonSafeCriteriaConverter](./Serenity.Data/JsonSafeCriteriaConverter.md) | Serializes and deserializes a [`BaseCriteria`](./Serenity.Data/BaseCriteria.md) object and checks for the safety of criteria expressions. |
| class [LeftJoin](./Serenity.Data/LeftJoin.md) | LEFT JOIN type. |
| class [ListField&lt;TItem&gt;](./Serenity.Data/ListField-1.md) | Field with a list value. |
| class [LocalizationRowAttribute](./Serenity.Data/LocalizationRowAttribute.md) | Maps a row to its localization row. |
| class [MySqlDialect](./Serenity.Data/MySqlDialect.md) | MySql dialect. |
| class [NamePropertyAttribute](./Serenity.Data/NamePropertyAttribute.md) | Determines that the attached property is the name field of the table. |
| struct [OldNewPair&lt;TItem&gt;](./Serenity.Data/OldNewPair-1.md) | A pair of old and new values. |
| class [Oracle12cDialect](./Serenity.Data/Oracle12cDialect.md) | SQL dialect for Oracle 12c, which uses OFFSET FETCH instead of ROWNUM. |
| class [OracleDialect](./Serenity.Data/OracleDialect.md) | SQL dialect for Oracle. |
| class [OuterApply](./Serenity.Data/OuterApply.md) | OUTER APPLY join type. |
| class [ParamCriteria](./Serenity.Data/ParamCriteria.md) | A criteria object containing a parameter name |
| struct [Parameter](./Serenity.Data/Parameter.md) | Parameter struct. |
| static class [ParamPrefixReplacer](./Serenity.Data/ParamPrefixReplacer.md) | Replaces the parameter prefix character in SQL expressions. |
| class [PostgresDialect](./Serenity.Data/PostgresDialect.md) | SQL dialect for Postgres. |
| class [QueryWithParams](./Serenity.Data/QueryWithParams.md) | Base class for queries with params like SqlQuery, SqlUpdate, SqlInsert. |
| static class [QueryWithParamsExtensions](./Serenity.Data/QueryWithParamsExtensions.md) | Extension methods for classes implementing [`IQueryWithParams`](./Serenity.Data/IQueryWithParams.md). |
| class [RightJoin](./Serenity.Data/RightJoin.md) | RIGHT JOIN type. |
| abstract class [Row&lt;TFields&gt;](./Serenity.Data/Row-1.md) | Base class for Serenity entities |
| static class [RowExtensions](./Serenity.Data/RowExtensions.md) | Contains extensions for row objects. |
| class [RowField&lt;TForeign&gt;](./Serenity.Data/RowField-1.md) | Field with a Row value. |
| class [RowFieldsBase](./Serenity.Data/RowFieldsBase.md) | Base class for row fields collection |
| static class [RowFieldsProvider](./Serenity.Data/RowFieldsProvider.md) | Contains extension methods and settings for row fields providers |
| class [RowListField&lt;TForeign&gt;](./Serenity.Data/RowListField-1.md) | Field with a RowList value. |
| class [SafeCriteriaValidator](./Serenity.Data/SafeCriteriaValidator.md) | Validates a criteria for allowed field names, operators and SQL injection safety |
| enum [SelectLevel](./Serenity.Data/SelectLevel.md) | Select level enumeration. |
| class [SensitiveTableAttribute](./Serenity.Data/SensitiveTableAttribute.md) | Marks the table of a row as one that holds sensitive or internal data, e.g. the users, the sessions or a log, so that the features that browse or query the tables of a database, like the Data Explorer and the SQL datasets, leave it out by default. See [`ISensitiveTableRegistry`](./Serenity.Data/ISensitiveTableRegistry.md), and [`SensitiveTablesAttribute`](./Serenity.Data/SensitiveTablesAttribute.md) for tables without a row. |
| record [SensitiveTablePattern](./Serenity.Data/SensitiveTablePattern.md) | A name or a pattern of sensitive tables, see [`ISensitiveTableRegistry`](./Serenity.Data/ISensitiveTableRegistry.md). |
| class [SensitiveTablesAttribute](./Serenity.Data/SensitiveTablesAttribute.md) | Declares tables of an assembly that hold sensitive or internal data, by their names or patterns, e.g. the tables of a module with a prefix: `[assembly: SensitiveTables("acc_*", "aud_*")]`. A pattern may have the wildcards * and ?, and a schema, e.g. "sales.Payments"; without one, it is a table in any schema, or in a database without schemas. See [`ISensitiveTableRegistry`](./Serenity.Data/ISensitiveTableRegistry.md), and [`SensitiveTableAttribute`](./Serenity.Data/SensitiveTableAttribute.md) for the table of a row. |
| enum [ServerType](./Serenity.Data/ServerType.md) | Contains server type names for common dialects. |
| static class [ServerVersionParser](./Serenity.Data/ServerVersionParser.md) | Reads the version of a database server from a text, e.g. the ServerVersion of a connection or a connection setting, see [`ServerVersion`](./Serenity.Data/ISqlDialect/ServerVersion.md). |
| static class [ServiceAuthorizationExtensions](./Serenity.Data/ServiceAuthorizationExtensions.md) | Contains static extension methods for DbField and Meta objects. |
| static class [ServiceRequestExtensions](./Serenity.Data/ServiceRequestExtensions.md) | Contains static extension methods for DbField and Meta objects. |
| static class [SetFieldByStatementExtensions](./Serenity.Data/SetFieldByStatementExtensions.md) | Extension methods for classes implementing [`ISetFieldByStatement`](./Serenity.Data/ISetFieldByStatement.md). |
| class [SharedLocalizationAttribute](./Serenity.Data/SharedLocalizationAttribute.md) | Keeps the translations of the row in the shared `loc_DataTranslations` table of its database, see [`DataTranslationTable`](./Serenity.Data/DataTranslationTable.md), instead of a localization table of its own like [`LocalizationRowAttribute`](./Serenity.Data/LocalizationRowAttribute.md). The fields to translate are the string table fields with a `[Localizable(true)]` attribute. The row must have an ID of type Int16, Int32, Int64, Guid or String. |
| class [SharedLocalizationInfo](./Serenity.Data/SharedLocalizationInfo.md) | What is known about the shared localization of a row type with a [`SharedLocalizationAttribute`](./Serenity.Data/SharedLocalizationAttribute.md): its entity type, the kind of its ID and its localizable fields. [`For`](./Serenity.Data/SharedLocalizationInfo/For.md) gives it, once per row type. |
| class [SingleField](./Serenity.Data/SingleField.md) | Field with a Single value. |
| static class [Sql](./Serenity.Data/Sql.md) | Contains SQL expression generation helpers. |
| static class [SqlCollationMapper](./Serenity.Data/SqlCollationMapper.md) | Maps an engine independent [`SqlCollationSpec`](./Serenity.Data/SqlCollationSpec.md) to the name of a collation of a database engine. |
| struct [SqlCollationSpec](./Serenity.Data/SqlCollationSpec.md) | An engine independent description of the comparison a collation should perform. |
| enum [SqlCollationTarget](./Serenity.Data/SqlCollationTarget.md) | What a collation is mapped for, as the available collations can differ between them. |
| class [SqlCommandDumper](./Serenity.Data/SqlCommandDumper.md) | Generates a debug version of a SQL command, including DECLARE statements for its parameters, so that it can be executed or inspected outside of the original connection. Based on the answer by Mitch at http://stackoverflow.com/questions/265192/get-the-generated-sql-statement-from-a-sqlcommand-object. |
| static class [SqlConversions](./Serenity.Data/SqlConversions.md) | Value to SQL constant expression conversions. |
| class [SqlDebugDumper](./Serenity.Data/SqlDebugDumper.md) | Formats a debug version of a query, replacing parameters with SQL constants, fixing brackets, database caret references etc. |
| class [SqlDelete](./Serenity.Data/SqlDelete.md) | Class to generate queries of form `DELETE FROM tablename WHERE [conditions]`. |
| static class [SqlHelper](./Serenity.Data/SqlHelper.md) | Contains static SQL related helper functions and extensions. |
| class [SqlInsert](./Serenity.Data/SqlInsert.md) | Class to generate queries of the form `INSERT INTO tablename (field1, field2..fieldN) VALUES (value1, value2..valueN)` |
| class [SqliteDialect](./Serenity.Data/SqliteDialect.md) | Sqlite dialect. |
| static class [SqlMapper](./Serenity.Data/SqlMapper.md) | Provides IDbConnection extension methods that wrap the corresponding Dapper SqlMapper methods, translating Serenity SQL (dialect specific brackets and parameter prefixes) via [`Translate`](./Serenity.Data/SqlConversions/Translate.md) and ensuring the connection is open before execution. It mirrors the string based `Execute` and `Query` extension methods of Dapper's `SqlMapper`, not every Dapper overload (CommandDefinition based methods, ExecuteScalar, ExecuteReader, QueryFirst, QueryMultiple, etc.), as well as their async variants. The [`ISqlQuery`](./Serenity.Data/ISqlQuery.md) overloads are Serenity specific and have no Dapper equivalent. Note that unlike [`SqlHelper`](./Serenity.Data/SqlHelper.md) methods, these extension methods do not go through [`ISqlOperationInterceptor`](./Serenity.Data/ISqlOperationInterceptor.md). Transaction handling: an explicitly passed `transaction` takes precedence; when it is null the connection's ambient transaction applies. That works because the connection (usually a [`WrappedConnection`](./Serenity.Data/WrappedConnection.md)) enlists the ambient transaction at command creation, and Dapper only overwrites it with a non-null transaction argument. An explicit Dapper `commandTimeout` takes precedence; when it is omitted, [`WrappedConnection`](./Serenity.Data/WrappedConnection.md) applies its configured timeout or [`DefaultCommandTimeout`](./Serenity.Data/SqlSettings/DefaultCommandTimeout.md) when creating the command. Serenity query parameter names retain the `@` prefix while SQL text is translated to the connection dialect. Dapper strips parameter prefixes when matching names, so query parameters such as `@Id` bind correctly to Oracle SQL using `:Id`. |
| class [SqlQuery](./Serenity.Data/SqlQuery.md) | SQL query string builder that supports SELECT statements with paging, joins, unions, grouping, ordering, and sub queries. |
| class [SqlServer2000Dialect](./Serenity.Data/SqlServer2000Dialect.md) | SqlServer 2000 dialect. |
| class [SqlServer2005Dialect](./Serenity.Data/SqlServer2005Dialect.md) | Sql Server 2005 dialect. |
| class [SqlServer2008Dialect](./Serenity.Data/SqlServer2008Dialect.md) | Sql Server 2008 dialect. |
| class [SqlServer2012Dialect](./Serenity.Data/SqlServer2012Dialect.md) | Sql Server 2012 dialect. |
| static class [SqlSettings](./Serenity.Data/SqlSettings.md) | Global SQL settings. |
| static class [SqlSyntax](./Serenity.Data/SqlSyntax.md) | Contains SQL syntax helpers. |
| enum [SqlUnionType](./Serenity.Data/SqlUnionType.md) | Type of SQL UNIONs. |
| class [SqlUpdate](./Serenity.Data/SqlUpdate.md) | Generates queries of the form `UPDATE tablename SET field1 = value1, field2 = value2 ... fieldN = valueN WHERE [filter]`. |
| class [StreamField](./Serenity.Data/StreamField.md) | Field with a Stream value. |
| class [StringEnumField&lt;TStringEnum&gt;](./Serenity.Data/StringEnumField-1.md) | Field with a string value that is one of the members of a StringEnum type. Like [`EnumField`](./Serenity.Data/EnumField-1.md), a value that is not one of the members is rejected while the value is deserialized from JSON, so it never reaches the row. |
| class [StringField](./Serenity.Data/StringField.md) | Field with a String value. |
| static class [T0ReferenceRemover](./Serenity.Data/T0ReferenceRemover.md) | Removes T0. references in SQL expression. |
| class [TimeSpanField](./Serenity.Data/TimeSpanField.md) | Field with a TimeSpan value. |
| class [TransactionlessUnitOfWork](./Serenity.Data/TransactionlessUnitOfWork.md) | A unit of work implementation without an underlying actual transaction. Use with care, only to pass an [`IUnitOfWork`](./Serenity.Data/IUnitOfWork.md) instance to some methods where you don't want to actually start a transaction. |
| class [TransactionSettings](./Serenity.Data/TransactionSettings.md) | Determines the transaction isolation level and defer start flag used for service endpoint actions when creating the [`UnitOfWork`](./Serenity.Data/UnitOfWork.md) class. |
| class [TransactionSettingsAttribute](./Serenity.Data/TransactionSettingsAttribute.md) | Determines the transaction isolation level and defer start flag used for a service endpoint action when creating the [`UnitOfWork`](./Serenity.Data/UnitOfWork.md) class. |
| class [TwoLevelCachedAttribute](./Serenity.Data/TwoLevelCachedAttribute.md) | This attribute marks a row so that when it is Inserted/Updated/Deleted through handler, its related cache, if any should be cleared. It doesn't turn on/off caching. A sample of related cached item to a row, might be its lookup if any. |
| class [UnaryCriteria](./Serenity.Data/UnaryCriteria.md) | Unary criteria with one operand and operator |
| class [UnitOfWork](./Serenity.Data/UnitOfWork.md) | Unit of work implementation. |
| class [UpperFunctionCriteria](./Serenity.Data/UpperFunctionCriteria.md) | Criteria object that identifies an UPPER function call |
| class [UserEntityOptions](./Serenity.Data/UserEntityOptions.md) | Configures the user row type and identifier storage settings, including the user table and ID column names. |
| class [ValueCriteria](./Serenity.Data/ValueCriteria.md) | Criteria object with one value |
| class [VariantField](./Serenity.Data/VariantField.md) | Field with a Variant (e.g. SQL VARIANT) value. |
| class [WrappedConnection](./Serenity.Data/WrappedConnection.md) | Wraps a connection to add current transaction and dialect support. |
| class [WrappedTransaction](./Serenity.Data/WrappedTransaction.md) | Wraps a transaction instance to add current transaction support for the wrapped connection. |

## Serenity.Data.Mapping namespace

| public type | description |
| --- | --- |
| class [AuditedAttribute](./Serenity.Data.Mapping/AuditedAttribute.md) | Indicates if the field is audited. For DataAuditLog, all fields are audited by default, but if the field has [Audited(false)] it will not be logged. With `[Audited(KeepValues = false)]`, a change of the field is logged, but not its values, e.g. for a field whose values are private, like the ones named like a password or a secret, which are treated so anyway. |
| class [AuditLabelAttribute](./Serenity.Data.Mapping/AuditLabelAttribute.md) | Names the fields that tell a record in the audit log, when its name field doesn't, or it has none, e.g. the product of a line of an order: `[AuditLabel(nameof(ProductID))]`. The values of the fields are joined in their order. A foreign key is shown with the name of the record it refers to. The fields should be table fields, which are there when a record is updated or deleted; another field is used only when the saved record has its value. |
| class [AutoIncrementAttribute](./Serenity.Data.Mapping/AutoIncrementAttribute.md) | Marks the field as auto increment, e.g. generated on insert in SQL side. |
| abstract class [BaseExpressionAttribute](./Serenity.Data.Mapping/BaseExpressionAttribute.md) | Specifies SQL expression this property corresponds to. You may use brackets ([]) to escape identifiers. Brackets will be converted to database specific quotes. |
| class [CaseAttribute](./Serenity.Data.Mapping/CaseAttribute.md) | Case expression attribute. |
| class [CaseSwitchAttribute](./Serenity.Data.Mapping/CaseSwitchAttribute.md) | Case expression with simple switch value. |
| class [CastAttribute](./Serenity.Data.Mapping/CastAttribute.md) | Cast expression attribute, which converts a value to one of the types that have an equivalent in all supported databases: Int32, Int64, Decimal with [`Precision`](./Serenity.Data.Mapping/CastAttribute/Precision.md) and [`Scale`](./Serenity.Data.Mapping/CastAttribute/Scale.md), String with [`Size`](./Serenity.Data.Mapping/CastAttribute/Size.md), and Date, which drops the time. Converting a number with a fraction to an integer truncates it in SQL Server and SQLite, while it rounds it in the others. SQLite has no decimal type, so a decimal is a REAL there. |
| class [ColumnAttribute](./Serenity.Data.Mapping/ColumnAttribute.md) | Explicitly specifies the database column name for property. Use this attribute if matching column name in database is different than the property name. |
| class [ConcatAttribute](./Serenity.Data.Mapping/ConcatAttribute.md) | Concat expression attribute. |
| class [DateAddAttribute](./Serenity.Data.Mapping/DateAddAttribute.md) | DateAdd expression attribute, which adds a number of date parts to a date like DATEADD of SQL Server. Adding months or years to the end of a month gives the last day of the target month when it is shorter, e.g. January 31 plus one month is February 28. |
| class [DateDiffAttribute](./Serenity.Data.Mapping/DateDiffAttribute.md) | DateDiff expression attribute, which returns the number of date part boundaries crossed between two dates like DATEDIFF of SQL Server, e.g. one day from 23:00 to 01:00 of the next day, and one year from December 31 to January 1, rather than the number of complete units between them. |
| class [DatePartAttribute](./Serenity.Data.Mapping/DatePartAttribute.md) | DatePart expression attribute |
| class [ExpressionAttribute](./Serenity.Data.Mapping/ExpressionAttribute.md) | Specifies SQL expression this property corresponds to. You may use brackets ([]) to escape identifiers. Brackets will be converted to database specific quotes. |
| class [ForeignKeyAttribute](./Serenity.Data.Mapping/ForeignKeyAttribute.md) | Specifies that this property is a foreign key to another field in a primary key table. There is no need for foreign key to exist in database actually. It is not checked. This is mostly used for joins. |
| class [ForeignRowAttribute](./Serenity.Data.Mapping/ForeignRowAttribute.md) | Determines the foreign key property on this row for a foreign row property. This is used to locate the FK property. |
| class [IdentityAttribute](./Serenity.Data.Mapping/IdentityAttribute.md) | Marks the field as Identity, a combination of PrimaryKey, AutoIncrement and NotNull flags. |
| class [InnerJoinAttribute](./Serenity.Data.Mapping/InnerJoinAttribute.md) | INNER JOIN type. |
| interface [ISqlJoin](./Serenity.Data.Mapping/ISqlJoin.md) | Interface for SQL join types. |
| class [LeftJoinAttribute](./Serenity.Data.Mapping/LeftJoinAttribute.md) | LEFT JOIN type. |
| class [LinkingSetRelationAttribute](./Serenity.Data.Mapping/LinkingSetRelationAttribute.md) | Specifies a linking set relation (1-N relation of ID values, like a check list.) |
| class [LookupIncludeAttribute](./Serenity.Data.Mapping/LookupIncludeAttribute.md) | Marks the property so that it should be included in lookup by default. |
| class [MasterDetailRelationAttribute](./Serenity.Data.Mapping/MasterDetailRelationAttribute.md) | Defines a master detail relation (1-N) between this row and another. |
| class [MinSelectLevelAttribute](./Serenity.Data.Mapping/MinSelectLevelAttribute.md) | Determines minimum selection level for this field. |
| class [NotMappedAttribute](./Serenity.Data.Mapping/NotMappedAttribute.md) | Specifies that this property is not mapped to an SQL column/expression. |
| class [NotNullAttribute](./Serenity.Data.Mapping/NotNullAttribute.md) | Specifies that field can not be null. |
| class [OriginAttribute](./Serenity.Data.Mapping/OriginAttribute.md) | Specifies that this column belongs to another table. |
| class [OuterApplyAttribute](./Serenity.Data.Mapping/OuterApplyAttribute.md) | Adds an OUTER APPLY to the row. |
| class [PrimaryKeyAttribute](./Serenity.Data.Mapping/PrimaryKeyAttribute.md) | Marks the property as part of the primary key. |
| class [QuickSearchAttribute](./Serenity.Data.Mapping/QuickSearchAttribute.md) | Marks the property so that it should be included in quick text searches. |
| class [ReplaceAttribute](./Serenity.Data.Mapping/ReplaceAttribute.md) | Replace expression attribute, which replaces all occurrences of a string in another one like REPLACE of SQL Server. |
| class [ScaleAttribute](./Serenity.Data.Mapping/ScaleAttribute.md) | Determines numeric scale (decimal places) for the field. |
| enum [SearchType](./Serenity.Data.Mapping/SearchType.md) | Quick search type enumeration. |
| class [SetFieldFlagsAttribute](./Serenity.Data.Mapping/SetFieldFlagsAttribute.md) | Used to turn on (include) or turn off (exclude) field flags. |
| class [SizeAttribute](./Serenity.Data.Mapping/SizeAttribute.md) | Determines size (max length or numeric precision for) for the field. |
| class [SqlDateTimeOffsetAttribute](./Serenity.Data.Mapping/SqlDateTimeOffsetAttribute.md) | Dialect specific SQL expression for current date/time with timezone. |
| class [SqlNowAttribute](./Serenity.Data.Mapping/SqlNowAttribute.md) | Dialect specific SQL expression for current date/time in server's timezone. |
| class [SqlUtcNowAttribute](./Serenity.Data.Mapping/SqlUtcNowAttribute.md) | Dialect specific SQL expression for UTC date/time. |
| class [SubstringAttribute](./Serenity.Data.Mapping/SubstringAttribute.md) | Substring expression attribute, which returns a part of a string like SUBSTRING of SQL Server. |
| class [TableNameAttribute](./Serenity.Data.Mapping/TableNameAttribute.md) | Determines table name for the row. |
| class [TextualFieldAttribute](./Serenity.Data.Mapping/TextualFieldAttribute.md) | Determines textual field for this field. This is placed on foreign keys and specifies which field in joined table (view fields in this row that originates from foreign table) should be used for display / filtering. |
| class [TrimAttribute](./Serenity.Data.Mapping/TrimAttribute.md) | Trim expression attribute, which removes the spaces at the start, at the end, or both, of a string, like TRIM, LTRIM and RTRIM of SQL Server. |
| class [TrimLeftAttribute](./Serenity.Data.Mapping/TrimLeftAttribute.md) | Trim expression attribute that only removes the spaces at the start of a string, like LTRIM of SQL Server. |
| class [TrimRightAttribute](./Serenity.Data.Mapping/TrimRightAttribute.md) | Trim expression attribute that only removes the spaces at the end of a string, like RTRIM of SQL Server. |
| class [UniqueAttribute](./Serenity.Data.Mapping/UniqueAttribute.md) | Defines a unique constraint on the field. Sets the Unique flag and, by default, makes [`UniqueFieldSaveBehavior`](./Serenity.Services/UniqueFieldSaveBehavior.md) check the constraint before save by running an existence query, so that a user friendly validation error is returned instead of a database exception. The actual database unique index (if any) remains authoritative. |
| class [UniqueConstraintAttribute](./Serenity.Data.Mapping/UniqueConstraintAttribute.md) | Adds a unique constraint check to the row. By default [`UniqueConstraintSaveBehavior`](./Serenity.Services/UniqueConstraintSaveBehavior.md) checks the constraint before save by running an existence query, so that a user friendly validation error is returned instead of a database exception. The actual database unique index (if any) remains authoritative. |
| class [UpdatableExtensionAttribute](./Serenity.Data.Mapping/UpdatableExtensionAttribute.md) | Marks the JOIN as an updatable extension. |
| class [UserIdFieldTypeAttribute](./Serenity.Data.Mapping/UserIdFieldTypeAttribute.md) | Declares that the field generated for this property should be of IDFieldType specified [`UserEntityOptions`](./Serenity.Data/UserEntityOptions.md). |
| class [UserIdJoinKeyAttribute](./Serenity.Data.Mapping/UserIdJoinKeyAttribute.md) | Declares that the the join key (ForeignKeyAttribute) for this property should be based on [`UserEntityOptions`](./Serenity.Data/UserEntityOptions.md), e.g. use its TableName and IdColumnName properties. |

## Serenity.Data.Schema namespace

| public type | description |
| --- | --- |
| class [FieldInfo](./Serenity.Data.Schema/FieldInfo.md) | Meta data information for an SQL column. |
| class [FirebirdSchemaProvider](./Serenity.Data.Schema/FirebirdSchemaProvider.md) | Firebird metadata provider. |
| class [ForeignKeyInfo](./Serenity.Data.Schema/ForeignKeyInfo.md) | SQL metadata for a foreign key. |
| interface [ISchemaProvider](./Serenity.Data.Schema/ISchemaProvider.md) | Abstraction for SQL metadata providers. |
| class [MySqlSchemaProvider](./Serenity.Data.Schema/MySqlSchemaProvider.md) | MySql metadata provider. |
| class [OracleSchemaProvider](./Serenity.Data.Schema/OracleSchemaProvider.md) | Oracle metadata provider. |
| class [PostgresSchemaProvider](./Serenity.Data.Schema/PostgresSchemaProvider.md) | PostgreSQL metadata provider. |
| class [SqliteSchemaProvider](./Serenity.Data.Schema/SqliteSchemaProvider.md) | SQLite metadata provider. |
| class [SqlServerSchemaProvider](./Serenity.Data.Schema/SqlServerSchemaProvider.md) | SQL server metadata provider. |
| static class [SqlTypeNames](./Serenity.Data.Schema/SqlTypeNames.md) | Finds the field types for the type names that the schema providers give. |
| class [TableName](./Serenity.Data.Schema/TableName.md) | Table schema/name and view information. |

## Serenity.Extensions.DependencyInjection namespace

| public type | description |
| --- | --- |
| static class [DataServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/DataServiceCollectionExtensions.md) | Contains extensions to register data services. |
| static class [EntityServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/EntityServiceCollectionExtensions.md) | Contains extensions to register entity services. |
| static class [ServiceCollectionExtensions](./Serenity.Extensions.DependencyInjection/ServiceCollectionExtensions.md) | Contains dependency injection extensions for IServiceCollection |

## Serenity.IO namespace

| public type | description |
| --- | --- |
| class [CommandLineTools](./Serenity.IO/CommandLineTools.md) | Contains functions related to command line |

## Serenity.JsonConverters namespace

| public type | description |
| --- | --- |
| class [ColumnCriteriaJsonConverter](./Serenity.JsonConverters/ColumnCriteriaJsonConverter.md) | Deserializes and validates the criteria of a request whose fields are the columns of a table or a query, which can have names that are not identifiers, e.g. `Unit Price`. The other checks are the ones of [`SafeCriteriaValidator`](./Serenity.Data/SafeCriteriaValidator.md). |
| class [CriteriaJsonConverter](./Serenity.JsonConverters/CriteriaJsonConverter.md) | Serializes and deserializes a [`BaseCriteria`](./Serenity.Data/BaseCriteria.md) object. |
| class [RowJsonConverter](./Serenity.JsonConverters/RowJsonConverter.md) | Serialize/deserialize a row |
| class [SafeCriteriaJsonConverter](./Serenity.JsonConverters/SafeCriteriaJsonConverter.md) | Serializes and deserializes a [`BaseCriteria`](./Serenity.Data/BaseCriteria.md) object and checks for the safety of criteria expressions. |
| class [SortByJsonConverter](./Serenity.JsonConverters/SortByJsonConverter.md) | Serialize/deserialize a SortBy object as string |

## Serenity.Localization namespace

| public type | description |
| --- | --- |
| static class [EntityLocalTexts](./Serenity.Localization/EntityLocalTexts.md) | Contains extension methods to register local texts for entity rows. |

## Serenity.PropertyGrid namespace

| public type | description |
| --- | --- |
| class [BasicPropertyProcessor](./Serenity.PropertyGrid/BasicPropertyProcessor.md) | Basic property processor |
| class [DefaultPropertyItemProvider](./Serenity.PropertyGrid/DefaultPropertyItemProvider.md) | Default property item provider |
| interface [IPropertyItemProvider](./Serenity.PropertyGrid/IPropertyItemProvider.md) | Abstraction for the provider that returns a list of property items for a given type |
| interface [IPropertyProcessor](./Serenity.PropertyGrid/IPropertyProcessor.md) | Interface for property processors, which sets properties of a PropertyItem object by analysing a IPropertySource object. |
| interface [IPropertySource](./Serenity.PropertyGrid/IPropertySource.md) | Abstracts the property source that returns PropertyInfo and some other info |
| class [LocalizablePropertyProcessor](./Serenity.PropertyGrid/LocalizablePropertyProcessor.md) | Property processor for handling localizable properties |
| class [PropertyInfoSource](./Serenity.PropertyGrid/PropertyInfoSource.md) | Property info source for a reflection PropertyInfo object |
| abstract class [PropertyProcessor](./Serenity.PropertyGrid/PropertyProcessor.md) | Base class for property processors, which sets properties of a PropertyItem object by analysing a IPropertySource object. |
| class [PropertyProcessorOptions](./Serenity.PropertyGrid/PropertyProcessorOptions.md) | Property item generation options for BasicPropertyProcessor |

## Serenity.Reporting namespace

| public type | description |
| --- | --- |
| abstract class [BaseCellDecorator](./Serenity.Reporting/BaseCellDecorator.md) | Base class for cell decorators, implementing all [`ICellDecorator`](./Serenity.Reporting/ICellDecorator.md) members. |
| abstract class [BaseReport](./Serenity.Reporting/BaseReport.md) | Base class for reports that implement [`IReport`](./Serenity.Reporting/IReport.md) and optionally [`IReportWithAdditionalData`](./Serenity.Reporting/IReportWithAdditionalData.md) |
| class [CellDecoratorAttribute](./Serenity.Reporting/CellDecoratorAttribute.md) | Attribute used to set the [`ICellDecorator`](./Serenity.Reporting/ICellDecorator.md) type for a property. |
| class [EnumDecorator](./Serenity.Reporting/EnumDecorator.md) | A decorator used to export enum name instead of the enum integer value. |
| class [GenerateCsvRequest](./Serenity.Reporting/GenerateCsvRequest.md) | Request model for a CSV exporter. |
| class [GenerateExcelFileRequest](./Serenity.Reporting/GenerateExcelFileRequest.md) | Request model for an Excel exporter. |
| class [HtmlReportRenderUrl](./Serenity.Reporting/HtmlReportRenderUrl.md) | Response type for IHtmlReportRenderUrlBuilder.GetRenderUrl method |
| class [HtmlToPdfOptions](./Serenity.Reporting/HtmlToPdfOptions.md) | HTML to PDF options |
| interface [ICellDecorator](./Serenity.Reporting/ICellDecorator.md) | Cell decorator interface mainly used for Excel export styling. |
| interface [ICustomFileName](./Serenity.Reporting/ICustomFileName.md) | Interface to customize the output file name, e.g. name of the XLSX or PDF file outputted by reports. By default, reports has output file name of format "{ReportKey}_yyyyMMdd_HHmmss.ext". |
| interface [ICustomizeHtmlToPdf](./Serenity.Reporting/ICustomizeHtmlToPdf.md) | An interface reports can implement to customize HTML to PDF converter settings. |
| interface [ICustomTitle](./Serenity.Reporting/ICustomTitle.md) | Interface to customize the report title. |
| interface [IDataOnlyReport](./Serenity.Reporting/IDataOnlyReport.md) | Interface for reports that only contain data, e.g. no design. These are usually Excel/CSV etc. export type of reports. |
| interface [IDataReportExcelRenderer](./Serenity.Reporting/IDataReportExcelRenderer.md) | Excel exporter interface for data only reports. This is usually implemented by ClosedXML based exporter. The interface abstracts that dependency. |
| interface [IExcelExporter](./Serenity.Reporting/IExcelExporter.md) | Interface for Excel exporters. |
| interface [IExternalReport](./Serenity.Reporting/IExternalReport.md) | This interface marks a report class as a report that should open an external URL, e.g. an SSRS report url, or any arbitrary site The URL should be returned from GetData() method of report class. |
| interface [IHtmlReportCallbackUrlBuilder](./Serenity.Reporting/IHtmlReportCallbackUrlBuilder.md) | Abstraction for HTML report callback url builder |
| interface [IHtmlReportPdfRenderer](./Serenity.Reporting/IHtmlReportPdfRenderer.md) | PDF exporter interface for HTML reports. |
| interface [IHtmlReportRenderUrlBuilder](./Serenity.Reporting/IHtmlReportRenderUrlBuilder.md) | Interface abstraction to get HTML report render URL |
| interface [IHtmlToPdfConverter](./Serenity.Reporting/IHtmlToPdfConverter.md) | Abstraction for service that converts HTML to PDF |
| interface [IHtmlToPdfOptions](./Serenity.Reporting/IHtmlToPdfOptions.md) | Set of options for HTML to PDF converter (WKHTMLToPdf) |
| interface [IReport](./Serenity.Reporting/IReport.md) | The basic interface for all reports. |
| interface [IReportCallbackInterceptor](./Serenity.Reporting/IReportCallbackInterceptor.md) | Abstraction for a report callback interceptor that is called by ~/Serenity.Extensions/Report/Render. This is implemented by HtmlReportCallbackUrlInterceptor to implement impersonation and transient granting during report callbacks. |
| interface [IReportFactory](./Serenity.Reporting/IReportFactory.md) | Abstraction for a report factory that creates a report by its key and populates it with the JSON options passed. |
| interface [IReportRegistry](./Serenity.Reporting/IReportRegistry.md) | Abstraction for the registry which holds and allows querying list of available reports by their keys and categories. |
| interface [IReportRenderer](./Serenity.Reporting/IReportRenderer.md) | Abstraction for a report renderer that renders a report. |
| interface [IReportRetrieveHandler](./Serenity.Reporting/IReportRetrieveHandler.md) | Abstraction for report info retriever |
| interface [IReportWithAdditionalData](./Serenity.Reporting/IReportWithAdditionalData.md) | The interface for reports that return some type of additional data. For example, the system settings. This can be considered as additional datasets. |
| interface [IStructuredReport](./Serenity.Reporting/IStructuredReport.md) | A report that returns a structured result, i.e. one or more tables with an optional set of KPIs and a chart, instead of a design to render or a URL to open. The same result can be shown on a page, exported to Excel with a sheet per table, or to CSV with its main table, so the report does not need a separate design for each. |
| interface [IStructuredReportRenderer](./Serenity.Reporting/IStructuredReportRenderer.md) | Renders an [`IStructuredReport`](./Serenity.Reporting/IStructuredReport.md) to a file, e.g. an Excel workbook with a sheet for each of its tables. The default report renderer uses it, if one is registered, for the structured reports. |
| interface [IWKHtmlToPdfConverter](./Serenity.Reporting/IWKHtmlToPdfConverter.md) | WKHTMLToPdf converter interface |
| class [ReportAttribute](./Serenity.Reporting/ReportAttribute.md) | Marks a class as a report. |
| class [ReportCategoryAttribute](./Serenity.Reporting/ReportCategoryAttribute.md) | Describes a report category, e.g. "Northwind/Sales", for a page that lists reports in groups. It is placed on an assembly, as a category has no type of its own. |
| class [ReportColumn](./Serenity.Reporting/ReportColumn.md) | Information about a report column. |
| static class [ReportColumnConverter](./Serenity.Reporting/ReportColumnConverter.md) | Contains methods to extract ReportColumns from other types. |
| class [ReportColumnOptionsAttribute](./Serenity.Reporting/ReportColumnOptionsAttribute.md) | Sets the options of the report column of a property, e.g. the kind of its values and its total, which [`ReportColumnConverter`](./Serenity.Reporting/ReportColumnConverter.md) copies to the [`ReportColumn`](./Serenity.Reporting/ReportColumn.md) it creates. |
| class [ReportDesignAttribute](./Serenity.Reporting/ReportDesignAttribute.md) | The attribute used to determine the location of the report design, which is usually a CSHTML file. |
| static class [ReportFactoryExtensions](./Serenity.Reporting/ReportFactoryExtensions.md) | Contains extension methods for IReportFactory |
| class [ReportRegistry](./Serenity.Reporting/ReportRegistry.md) | Default report registry implementation |
| class [ReportRenderOptions](./Serenity.Reporting/ReportRenderOptions.md) | Options used to render a report. |
| class [ReportRenderResult](./Serenity.Reporting/ReportRenderResult.md) | Render result for a report. |
| class [ReportRetrieveRequest](./Serenity.Reporting/ReportRetrieveRequest.md) | Request model to retrieve a report by its key. This only returns the metadata, e.g. parameters of report etc. |
| class [ReportRetrieveResponse](./Serenity.Reporting/ReportRetrieveResponse.md) | Response model for a report retrieve request. |
| enum [ReportTotalKind](./Serenity.Reporting/ReportTotalKind.md) | How the total of a report column is computed. |
| enum [ReportValueKind](./Serenity.Reporting/ReportValueKind.md) | The kind of a value in a report, which decides how it is formatted when its column has no format of its own. |
| class [StructuredChart](./Serenity.Reporting/StructuredChart.md) | A chart of a [`StructuredReportResult`](./Serenity.Reporting/StructuredReportResult.md), which describes what to show and leaves how to draw it to the client. |
| class [StructuredChartSeries](./Serenity.Reporting/StructuredChartSeries.md) | A series of a [`StructuredChart`](./Serenity.Reporting/StructuredChart.md), with a value for each of its labels. |
| enum [StructuredChartType](./Serenity.Reporting/StructuredChartType.md) | The type of a [`StructuredChart`](./Serenity.Reporting/StructuredChart.md). |
| class [StructuredKpi](./Serenity.Reporting/StructuredKpi.md) | A key figure of a [`StructuredReportResult`](./Serenity.Reporting/StructuredReportResult.md), e.g. the revenue in the period of a report. |
| class [StructuredReportResult](./Serenity.Reporting/StructuredReportResult.md) | The result of an [`IStructuredReport`](./Serenity.Reporting/IStructuredReport.md). |
| class [StructuredTable](./Serenity.Reporting/StructuredTable.md) | A table of a [`StructuredReportResult`](./Serenity.Reporting/StructuredReportResult.md). |
| class [TabularDataReport](./Serenity.Reporting/TabularDataReport.md) | An implementation of a data only report which is used mainly for Excel export. |
| class [UseWKHtmlToPdfAttribute](./Serenity.Reporting/UseWKHtmlToPdfAttribute.md) | Marks a report to determine if it should use WKHTML instead of another converter, e.g. Puppeteer etc. (only if configured in service provider). |

## Serenity.Services namespace

| public type | description |
| --- | --- |
| class [AggregateBy](./Serenity.Services/AggregateBy.md) | A value to calculate from all the rows a list request matches, and from the rows of each of its groups, e.g. the sum of a field. It is in the response under the key of its type, then the name of its field, see [`Values`](./Serenity.Services/AggregateGroup/Values.md). |
| class [AggregateGroup](./Serenity.Services/AggregateGroup.md) | The aggregates of a list request for a set of rows: all the rows the request matches at the root, see [`Aggregates`](./Serenity.Services/ListResponse-1/Aggregates.md), and the rows of a group under it, one level for each [`GroupBy`](./Serenity.Services/ListRequest/GroupBy.md). They are calculated from all the rows, and not from the page that is returned. |
| enum [AggregateType](./Serenity.Services/AggregateType.md) | The kind of a value that is calculated from the rows of a list request, see [`AggregateBy`](./Serenity.Services/AggregateBy.md). The values of the ones that are also in SummaryType are the same. |
| class [AsyncToSyncDeleteBehaviorWrapper](./Serenity.Services/AsyncToSyncDeleteBehaviorWrapper.md) | Wraps an [`IDeleteBehaviorAsync`](./Serenity.Services/IDeleteBehaviorAsync.md) implementation and exposes it as an [`IDeleteBehaviorSync`](./Serenity.Services/IDeleteBehaviorSync.md) by blocking on its async methods. This allows synchronous delete request handlers to run asynchronous delete behaviors. |
| class [AsyncToSyncListBehaviorWrapper](./Serenity.Services/AsyncToSyncListBehaviorWrapper.md) | Wraps an [`IListBehaviorAsync`](./Serenity.Services/IListBehaviorAsync.md) implementation and exposes it as an [`IListBehaviorSync`](./Serenity.Services/IListBehaviorSync.md) by blocking on its async methods. This allows synchronous list request handlers to run asynchronous list behaviors. |
| class [AsyncToSyncRetrieveBehaviorWrapper](./Serenity.Services/AsyncToSyncRetrieveBehaviorWrapper.md) | Wraps an [`IRetrieveBehaviorAsync`](./Serenity.Services/IRetrieveBehaviorAsync.md) implementation and exposes it as an [`IRetrieveBehaviorSync`](./Serenity.Services/IRetrieveBehaviorSync.md) by blocking on its async methods. This allows synchronous retrieve request handlers to run asynchronous retrieve behaviors. |
| class [AsyncToSyncSaveBehaviorWrapper](./Serenity.Services/AsyncToSyncSaveBehaviorWrapper.md) | Wraps an [`ISaveBehaviorAsync`](./Serenity.Services/ISaveBehaviorAsync.md) implementation and exposes it as an [`ISaveBehaviorSync`](./Serenity.Services/ISaveBehaviorSync.md) by blocking on its async methods. This allows synchronous save request handlers to run asynchronous save behaviors. |
| class [AsyncToSyncUndeleteBehaviorWrapper](./Serenity.Services/AsyncToSyncUndeleteBehaviorWrapper.md) | Wraps an [`IUndeleteBehaviorAsync`](./Serenity.Services/IUndeleteBehaviorAsync.md) implementation and exposes it as an [`IUndeleteBehaviorSync`](./Serenity.Services/IUndeleteBehaviorSync.md) by blocking on its async methods. This allows synchronous undelete request handlers to run asynchronous undelete behaviors. |
| abstract class [BaseDeleteBehavior](./Serenity.Services/BaseDeleteBehavior.md) | Base class for types implementing [`IDeleteBehaviorSync`](./Serenity.Services/IDeleteBehaviorSync.md) |
| abstract class [BaseDeleteBehaviorAsync](./Serenity.Services/BaseDeleteBehaviorAsync.md) | Base class for types implementing [`IDeleteBehaviorAsync`](./Serenity.Services/IDeleteBehaviorAsync.md) |
| abstract class [BaseListBehavior](./Serenity.Services/BaseListBehavior.md) | Base class for behaviors implementing [`IListBehaviorSync`](./Serenity.Services/IListBehaviorSync.md) |
| abstract class [BaseListBehaviorAsync](./Serenity.Services/BaseListBehaviorAsync.md) | Base class for behaviors implementing [`IListBehaviorAsync`](./Serenity.Services/IListBehaviorAsync.md) |
| class [BaseRepository](./Serenity.Services/BaseRepository.md) | A base class that can be used for repositories that accept a [`IRequestContext`](./Serenity.Services/IRequestContext.md) instance. This repository pattern is not recommended. Prefer defining an individual request handler per service operation (e.g. save, list, retrieve, delete), such as [`BaseRequestHandler`](./Serenity.Services/BaseRequestHandler.md). |
| abstract class [BaseRequestHandler](./Serenity.Services/BaseRequestHandler.md) | An abstract class that can be used as base for request handlers that accept a [`IRequestContext`](./Serenity.Services/IRequestContext.md) instance. |
| abstract class [BaseRetrieveBehavior](./Serenity.Services/BaseRetrieveBehavior.md) | Base class for behaviors implementing [`IRetrieveBehaviorSync`](./Serenity.Services/IRetrieveBehaviorSync.md) |
| abstract class [BaseRetrieveBehaviorAsync](./Serenity.Services/BaseRetrieveBehaviorAsync.md) | Base class for behaviors implementing [`IRetrieveBehaviorAsync`](./Serenity.Services/IRetrieveBehaviorAsync.md) |
| abstract class [BaseSaveBehavior](./Serenity.Services/BaseSaveBehavior.md) | Base class for behaviors implementing [`ISaveBehaviorSync`](./Serenity.Services/ISaveBehaviorSync.md) |
| abstract class [BaseSaveBehaviorAsync](./Serenity.Services/BaseSaveBehaviorAsync.md) | Base class for behaviors implementing [`ISaveBehaviorAsync`](./Serenity.Services/ISaveBehaviorAsync.md) |
| abstract class [BaseSaveDeleteBehavior](./Serenity.Services/BaseSaveDeleteBehavior.md) | Base class for behaviors implementing save and delete behavior interfaces |
| abstract class [BaseSaveDeleteBehaviorAsync](./Serenity.Services/BaseSaveDeleteBehaviorAsync.md) | Base class for behaviors implementing save and delete async behavior interfaces |
| abstract class [BaseUndeleteBehavior](./Serenity.Services/BaseUndeleteBehavior.md) | Base class for types implementing [`IUndeleteBehaviorSync`](./Serenity.Services/IUndeleteBehaviorSync.md) |
| abstract class [BaseUndeleteBehaviorAsync](./Serenity.Services/BaseUndeleteBehaviorAsync.md) | Base class for types implementing [`IUndeleteBehaviorAsync`](./Serenity.Services/IUndeleteBehaviorAsync.md) |
| abstract class [BaseUniqueConstraintSaveBehavior](./Serenity.Services/BaseUniqueConstraintSaveBehavior.md) | Base class for unique constraint save behaviors (e.g. [`UniqueFieldSaveBehavior`](./Serenity.Services/UniqueFieldSaveBehavior.md) and [`UniqueConstraintSaveBehavior`](./Serenity.Services/UniqueConstraintSaveBehavior.md)). Contains the shared query building and validation logic, with virtual hooks so applications can customize how the pre-check query is built, for example to apply row-level (tenant/owner) scoping so the pre-check matches the actual database unique constraint. |
| static class [BehaviorProviderExtensions](./Serenity.Services/BehaviorProviderExtensions.md) | Extension methods for behavior provider |
| class [CaptureLogBehavior](./Serenity.Services/CaptureLogBehavior.md) | Capture log behavior |
| class [CaptureLogConsts](./Serenity.Services/CaptureLogConsts.md) | Contains constants related to the capture logging |
| class [CompanionHandlerTypeAttribute](./Serenity.Services/CompanionHandlerTypeAttribute.md) | Specifies the companion (other mode) handler interface for a request processor interface, e.g. [`ISaveRequestProcessorAsync`](./Serenity.Services/ISaveRequestProcessorAsync.md) as companion of [`ISaveRequestProcessor`](./Serenity.Services/ISaveRequestProcessor.md), together with a wrapper type that adapts a custom handler of the companion interface to this interface. |
| static class [DataValidation](./Serenity.Services/DataValidation.md) | Contains validation related helper methods for service handlers |
| static class [DataValidationTexts](./Serenity.Services/DataValidationTexts.md) |  |
| enum [DateGroupInterval](./Serenity.Services/DateGroupInterval.md) | The interval the values of a date field are grouped by, see [`Interval`](./Serenity.Services/GroupBy/Interval.md). The rows of an interval are one group, whose key is the start of the interval, e.g. the first day of the month. |
| static class [DateGroupIntervalExtensions](./Serenity.Services/DateGroupIntervalExtensions.md) | Extension methods for [`DateGroupInterval`](./Serenity.Services/DateGroupInterval.md) |
| class [DefaultBehaviorFactory](./Serenity.Services/DefaultBehaviorFactory.md) | Default [`IBehaviorFactory`](./Serenity.Services/IBehaviorFactory.md) implementation. |
| class [DefaultBehaviorProvider](./Serenity.Services/DefaultBehaviorProvider.md) | Default implementation for [`IBehaviorProvider`](./Serenity.Services/IBehaviorProvider.md). |
| class [DefaultHandlerActivator](./Serenity.Services/DefaultHandlerActivator.md) | Default implementation of the [`IHandlerActivator`](./Serenity.Services/IHandlerActivator.md). |
| class [DefaultHandlerAttribute](./Serenity.Services/DefaultHandlerAttribute.md) | Specifies that the class this attribute is attached to is the default handler (list, create, delete, update etc.) and should be used by some behaviors like MasterDetailRelationBehavior instead of creating a generic handler. |
| class [DefaultHandlerFactory](./Serenity.Services/DefaultHandlerFactory.md) | Default implementation for the [`IDefaultHandlerFactory`](./Serenity.Services/IDefaultHandlerFactory.md). |
| static class [DefaultHandlerFactoryExtensions](./Serenity.Services/DefaultHandlerFactoryExtensions.md) | Extension methods for [`IDefaultHandlerFactory`](./Serenity.Services/IDefaultHandlerFactory.md) |
| class [DefaultHandlerRegistry](./Serenity.Services/DefaultHandlerRegistry.md) | Default implementation for the [`IDefaultHandlerRegistry`](./Serenity.Services/IDefaultHandlerRegistry.md). |
| class [DefaultImplicitBehaviorRegistry](./Serenity.Services/DefaultImplicitBehaviorRegistry.md) | Default implementation for the [`IImplicitBehaviorRegistry`](./Serenity.Services/IImplicitBehaviorRegistry.md) |
| class [DefaultRequestContext](./Serenity.Services/DefaultRequestContext.md) | Default implementation for a [`IRequestContext`](./Serenity.Services/IRequestContext.md). |
| class [DeleteRequest](./Serenity.Services/DeleteRequest.md) | Service object for delete requests |
| class [DeleteRequestHandler&lt;TRow&gt;](./Serenity.Services/DeleteRequestHandler-1.md) | Base generic class for delete request handlers that use [`DeleteRequest`](./Serenity.Services/DeleteRequest.md) as the request type, and [`DeleteResponse`](./Serenity.Services/DeleteResponse.md) as the response type. |
| class [DeleteRequestHandler&lt;TRow,TDeleteRequest,TDeleteResponse&gt;](./Serenity.Services/DeleteRequestHandler-3.md) | Generic base class for delete request handlers |
| class [DeleteRequestHandlerAsync&lt;TRow&gt;](./Serenity.Services/DeleteRequestHandlerAsync-1.md) | Base generic class for async delete request handlers that use [`DeleteRequest`](./Serenity.Services/DeleteRequest.md) as the request type, and [`DeleteResponse`](./Serenity.Services/DeleteResponse.md) as the response type. |
| class [DeleteRequestHandlerAsync&lt;TRow,TDeleteRequest,TDeleteResponse&gt;](./Serenity.Services/DeleteRequestHandlerAsync-3.md) | Generic base class for asynchronous delete request handlers |
| abstract class [DeleteRequestHandlerBase&lt;TRow,TDeleteRequest,TDeleteResponse&gt;](./Serenity.Services/DeleteRequestHandlerBase-3.md) | Abstract base class for delete request handlers that share state and mode neutral helper methods between synchronous and asynchronous delete request handlers. |
| class [DeleteResponse](./Serenity.Services/DeleteResponse.md) | The response object returned from a delete service |
| class [DisplayOrderFilterHelper](./Serenity.Services/DisplayOrderFilterHelper.md) | Display order related helper methods |
| class [EntityQueryAttribute](./Serenity.Services/EntityQueryAttribute.md) | Specifies how an entity is read when it is used as a source of another query, e.g. by an entity query of a data source, or that it can't be used so. See [`EntityQueryMode`](./Serenity.Services/EntityQueryMode.md). |
| enum [EntityQueryMode](./Serenity.Services/EntityQueryMode.md) | Specifies how an entity is read when it is used as a source of another query, e.g. by an entity query of a data source, see [`EntityQueryAttribute`](./Serenity.Services/EntityQueryAttribute.md). Each mode decides which filters of the application apply, e.g. those limiting the rows to a tenant or the user's own records. |
| class [GenericHandlerTypeAttribute](./Serenity.Services/GenericHandlerTypeAttribute.md) | Assigns the generic handler type (e.g. [`SaveRequestHandler`](./Serenity.Services/SaveRequestHandler-1.md) for a handler interface (like [`ISaveRequestHandler`](./Serenity.Services/ISaveRequestHandler.md)). |
| class [GroupBy](./Serenity.Services/GroupBy.md) | A field the rows a list request matches are grouped by, for the aggregates of each group, see [`GroupBy`](./Serenity.Services/ListRequest/GroupBy.md). |
| interface [IBehaviorFactory](./Serenity.Services/IBehaviorFactory.md) | Behavior factory abstraction |
| interface [IBehaviorProvider](./Serenity.Services/IBehaviorProvider.md) | Interface abstraction for behavior provider which resolves list of behavior instances of a specified type, like [`ISaveBehavior`](./Serenity.Services/ISaveBehavior.md) etc. |
| interface [ICreateHandler&lt;TRow&gt;](./Serenity.Services/ICreateHandler-1.md) | Interface for create request handlers |
| interface [ICreateHandler&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/ICreateHandler-3.md) | Interface for create request handlers with custom request / response types. |
| interface [ICreateHandlerAsync&lt;TRow&gt;](./Serenity.Services/ICreateHandlerAsync-1.md) | Interface for async create request handlers that use [`SaveRequest`](./Serenity.Services/SaveRequest-1.md) as the request type, and [`SaveResponse`](./Serenity.Services/SaveResponse.md) as the response type. |
| interface [ICreateHandlerAsync&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/ICreateHandlerAsync-3.md) | Abstraction for create request handlers with an async Create method. |
| interface [IDefaultHandlerFactory](./Serenity.Services/IDefaultHandlerFactory.md) | Interface to get a new instance of a default request handler, given its row type and the handler interface. |
| interface [IDefaultHandlerRegistry](./Serenity.Services/IDefaultHandlerRegistry.md) | Abstraction for the registry that contains default handler types. |
| interface [IDeleteBehavior](./Serenity.Services/IDeleteBehavior.md) | Marker interface for delete behaviors that can be used as a mixin within a DeleteRequestHandler lifecycle. |
| interface [IDeleteBehaviorAsync](./Serenity.Services/IDeleteBehaviorAsync.md) | An asynchronous delete behavior that can be used as a mixin within a DeleteRequestHandlerAsync lifecycle |
| interface [IDeleteBehaviorSync](./Serenity.Services/IDeleteBehaviorSync.md) | A synchronous delete behavior that can be used as a mixin within a DeleteRequestHandler lifecycle |
| interface [IDeleteExceptionBehavior](./Serenity.Services/IDeleteExceptionBehavior.md) | This is an extension for delete behaviors that should be called for exceptions that occur during delete. It could be useful to preview the exception and raise another exception for FK / PK database errors etc. |
| interface [IDeleteHandler&lt;TRow&gt;](./Serenity.Services/IDeleteHandler-1.md) | Interface for delete request handlers that use [`DeleteRequest`](./Serenity.Services/DeleteRequest.md) as request, and [`DeleteResponse`](./Serenity.Services/DeleteResponse.md) as response types. |
| interface [IDeleteHandler&lt;TRow,TDeleteRequest,TDeleteResponse&gt;](./Serenity.Services/IDeleteHandler-3.md) | Interface for delete request handlers with custom delete request / response types. |
| interface [IDeleteHandlerAsync&lt;TRow&gt;](./Serenity.Services/IDeleteHandlerAsync-1.md) | Interface for async delete request handlers that use [`DeleteRequest`](./Serenity.Services/DeleteRequest.md) as request, and [`DeleteResponse`](./Serenity.Services/DeleteResponse.md) as response types. |
| interface [IDeleteHandlerAsync&lt;TRow,TDeleteRequest,TDeleteResponse&gt;](./Serenity.Services/IDeleteHandlerAsync-3.md) | Interface for async delete request handlers with custom delete request / response types. |
| interface [IDeleteRequestHandler](./Serenity.Services/IDeleteRequestHandler.md) | Represents a DeleteRequestHandler. Is used with DeleteBehavior objects. |
| interface [IDeleteRequestProcessor](./Serenity.Services/IDeleteRequestProcessor.md) | Abstraction for delete request handlers with a Process method. |
| interface [IDeleteRequestProcessorAsync](./Serenity.Services/IDeleteRequestProcessorAsync.md) | Abstraction for delete request handlers with an async Process method. |
| interface [IFieldBehavior](./Serenity.Services/IFieldBehavior.md) | Represents a request handler behavior that is targeted to a field. |
| interface [IHandlerActivator](./Serenity.Services/IHandlerActivator.md) | Abstraction for request handler activator, that is used to create instances of a handler type. |
| interface [IHasHandlerSettings](./Serenity.Services/IHasHandlerSettings.md) | Optional capability for an [`IRequestContext`](./Serenity.Services/IRequestContext.md) implementation to provide [`RequestHandlerSettings`](./Serenity.Services/RequestHandlerSettings.md). When the context does not implement this interface, [`Default`](./Serenity.Services/RequestHandlerSettings/Default.md) is used. |
| interface [IImplicitBehavior](./Serenity.Services/IImplicitBehavior.md) | An implicit behavior is a request handler behavior (save/list/retrieve/delete etc.) which can be implicitly activated for a row type without explicitly attached to that row type. |
| interface [IImplicitBehaviorRegistry](./Serenity.Services/IImplicitBehaviorRegistry.md) | An interface to query list of implicit behaviors registered through the dependency resolver. Implicit behaviors are automatically activated behaviors by querying via their ActivateFor method. See [`IImplicitBehavior`](./Serenity.Services/IImplicitBehavior.md) |
| interface [IIncludeExcludeColumns](./Serenity.Services/IIncludeExcludeColumns.md) | Abstraction for service objects containing include / exclude column sets. See [`ListRequest`](./Serenity.Services/ListRequest.md) and [`RetrieveRequest`](./Serenity.Services/RetrieveRequest.md). |
| interface [IListBehavior](./Serenity.Services/IListBehavior.md) | Marker interface for list behaviors that can be used as a mixin within a ListRequestHandler lifecycle. |
| interface [IListBehaviorAsync](./Serenity.Services/IListBehaviorAsync.md) | An asynchronous list behavior that can be used as a mixin within a ListRequestHandlerAsync lifecycle |
| interface [IListBehaviorSync](./Serenity.Services/IListBehaviorSync.md) | A synchronous list behavior that can be used as a mixin within a ListRequestHandler lifecycle |
| interface [IListExceptionBehavior](./Serenity.Services/IListExceptionBehavior.md) | This is an extension for list behaviors that should be called for exceptions that occur during list. It could be useful to preview the exception and raise another exception for JSON serialization errors etc. |
| interface [IListHandler&lt;TRow&gt;](./Serenity.Services/IListHandler-1.md) | Interface for list request handlers |
| interface [IListHandler&lt;TRow,TListRequest&gt;](./Serenity.Services/IListHandler-2.md) | Interface for list request handlers with a custom list request type. |
| interface [IListHandler&lt;TRow,TListRequest,TListResponse&gt;](./Serenity.Services/IListHandler-3.md) | Interface for list request handlers with custom list request / response types. |
| interface [IListHandlerAsync&lt;TRow&gt;](./Serenity.Services/IListHandlerAsync-1.md) | Interface for async list request handlers that use [`ListRequest`](./Serenity.Services/ListRequest.md) as request, and [`ListResponse`](./Serenity.Services/ListResponse-1.md) as response types. |
| interface [IListHandlerAsync&lt;TRow,TListRequest&gt;](./Serenity.Services/IListHandlerAsync-2.md) | Interface for async list request handlers with a custom list request type. |
| interface [IListHandlerAsync&lt;TRow,TListRequest,TListResponse&gt;](./Serenity.Services/IListHandlerAsync-3.md) | Interface for async list request handlers with custom list request / response types. |
| interface [IListMapFieldExpressionBehavior](./Serenity.Services/IListMapFieldExpressionBehavior.md) | An extension for list behaviors that can map fields to custom expressions within a ListRequestHandler lifecycle. Note that the first behavior that returns a non-null value will be used. |
| interface [IListQueryCapture](./Serenity.Services/IListQueryCapture.md) | Implemented by list handlers that can build the query they would execute for a request without executing it, to use it as a source of another query. Use [`GetQueryCapture`](./Serenity.Services/ListQueryCaptureExtensions/GetQueryCapture.md) to find this capability through a list request processor, which may be a sync / async wrapper. |
| interface [IListQueryCaptureAsync](./Serenity.Services/IListQueryCaptureAsync.md) | Implemented by async list handlers that can build the query they would execute for a request without executing it, to use it as a source of another query. Use [`GetQueryCapture`](./Serenity.Services/ListQueryCaptureExtensions/GetQueryCapture.md) to find this capability through a list request processor, which may be a sync / async wrapper. |
| interface [IListRequestHandler](./Serenity.Services/IListRequestHandler.md) | Represents a ListRequestHandler. Is used with ListBehavior objects. |
| interface [IListRequestProcessor](./Serenity.Services/IListRequestProcessor.md) | Abstraction for list request handlers with a Process method. |
| interface [IListRequestProcessorAsync](./Serenity.Services/IListRequestProcessorAsync.md) | Abstraction for list request handlers with an async Process method. |
| interface [IListResponse](./Serenity.Services/IListResponse.md) | The interface for list response. This is used to easily access list response members as the [`ListResponse`](./Serenity.Services/ListResponse-1.md) class itself is generic. |
| interface [IRequestContext](./Serenity.Services/IRequestContext.md) | A service request context abstraction containing services that are mostly used by all service handler types. This is a type similar to the HttpContext but is specialized for service handlers. |
| interface [IRequestEndBehavior](./Serenity.Services/IRequestEndBehavior.md) | This is an extension for save, delete and undelete behaviors that should be called when the handler ends, whatever the reason. It is useful for behaviors that keep something about a handler while it runs, e.g. in the unit of work. |
| interface [IRequestHandler&lt;TRow&gt;](./Serenity.Services/IRequestHandler-1.md) | Marker interface for request handlers that operate on a specific entity type. |
| interface [IRequestHandler&lt;TRow,TRequest,TResponse&gt;](./Serenity.Services/IRequestHandler-3.md) | Marker interface for request handlers that operate on a specific entity type, request type and a response type. |
| interface [IRequestType&lt;TRequestType&gt;](./Serenity.Services/IRequestType-1.md) | Interface to access the request type of a request handler |
| interface [IResponseType&lt;TResponseType&gt;](./Serenity.Services/IResponseType-1.md) | Interface to access the response type of a request handler |
| interface [IRetrieveBehavior](./Serenity.Services/IRetrieveBehavior.md) | Marker interface for retrieve behaviors that can be used as a mixin within a RetrieveRequestHandler lifecycle. |
| interface [IRetrieveBehaviorAsync](./Serenity.Services/IRetrieveBehaviorAsync.md) | An asynchronous retrieve behavior that can be used as a mixin within a RetrieveRequestHandlerAsync lifecycle |
| interface [IRetrieveBehaviorSync](./Serenity.Services/IRetrieveBehaviorSync.md) | A synchronous retrieve behavior that can be used as a mixin within a RetrieveRequestHandler lifecycle |
| interface [IRetrieveExceptionBehavior](./Serenity.Services/IRetrieveExceptionBehavior.md) | This is an extension for retrieve behaviors that should be called for exceptions that occur during retrieve. It could be useful to preview the exception and raise another exception for JSON serialization errors etc. |
| interface [IRetrieveHandler&lt;TRow&gt;](./Serenity.Services/IRetrieveHandler-1.md) | Interface for retrieve request handlers. |
| interface [IRetrieveHandler&lt;TRow,TRetrieveRequest,TRetrieveResponse&gt;](./Serenity.Services/IRetrieveHandler-3.md) | Interface for retrieve request handlers with custom retrieve request / response types. |
| interface [IRetrieveHandlerAsync&lt;TRow&gt;](./Serenity.Services/IRetrieveHandlerAsync-1.md) | Interface for async retrieve request handlers that use [`RetrieveRequest`](./Serenity.Services/RetrieveRequest.md) as request, and [`RetrieveResponse`](./Serenity.Services/RetrieveResponse-1.md) as response types. |
| interface [IRetrieveHandlerAsync&lt;TRow,TRetrieveRequest,TRetrieveResponse&gt;](./Serenity.Services/IRetrieveHandlerAsync-3.md) | Interface for async retrieve request handlers with custom retrieve request / response types. |
| interface [IRetrieveRequestHandler](./Serenity.Services/IRetrieveRequestHandler.md) | Represents a RetrieveRequestHandler. Is used with RetrieveBehavior objects. |
| interface [IRetrieveRequestProcessor](./Serenity.Services/IRetrieveRequestProcessor.md) | Abstraction for retrieve request handlers with a Process method. |
| interface [IRetrieveRequestProcessorAsync](./Serenity.Services/IRetrieveRequestProcessorAsync.md) | Abstraction for retrieve request handlers with an async Process method. |
| interface [IRetrieveResponse](./Serenity.Services/IRetrieveResponse.md) | Interface for a [`RetrieveResponse`](./Serenity.Services/RetrieveResponse-1.md). As the RetrieveResponse itself is generic, this allows easier access to its members. |
| interface [ISaveBehavior](./Serenity.Services/ISaveBehavior.md) | Marker interface for save behaviors that can be used as a mixin within a SaveRequestHandler lifecycle. |
| interface [ISaveBehaviorAsync](./Serenity.Services/ISaveBehaviorAsync.md) | An asynchronous save behavior that can be used as a mixin within a SaveRequestHandlerAsync lifecycle |
| interface [ISaveBehaviorSync](./Serenity.Services/ISaveBehaviorSync.md) | A synchronous save behavior that can be used as a mixin within a SaveRequestHandler lifecycle |
| interface [ISaveExceptionBehavior](./Serenity.Services/ISaveExceptionBehavior.md) | This is an extension for save behaviors that should be called for exceptions that occur during save. It could be useful to preview the exception and raise another exception for FK / PK database errors etc. |
| interface [ISaveHandler&lt;TRow&gt;](./Serenity.Services/ISaveHandler-1.md) | Interface for save request handlers |
| interface [ISaveHandler&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/ISaveHandler-3.md) | Interface for save request handlers with custom request / response types. |
| interface [ISaveHandlerAsync&lt;TRow&gt;](./Serenity.Services/ISaveHandlerAsync-1.md) | Interface for async save request handlers that use [`SaveRequest`](./Serenity.Services/SaveRequest-1.md) as the request type, and [`SaveResponse`](./Serenity.Services/SaveResponse.md) as the response type. |
| interface [ISaveHandlerAsync&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/ISaveHandlerAsync-3.md) | Interface for async save request handlers with custom request / response types. |
| interface [ISaveRequest](./Serenity.Services/ISaveRequest.md) | Interface for a [`SaveRequest`](./Serenity.Services/SaveRequest-1.md). As the SaveRequest itself is generic, this allows easier access to its members. |
| interface [ISaveRequestHandler](./Serenity.Services/ISaveRequestHandler.md) | Represents a SaveRequestHandler. Is used with SaveBehavior objects. |
| interface [ISaveRequestProcessor](./Serenity.Services/ISaveRequestProcessor.md) | Abstraction for save request handlers with a Process method. |
| interface [ISaveRequestProcessorAsync](./Serenity.Services/ISaveRequestProcessorAsync.md) | Abstraction for save request handlers with an async Process method. |
| interface [IUndeleteBehavior](./Serenity.Services/IUndeleteBehavior.md) | Marker interface for undelete behaviors that can be used as a mixin within a UndeleteRequestHandler lifecycle. |
| interface [IUndeleteBehaviorAsync](./Serenity.Services/IUndeleteBehaviorAsync.md) | An asynchronous undelete behavior that can be used as a mixin within a UndeleteRequestHandlerAsync lifecycle |
| interface [IUndeleteBehaviorSync](./Serenity.Services/IUndeleteBehaviorSync.md) | A synchronous undelete behavior that can be used as a mixin within a UndeleteRequestHandler lifecycle |
| interface [IUndeleteExceptionBehavior](./Serenity.Services/IUndeleteExceptionBehavior.md) | This is an extension for undelete behaviors that should be called for exceptions that occur during delete. It could be useful to preview the exception and raise another exception for FK / PK database errors etc. |
| interface [IUndeleteHandler&lt;TRow&gt;](./Serenity.Services/IUndeleteHandler-1.md) | Interface for undelete request handlers that use [`UndeleteRequest`](./Serenity.Services/UndeleteRequest.md) as request, and [`UndeleteResponse`](./Serenity.Services/UndeleteResponse.md) as response types. |
| interface [IUndeleteHandler&lt;TRow,TUndeleteRequest,TUndeleteResponse&gt;](./Serenity.Services/IUndeleteHandler-3.md) | Interface for undelete request handlers with custom undelete request / response types. |
| interface [IUndeleteHandlerAsync&lt;TRow&gt;](./Serenity.Services/IUndeleteHandlerAsync-1.md) | Interface for async undelete request handlers that use [`UndeleteRequest`](./Serenity.Services/UndeleteRequest.md) as request, and [`UndeleteResponse`](./Serenity.Services/UndeleteResponse.md) as response types. |
| interface [IUndeleteHandlerAsync&lt;TRow,TUndeleteRequest,TUndeleteResponse&gt;](./Serenity.Services/IUndeleteHandlerAsync-3.md) | Interface for async undelete request handlers with custom undelete request / response types. |
| interface [IUndeleteRequestHandler](./Serenity.Services/IUndeleteRequestHandler.md) | Represents a UndeleteRequestHandler. Is used with UndeleteBehavior objects. |
| interface [IUndeleteRequestProcessor](./Serenity.Services/IUndeleteRequestProcessor.md) | Abstraction for undelete request handlers with a Process method. |
| interface [IUndeleteRequestProcessorAsync](./Serenity.Services/IUndeleteRequestProcessorAsync.md) | Abstraction for undelete request handlers with an async Process method. |
| interface [IUpdateHandler&lt;TRow&gt;](./Serenity.Services/IUpdateHandler-1.md) | Interface for update request handlers |
| interface [IUpdateHandler&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/IUpdateHandler-3.md) | Interface for update request handlers with custom request / response types. |
| interface [IUpdateHandlerAsync&lt;TRow&gt;](./Serenity.Services/IUpdateHandlerAsync-1.md) | Interface for async update request handlers that use [`SaveRequest`](./Serenity.Services/SaveRequest-1.md) as the request type, and [`SaveResponse`](./Serenity.Services/SaveResponse.md) as the response type. |
| interface [IUpdateHandlerAsync&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/IUpdateHandlerAsync-3.md) | Abstraction for update request handlers with an async Update method. |
| interface [IWrappedBehavior](./Serenity.Services/IWrappedBehavior.md) | Interface for behaviors that wrap another behavior to adapt it between synchronous and asynchronous variants. Exposes the inner behavior so framework code can check whether it implements additional interfaces (e.g. [`ISaveExceptionBehavior`](./Serenity.Services/ISaveExceptionBehavior.md)). |
| class [JsonServiceClient](./Serenity.Services/JsonServiceClient.md) | A JSON service client implementation |
| class [JsonSortByConverter](./Serenity.Services/JsonSortByConverter.md) | Serialize/deserialize a SortBy object as string |
| class [LinkingSetRelationBehavior](./Serenity.Services/LinkingSetRelationBehavior.md) | Behavior class that handles [`LinkingSetRelationAttribute`](./Serenity.Data.Mapping/LinkingSetRelationAttribute.md). |
| enum [ListExecutionMode](./Serenity.Services/ListExecutionMode.md) | Specifies why a list request handler is being executed. Handlers and list behaviors can check it through [`ExecutionMode`](./Serenity.Services/IListRequestHandler/ExecutionMode.md) and act differently, or refuse, when they are not executed to return rows to a list request. |
| static class [ListQueryCaptureExtensions](./Serenity.Services/ListQueryCaptureExtensions.md) | Extensions to find the query capture capability of list handlers. |
| class [ListRequest](./Serenity.Services/ListRequest.md) | The request model for a List service. |
| class [ListRequestHandler&lt;TRow&gt;](./Serenity.Services/ListRequestHandler-1.md) | Base generic class for list request handlers that use [`ListRequest`](./Serenity.Services/ListRequest.md) as the request type, and [`ListResponse`](./Serenity.Services/ListResponse-1.md) as the response type. |
| class [ListRequestHandler&lt;TRow,TListRequest&gt;](./Serenity.Services/ListRequestHandler-2.md) | Base generic class for list request handlers that use a custom list request as the request type, and [`ListResponse`](./Serenity.Services/ListResponse-1.md) as the response type. |
| class [ListRequestHandler&lt;TRow,TListRequest,TListResponse&gt;](./Serenity.Services/ListRequestHandler-3.md) | Generic base class for list request handlers |
| class [ListRequestHandlerAsync&lt;TRow&gt;](./Serenity.Services/ListRequestHandlerAsync-1.md) | Base generic class for async list request handlers that use [`ListRequest`](./Serenity.Services/ListRequest.md) as the request type, and [`ListResponse`](./Serenity.Services/ListResponse-1.md) as the response type. |
| class [ListRequestHandlerAsync&lt;TRow,TListRequest,TListResponse&gt;](./Serenity.Services/ListRequestHandlerAsync-3.md) | Generic base class for asynchronous list request handlers |
| abstract class [ListRequestHandlerBase&lt;TRow,TListRequest,TListResponse&gt;](./Serenity.Services/ListRequestHandlerBase-3.md) | Abstract base class for list request handlers that share state and mode neutral helper methods between synchronous and asynchronous list request handlers. |
| class [ListRequestPagingParams](./Serenity.Services/ListRequestPagingParams.md) | Parameters that describe how a list query should be paged, including whether the total record count is required. Used by [`ApplyPagingParams`](./Serenity.Services/ServiceQueryHelper/ApplyPagingParams.md). |
| class [ListRequestPagingState](./Serenity.Services/ListRequestPagingState.md) | Describes the paging strategy selected for a list request, as returned by [`ApplyPagingParams`](./Serenity.Services/ServiceQueryHelper/ApplyPagingParams.md). |
| class [ListResponse&lt;T&gt;](./Serenity.Services/ListResponse-1.md) | The response model for a list service. |
| class [LocalizationBehavior](./Serenity.Services/LocalizationBehavior.md) | Behavior for handling localizable rows / properties. |
| static class [LocalizationRowTranslations](./Serenity.Services/LocalizationRowTranslations.md) | Replaces the fields of rows with a [`LocalizationRowAttribute`](./Serenity.Data/LocalizationRowAttribute.md) that were loaded without the list handler, e.g. by a lookup script, with their translations in the localization table of the row, like [`ApplyTranslations`](./Serenity.Data/DataTranslationStore/ApplyTranslations.md) does for the rows with a [`SharedLocalizationAttribute`](./Serenity.Data/SharedLocalizationAttribute.md). |
| class [MasterDetailRelationBehavior](./Serenity.Services/MasterDetailRelationBehavior.md) | Behavior class that handles [`MasterDetailRelationAttribute`](./Serenity.Data.Mapping/MasterDetailRelationAttribute.md). |
| static class [RequestHandlerExtensions](./Serenity.Services/RequestHandlerExtensions.md) | Contains extension methods to create request / response types for a request handler instance |
| class [RequestHandlerSettings](./Serenity.Services/RequestHandlerSettings.md) | Contains settings that are applied to request handlers. Bound from the `RequestHandlerSettings` section in appsettings.json when available. |
| enum [RetrieveColumnSelection](./Serenity.Services/RetrieveColumnSelection.md) | The group of columns to retrieve |
| class [RetrieveRequest](./Serenity.Services/RetrieveRequest.md) | The request model for a Retrieve service |
| class [RetrieveRequestHandler&lt;TRow&gt;](./Serenity.Services/RetrieveRequestHandler-1.md) | Base generic class for retrieve request handlers that use [`RetrieveRequest`](./Serenity.Services/RetrieveRequest.md) as the request type, and [`RetrieveResponse`](./Serenity.Services/RetrieveResponse-1.md) as the response type. |
| class [RetrieveRequestHandler&lt;TRow,TRetrieveRequest,TRetrieveResponse&gt;](./Serenity.Services/RetrieveRequestHandler-3.md) | Generic base class for retrieve request handlers |
| class [RetrieveRequestHandlerAsync&lt;TRow&gt;](./Serenity.Services/RetrieveRequestHandlerAsync-1.md) | Base generic class for async retrieve request handlers that use [`RetrieveRequest`](./Serenity.Services/RetrieveRequest.md) as the request type, and [`RetrieveResponse`](./Serenity.Services/RetrieveResponse-1.md) as the response type. |
| class [RetrieveRequestHandlerAsync&lt;TRow,TRetrieveRequest,TRetrieveResponse&gt;](./Serenity.Services/RetrieveRequestHandlerAsync-3.md) | Generic base class for asynchronous retrieve request handlers |
| abstract class [RetrieveRequestHandlerBase&lt;TRow,TRetrieveRequest,TRetrieveResponse&gt;](./Serenity.Services/RetrieveRequestHandlerBase-3.md) | Abstract base class for retrieve request handlers that share state and mode neutral helper methods between synchronous and asynchronous retrieve request handlers. |
| class [RetrieveResponse&lt;T&gt;](./Serenity.Services/RetrieveResponse-1.md) | The service response model for a Retrieve service |
| class [SaveRequest&lt;TEntity&gt;](./Serenity.Services/SaveRequest-1.md) | The service model for a Save (Create / Update) service. |
| class [SaveRequestHandler&lt;TRow&gt;](./Serenity.Services/SaveRequestHandler-1.md) | Base generic class for save request handlers that use [`SaveRequest`](./Serenity.Services/SaveRequest-1.md) as the request type, and [`SaveResponse`](./Serenity.Services/SaveResponse.md) as the response type. |
| class [SaveRequestHandler&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/SaveRequestHandler-3.md) | Generic base class for save request handlers |
| class [SaveRequestHandlerAsync&lt;TRow&gt;](./Serenity.Services/SaveRequestHandlerAsync-1.md) | Base generic class for async save request handlers that use [`SaveRequest`](./Serenity.Services/SaveRequest-1.md) as the request type, and [`SaveResponse`](./Serenity.Services/SaveResponse.md) as the response type. |
| class [SaveRequestHandlerAsync&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/SaveRequestHandlerAsync-3.md) | Generic base class for asynchronous save request handlers |
| abstract class [SaveRequestHandlerBase&lt;TRow,TSaveRequest,TSaveResponse&gt;](./Serenity.Services/SaveRequestHandlerBase-3.md) | Abstract base class for save request handlers that share state and mode neutral helper methods between synchronous and asynchronous save request handlers. |
| enum [SaveRequestType](./Serenity.Services/SaveRequestType.md) | Save request type for save request processors. |
| class [SaveResponse](./Serenity.Services/SaveResponse.md) | The response model for a Save service |
| class [ServiceError](./Serenity.Services/ServiceError.md) | The error object model returned from a service |
| static class [ServiceHelper](./Serenity.Services/ServiceHelper.md) | Contains some helper methods for service handlers |
| static class [ServiceQueryHelper](./Serenity.Services/ServiceQueryHelper.md) | Contains static helper methods for service handler queries. |
| class [ServiceRequest](./Serenity.Services/ServiceRequest.md) | The base request object model for all service requests. Your custom request objects should all derive from this type. |
| class [ServiceResponse](./Serenity.Services/ServiceResponse.md) | The base service response object model for all service response types. Your custom response objects should derive from this class. |
| class [SharedLocalizationBehavior](./Serenity.Services/SharedLocalizationBehavior.md) | Behavior for the rows with a [`SharedLocalizationAttribute`](./Serenity.Data/SharedLocalizationAttribute.md), whose translations are in the shared [`DataTranslationTable`](./Serenity.Data/DataTranslationTable.md): returns them on retrieve when the request includes the "Localizations" column, saves the ones in `SaveRequest.Localizations`, and removes them when a record is deleted, unless it is soft deleted. |
| class [SortBy](./Serenity.Services/SortBy.md) | A sort column. In JSON this is deserialized from strings in the format "field" or "field desc" |
| class [SyncToAsyncDeleteBehaviorWrapper](./Serenity.Services/SyncToAsyncDeleteBehaviorWrapper.md) | Wraps an [`IDeleteBehaviorSync`](./Serenity.Services/IDeleteBehaviorSync.md) implementation and exposes it as an [`IDeleteBehaviorAsync`](./Serenity.Services/IDeleteBehaviorAsync.md). This allows asynchronous delete request handlers to run synchronous delete behaviors. |
| class [SyncToAsyncListBehaviorWrapper](./Serenity.Services/SyncToAsyncListBehaviorWrapper.md) | Wraps an [`IListBehaviorSync`](./Serenity.Services/IListBehaviorSync.md) implementation and exposes it as an [`IListBehaviorAsync`](./Serenity.Services/IListBehaviorAsync.md). This allows asynchronous list request handlers to run synchronous list behaviors. |
| class [SyncToAsyncRetrieveBehaviorWrapper](./Serenity.Services/SyncToAsyncRetrieveBehaviorWrapper.md) | Wraps an [`IRetrieveBehaviorSync`](./Serenity.Services/IRetrieveBehaviorSync.md) implementation and exposes it as an [`IRetrieveBehaviorAsync`](./Serenity.Services/IRetrieveBehaviorAsync.md). This allows asynchronous retrieve request handlers to run synchronous retrieve behaviors. |
| class [SyncToAsyncSaveBehaviorWrapper](./Serenity.Services/SyncToAsyncSaveBehaviorWrapper.md) | Wraps an [`ISaveBehaviorSync`](./Serenity.Services/ISaveBehaviorSync.md) implementation and exposes it as an [`ISaveBehaviorAsync`](./Serenity.Services/ISaveBehaviorAsync.md). This allows asynchronous save request handlers to run synchronous save behaviors. |
| class [SyncToAsyncUndeleteBehaviorWrapper](./Serenity.Services/SyncToAsyncUndeleteBehaviorWrapper.md) | Wraps an [`IUndeleteBehaviorSync`](./Serenity.Services/IUndeleteBehaviorSync.md) implementation and exposes it as an [`IUndeleteBehaviorAsync`](./Serenity.Services/IUndeleteBehaviorAsync.md). This allows asynchronous undelete request handlers to run synchronous undelete behaviors. |
| static class [TreeOrdering](./Serenity.Services/TreeOrdering.md) | Tree based sorting helper. E.g. in a tree, a node's parents should come before itself. Such an ordering is not easy in SQL so we use this helper to do ordering client side. |
| static class [TwoLevelCacheInvalidationExtensions](./Serenity.Services/TwoLevelCacheInvalidationExtensions.md) | Contains helper methods for two level cache invalidation |
| class [UndeleteRequest](./Serenity.Services/UndeleteRequest.md) | The request model for an undelete service |
| class [UndeleteRequestHandler&lt;TRow&gt;](./Serenity.Services/UndeleteRequestHandler-1.md) | Base generic class for undelete request handlers that use [`UndeleteRequest`](./Serenity.Services/UndeleteRequest.md) as the request type, and [`UndeleteResponse`](./Serenity.Services/UndeleteResponse.md) as the response type. |
| class [UndeleteRequestHandler&lt;TRow,TUndeleteRequest,TUndeleteResponse&gt;](./Serenity.Services/UndeleteRequestHandler-3.md) | Generic base class for undelete request handlers |
| class [UndeleteRequestHandlerAsync&lt;TRow&gt;](./Serenity.Services/UndeleteRequestHandlerAsync-1.md) | Base generic class for async undelete request handlers that use [`UndeleteRequest`](./Serenity.Services/UndeleteRequest.md) as the request type, and [`UndeleteResponse`](./Serenity.Services/UndeleteResponse.md) as the response type. |
| class [UndeleteRequestHandlerAsync&lt;TRow,TUndeleteRequest,TUndeleteResponse&gt;](./Serenity.Services/UndeleteRequestHandlerAsync-3.md) | Generic base class for asynchronous undelete request handlers |
| abstract class [UndeleteRequestHandlerBase&lt;TRow,TUndeleteRequest,TUndeleteResponse&gt;](./Serenity.Services/UndeleteRequestHandlerBase-3.md) | Abstract base class for undelete request handlers that share state and mode neutral helper methods between synchronous and asynchronous undelete request handlers. |
| class [UndeleteResponse](./Serenity.Services/UndeleteResponse.md) | The response model for an undelete service |
| class [UniqueConstraintSaveBehavior](./Serenity.Services/UniqueConstraintSaveBehavior.md) | Behavior that handles [`UniqueConstraintAttribute`](./Serenity.Data.Mapping/UniqueConstraintAttribute.md) on a row. It checks each unique constraint before save (unless [`CheckBeforeSave`](./Serenity.Data.Mapping/UniqueConstraintAttribute/CheckBeforeSave.md) is disabled) by running an existence query. Override [`BuildUniqueConstraintQuery`](./Serenity.Services/BaseUniqueConstraintSaveBehavior/BuildUniqueConstraintQuery.md) in a derived behavior, or add your own behavior and set [`DisableDefaultBehavior`](./Serenity.Data.Mapping/UniqueConstraintAttribute/DisableDefaultBehavior.md), to customize or replace the pre-check. |
| class [UniqueFieldSaveBehavior](./Serenity.Services/UniqueFieldSaveBehavior.md) | Behavior that handles [`UniqueAttribute`](./Serenity.Data.Mapping/UniqueAttribute.md) on a single field. It checks the unique constraint before save (unless [`CheckBeforeSave`](./Serenity.Data.Mapping/UniqueAttribute/CheckBeforeSave.md) is disabled) by running an existence query. Override [`BuildUniqueConstraintQuery`](./Serenity.Services/BaseUniqueConstraintSaveBehavior/BuildUniqueConstraintQuery.md) in a derived behavior, or add your own behavior and set [`DisableDefaultBehavior`](./Serenity.Data.Mapping/UniqueAttribute/DisableDefaultBehavior.md) on the field, to customize or replace the pre-check. |
| class [UpdatableExtensionBehavior](./Serenity.Services/UpdatableExtensionBehavior.md) | Behavior that handles [`UpdatableExtensionAttribute`](./Serenity.Data.Mapping/UpdatableExtensionAttribute.md). |
| class [UpdateInsertLogBehavior](./Serenity.Services/UpdateInsertLogBehavior.md) | Behavior class that handles assignment of relevant fields for rows with [`IInsertLogRow`](./Serenity.Data/IInsertLogRow.md) and [`IUpdateLogRow`](./Serenity.Data/IUpdateLogRow.md) interfaces |
| class [UploadedFile](./Serenity.Services/UploadedFile.md) | Uploaded file item which is used by multiple upload editors to store file information in a string field as JSON array. |
| class [ValidateParentBehavior](./Serenity.Services/ValidateParentBehavior.md) | Validation behavior for rows that have a parent record via [`IParentIdRow`](./Serenity.Data/IParentIdRow.md) interface. |
| class [ValidationServiceProvider](./Serenity.Services/ValidationServiceProvider.md) | The services of the ValidationContext a validation rule is checked in by a request handler: its own ones first, e.g. the connection in its transaction and the localizer of the request, then the ones of the request, when the request context gives them, see IServiceProviderAccessor. |

## Serenity.Services.SqlErrors namespace

| public type | description |
| --- | --- |
| class [DefaultSqlErrorExtractor](./Serenity.Services.SqlErrors/DefaultSqlErrorExtractor.md) | Default [`ISqlErrorExtractor`](./Serenity.Services.SqlErrors/ISqlErrorExtractor.md) that recognizes primary key, unique, foreign key and not null constraint violations for common database providers without referencing any provider specific package. |
| class [HumanizeSqlExceptionBehavior](./Serenity.Services.SqlErrors/HumanizeSqlExceptionBehavior.md) | Implicit save/delete/undelete behavior that converts recognized database constraint violations (primary key, unique, foreign key, not null) into localized ValidationErrors using [`ISqlErrorExtractor`](./Serenity.Services.SqlErrors/ISqlErrorExtractor.md) and [`ToString`](./Serenity.Services.SqlErrors/SqlErrorInfo/ToString.md) instead of letting the raw provider exception surface as a server error. |
| interface [ISqlErrorExtractor](./Serenity.Services.SqlErrors/ISqlErrorExtractor.md) | Extracts constraint violation information from a database exception. Implementations may be registered as a singleton to customize how primary key, unique, foreign key and not null violations are recognized and described for a specific database provider. |
| enum [SqlErrorConstraintType](./Serenity.Services.SqlErrors/SqlErrorConstraintType.md) | Type of a database constraint violation. |
| class [SqlErrorExtractOptions](./Serenity.Services.SqlErrors/SqlErrorExtractOptions.md) | Options for [`Extract`](./Serenity.Services.SqlErrors/ISqlErrorExtractor/Extract.md). |
| class [SqlErrorFormatOptions](./Serenity.Services.SqlErrors/SqlErrorFormatOptions.md) | Options that customize how a [`SqlErrorInfo`](./Serenity.Services.SqlErrors/SqlErrorInfo.md) is formatted as text. |
| class [SqlErrorInfo](./Serenity.Services.SqlErrors/SqlErrorInfo.md) | Information extracted from a database constraint violation. |
| enum [SqlErrorOperation](./Serenity.Services.SqlErrors/SqlErrorOperation.md) | Database operation that caused a constraint violation. |
| static class [SqlErrorValidationTexts](./Serenity.Services.SqlErrors/SqlErrorValidationTexts.md) | Validation error texts for database constraint violations. |

## Serenity.Web namespace

| public type | description |
| --- | --- |
| class [ColumnsScript](./Serenity.Web/ColumnsScript.md) | Dynamic script type for columns (ColumnsScriptAttribute). |
| class [CombinedUploadStorage](./Serenity.Web/CombinedUploadStorage.md) | A combined upload storage implementation that uses two upload storage instances, while serving one of them from a sub path like "/temporary/" |
| class [ConcatenatedScript](./Serenity.Web/ConcatenatedScript.md) | A dynamic script that is formed from the concatenation of other scripts. Parts that the current user does not have permission for are not included, and the cache suffix varies based on which parts are included, so that a separate content is cached for each such combination. |
| class [ConcatenatedScriptPart](./Serenity.Web/ConcatenatedScriptPart.md) | A part of a [`ConcatenatedScript`](./Serenity.Web/ConcatenatedScript.md), which may only be included when the current user has the permission for it. |
| class [CopyTemporaryFileOptions](./Serenity.Web/CopyTemporaryFileOptions.md) | Options for copying a temporary file to its target |
| class [CopyTemporaryFileResult](./Serenity.Web/CopyTemporaryFileResult.md) | Result of the copying of a temporary file to its target |
| abstract class [DataScript&lt;TData&gt;](./Serenity.Web/DataScript-1.md) | Generic subclass of the [`DataScript`](./Serenity.Web/DataScript.md). |
| class [DataScript](./Serenity.Web/DataScript.md) | Dynamic script that contains remote data. |
| class [DefaultUploadProcessor](./Serenity.Web/DefaultUploadProcessor.md) | Default implementation for [`IUploadProcessor`](./Serenity.Web/IUploadProcessor.md). |
| class [DefaultUploadValidator](./Serenity.Web/DefaultUploadValidator.md) | Default implementation for [`IUploadValidator`](./Serenity.Web/IUploadValidator.md). |
| class [DiskUploadStorage](./Serenity.Web/DiskUploadStorage.md) | A file system based upload storage implementation |
| class [DiskUploadStorageOptions](./Serenity.Web/DiskUploadStorageOptions.md) | Options for [`DiskUploadStorage`](./Serenity.Web/DiskUploadStorage.md) |
| abstract class [DynamicScript](./Serenity.Web/DynamicScript.md) | Base abstract implementation for IDynamicScript. |
| static class [FileMetadataKeys](./Serenity.Web/FileMetadataKeys.md) | Contains file metadata key constants |
| class [FilesToDelete](./Serenity.Web/FilesToDelete.md) | A container that stores list of file paths to delete (old files) if the upload related operation is successful. If it is not, the old files will be kept while the new files will be deleted. |
| static class [FilesToDeleteExtensions](./Serenity.Web/FilesToDeleteExtensions.md) | Extension methods for [`FilesToDelete`](./Serenity.Web/FilesToDelete.md) |
| static class [FileUploadTexts](./Serenity.Web/FileUploadTexts.md) |  |
| class [FormatFilenameOptions](./Serenity.Web/FormatFilenameOptions.md) | Options for formatting a file name |
| class [FormScript](./Serenity.Web/FormScript.md) | Dynamic script type for forms (FormScriptAttribute). |
| interface [IDiskUploadFileSystem](./Serenity.Web/IDiskUploadFileSystem.md) | Extension for IFileSystem with disk upload storage specific methods. |
| interface [IFilesToDelete](./Serenity.Web/IFilesToDelete.md) | Interface for a files to delete container ([`FilesToDelete`](./Serenity.Web/FilesToDelete.md)) |
| interface [IImageProcessor](./Serenity.Web/IImageProcessor.md) | Image processor abstraction |
| class [ImageChecker](./Serenity.Web/ImageChecker.md) | Checks stream data if valid image file and validate required conditions. |
| enum [ImageCheckResult](./Serenity.Web/ImageCheckResult.md) | [`ImageChecker`](./Serenity.Web/ImageChecker.md)'s result codes. |
| static class [ImageCheckResultTexts](./Serenity.Web/ImageCheckResultTexts.md) |  |
| class [ImageEncoderParams](./Serenity.Web/ImageEncoderParams.md) | Parameters for image encoding. Currently only contains a JPEG quality parameter. |
| class [ImageFormatInfo](./Serenity.Web/ImageFormatInfo.md) | Information about an image format |
| interface [ITemporaryUploadLimiter](./Serenity.Web/ITemporaryUploadLimiter.md) | Limits the temporary uploads that are kept for each user, see [`MaxTemporaryFilesPerUser`](./Serenity.Web/UploadSettings/MaxTemporaryFilesPerUser.md) and [`MaxTemporaryMegabytesPerUser`](./Serenity.Web/UploadSettings/MaxTemporaryMegabytesPerUser.md). The upload processor counts the files that it takes. Code that writes a temporary file for a user in another way counts it with this. |
| interface [IUploadAVScanner](./Serenity.Web/IUploadAVScanner.md) | Abstraction for an upload antivirus scanner, which scans temporary uploads before getting processed |
| interface [IUploadProcessor](./Serenity.Web/IUploadProcessor.md) | Abstraction for an upload processor, which handles temporary uploads |
| interface [IUploadStorage](./Serenity.Web/IUploadStorage.md) | Abstraction for an upload storage |
| interface [IUploadValidator](./Serenity.Web/IUploadValidator.md) | An upload validator abstraction for checking IUploadFileConstraints and IUploadImageConstraints |
| enum [OverwriteOption](./Serenity.Web/OverwriteOption.md) | Enum that contains what to do when a file at desired path exists |
| class [PhysicalDiskUploadFileSystem](./Serenity.Web/PhysicalDiskUploadFileSystem.md) | Implementation of the [`IDiskUploadFileSystem`](./Serenity.Web/IDiskUploadFileSystem.md) |
| class [ProcessedUploadInfo](./Serenity.Web/ProcessedUploadInfo.md) | Information about a processed temporary upload |
| class [PropertyItemsBundleScript](./Serenity.Web/PropertyItemsBundleScript.md) | A bundle of form and/or columns scripts in compact format, which only contains the scripts that the current user has permission for. A separate content is cached for each combination of accessible scripts via the cache suffix. |
| abstract class [PropertyItemsScript](./Serenity.Web/PropertyItemsScript.md) | Abstract base class for [`ColumnsScript`](./Serenity.Web/ColumnsScript.md) and [`FormScript`](./Serenity.Web/FormScript.md). |
| class [TemporaryUploadLimiter](./Serenity.Web/TemporaryUploadLimiter.md) | Limits the temporary uploads that are kept for each user, see [`MaxTemporaryFilesPerUser`](./Serenity.Web/UploadSettings/MaxTemporaryFilesPerUser.md). |
| class [TempUploadStorage](./Serenity.Web/TempUploadStorage.md) | A subclass of [`DiskUploadStorage`](./Serenity.Web/DiskUploadStorage.md) specialized for the temporary upload folder, allowing to purge temporary files |
| class [ThrowingImageProcessor](./Serenity.Web/ThrowingImageProcessor.md) | A placeholder implementation of [`IImageProcessor`](./Serenity.Web/IImageProcessor.md) that throws NotImplementedException for all methods. |
| static class [UploadFormatting](./Serenity.Web/UploadFormatting.md) | Contains helper methods for upload file name formatting |
| static class [UploadPathHelper](./Serenity.Web/UploadPathHelper.md) | Contains helper functions for upload paths |
| class [UploadSettings](./Serenity.Web/UploadSettings.md) | Upload settings |
| static class [UploadStorageExtensions](./Serenity.Web/UploadStorageExtensions.md) | Extension methods for [`IUploadStorage`](./Serenity.Web/IUploadStorage.md) and related classes |