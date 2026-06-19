# ytg-framework

This repo contains the foundational packages for all YTG .NET applications. It defines the base CSLA business object types, database connection abstractions, and Roslyn analyzers that enforce YTG patterns at compile time.

## Packages

| Package | Description |
|---|---|
| `Ytg.Framework` | Core base types and CSLA object implementations used across all YTG applications |
| `Ytg.Framework.ConnectionManager` | Abstracts database connection management shared by all data access packages |
| `Ytg.Framework.Sql` | SQL Server data access implementation built on ConnectionManager |
| `Ytg.Framework.Oracle` | Oracle data access implementation built on ConnectionManager |
| `Ytg.Framework.Analyzers.DataAccess` | Roslyn analyzers that enforce YTG data access patterns at compile time |
| `Ytg.Framework.Analyzers.Library` | Roslyn analyzers that enforce YTG library patterns at compile time |

## Requirements

- .NET 10.0
- CSLA 10.1.0

Packages are published to the NuGet feed.

## Installation

Install only the packages your project needs. A business logic project typically needs only `Ytg.Framework`. A data access project needs `Ytg.Framework.ConnectionManager` plus one database package.

```
dotnet add package Ytg.Framework
dotnet add package Ytg.Framework.ConnectionManager
dotnet add package Ytg.Framework.Sql
dotnet add package Ytg.Framework.Oracle
dotnet add package Ytg.Framework.Analyzers.DataAccess
dotnet add package Ytg.Framework.Analyzers.Library
```

## Usage

CSLA is an application framework that enables developers to build a business layer that encapsulates business logic and data access. `Ytg.Framework` wraps CSLA's base types with YTG conventions. Business objects should inherit from one of the YTG base classes rather than directly from CSLA:

- `YtgBusinessBase<T, TUserId>` — editable root objects
- `YtgReadOnlyBase<T, TUserId>` — read-only objects
- `YtgReadOnlyListBase<T, C, TUserId>` — read-only lists
- `YtgCommandBase<T, TUserId>` — command objects

All base classes expose `UserName` and `UserId` (typed to `TUserId`) automatically from the CSLA application context once it is set.

`Ytg.Framework.ConnectionManager` provides `IYtgConnectionManager`, the interface all data access classes use. Inherit `YtgDalBase` and inject `IYtgConnectionManager`:

```csharp
public class MyDal : YtgDalBase
{
    public MyDal(IYtgConnectionManager connectionManager) : base(connectionManager) { }
}
```

Register the SQL Server or Oracle `IYtgConnectionManager` implementation in your DI container. The analyzer packages require no additional configuration — they enforce correct usage at compile time.

## License

MIT

## Maintainer

Yocum Technology Group LLC. These packages are maintained exclusively by YTG.
