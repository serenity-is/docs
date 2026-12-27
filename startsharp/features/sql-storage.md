# Storage for Several Servers

When your application runs on one server, it can keep its cache, its encryption keys and the uploaded files on that server.
With two or more behind a load balancer, or in containers that come and go, every server has to see the same data.

StartSharp can keep all three in a SQL database, so you don't need a Redis server or a shared folder for them:

| Feature | What is shared | Without it |
| --- | --- | --- |
| [Distributed cache](#distributed-cache) | Cached values, and the notices that tell the servers to drop theirs | A server shows old data after another one changed it. |
| [Data protection keys](#data-protection-keys) | The keys that encrypt the login cookies | Users have to sign in again when another server answers, or after a new deployment. |
| [Uploaded files](#uploaded-files) | The files themselves | A file that is uploaded to one server is not found on the others. |

The features are in `Serenity.Pro.Extensions`, and each is turned on separately.

## Distributed Cache

Serenity keeps cached data in the memory of each server, and uses the distributed cache to tell the others when it changes,
see [Caching](../../framework/caching.md). The default one is in the memory of the server as well, so nobody else sees it.

Register the SQL based one in `Startup.cs`:

```cs
services.AddSqlDistributedCache(options =>
{
    options.Prefix = "MyApp";
});
```

| Option | Default | Description |
| --- | --- | --- |
| `ConnectionKey` | `ProSqlDistributedCache` | The connection key of the database. |
| `TableName` | `DistributedCache` | The name of the table. |
| `Prefix` | | A prefix for the keys, so several applications can share the table. It can't have the `$` character. |
| `DefaultSlidingExpiration` | 20 minutes | When a value that has no expiration of its own is dropped, if nobody reads it. |
| `ExpiredItemsDeletionInterval` | 30 minutes | How often the expired rows are deleted, at most. |

The keys are case-sensitive, like in the other caches. If you create the table yourself, e.g. with another `TableName`, give the `Id` column
a case-sensitive collation in SQL Server and MySQL, and add an index for `ExpiresAtTime`.

A dedicated cache server like Redis is faster. Prefer it if you already have one, or when your own code keeps a lot in the
distributed cache.

## Data Protection Keys

ASP.NET Core encrypts the login cookies, the antiforgery tokens and some links with its data protection keys. The line in
`Startup.cs` that sets them up is already there:

```cs
services.AddDataProtectionWithSettings(Configuration);
```

Set where they are kept in `appsettings.json`:

```json
{
  "DataProtection": {
    "ConnectionKey": "ProSqlDataProtection",
    "ApplicationName": "MyApp"
  }
}
```

| Setting | Description |
| --- | --- |
| `ConnectionKey` | Keeps the keys in the `DataProtectionKeys` table of this database. |
| `FolderPath` | Keeps the keys in a folder, when there is no `ConnectionKey`. A relative path is under the root of the application. |
| `ApplicationName` | Applications with the same keys and the same name can read each other's cookies. The default is the name of the application. |
| `EncryptionKey` | The certificate that encrypts the keys themselves. |

Without a `ConnectionKey` and a `FolderPath`, ASP.NET Core chooses a place on the server.

### Encrypting the Keys

Whoever can read the keys can create a login cookie for any user. The keys are kept as they are in the table or the folder,
unless you give a certificate to encrypt them with:

```json
{
  "DataProtection": {
    "ConnectionKey": "ProSqlDataProtection",
    "EncryptionKey": {
      "CertificatePath": "/run/secrets/data-protection.pfx"
    }
  }
}
```

| Setting | Description |
| --- | --- |
| `CertificatePath` | The path of a `.pfx` or `.p12` file, or of a `.pem` file, that has the certificate and its private key. |
| `Password` | The password of the file. |
| `CertificateThumbprint` | The thumbprint of a certificate in the certificate store of Windows, in place of a file. |
| `CertificateStoreLocation`, `CertificateStoreName` | Where to look for it. The defaults are `LocalMachine` and `My`. |

Keep the password out of `appsettings.json`, e.g. in the `DataProtection__EncryptionKey__Password` environment variable. All
servers need the same certificate. Don't lose it, as the keys can't be read without it, and the users have to sign in again.

The application doesn't start with a certificate that has no private key, e.g. a `.crt` file, as it could write the keys but never read them again.

> `PrivateKey` of the same options class is not enough here, as data protection needs a certificate.

## Uploaded Files

`SqlUploadStorage` keeps the uploaded files in the `FileSystem` table. Register it in `Startup.cs`, before `AddUploadStorage`:

```cs
services.AddSqlUploadStorage();

// ...
services.AddUploadStorage();
```

Nothing changes for the upload editors and the `/upload/` links, as both work with any
[upload storage](../../services/upload.md).

- Only the files of saved records are in the database. A file that is uploaded but not saved yet is kept under
  `UploadSettings:Path`, in the `temporary` folder. Let the load balancer send a user to the same server each time, or set the path
  to a folder that all servers can reach.
- The files that are already on the disk are not moved. Copy them yourself when you turn this on for an existing application.
- The database grows with the files, and so do its backups. For many or large files, a shared folder or an object storage is
  a better choice.

## The Tables and Their Connection

Each feature has a connection key: `ProSqlDistributedCache`, `ProSqlDataProtection` and `ProSqlFileSystem`. They use
the connection of the other Pro features when you don't define them, usually the one of your own tables. Define them in the `Data`
section to keep the tables in another database.

The migrations create the tables. To leave one out, turn off its feature:

```json
{
  "FeatureToggles": {
    "SqlDistributedCacheMigrations": false,
    "SqlDataProtectionMigrations": false,
    "SqlFileSystemMigrations": false
  }
}
```

## Background Jobs

The [background jobs](background-task-system.md) of StartSharp already work with several servers, as they are kept in the
database.
