# Resilient Data Access

Guard every database interaction against transient connection errors and silent disconnects.

## Why

Libraries that provide data access utilities are consumed by long-running services and CronJobs.
Azure SQL and MSSQL silently drop idle connections after ~30 minutes. Libraries must expose
resilient APIs so consuming projects do not need to implement retry logic themselves.

## Rules

- **Expose resilient extension methods** that handle transient failures internally.
- **Retry transient failures** with exponential backoff (3 attempts, base 2 s).
- **Accept `ILogger` or use `ILoggerFactory`** so retry attempts are logged by the consumer.
- **Never swallow exceptions** after retries are exhausted; always rethrow.
- **Document which operations are resilient** in XML comments.

## Resilient extension method pattern

Wrap raw operations in retry logic so consumers get resilience by default.

```csharp
using Microsoft.Data.SqlClient;
using Polly;
using Polly.Retry;

public static class ResilientConnectionExtensions
{
    private static readonly HashSet<int> TransientSqlErrors = new()
    {
        -2,     // Timeout
        20,     // Instance not found
        64,     // Connection forcibly closed
        233,    // Named pipe closed
        10053,  // Connection aborted by host
        10054,  // Connection forcibly closed by remote host
        10060,  // Connection timed out
        40143,  // Connection was not properly initialized
        40197,  // Service error processing request
        40501,  // Service is busy
        40613,  // Database not currently available
        49918,  // Not enough resources
        49919,  // Cannot create or update request
        49920,  // Too many requests
    };

    /// <summary>
    /// Execute a query with automatic retry on transient SQL errors.
    /// </summary>
    public static async Task<IEnumerable<T>> QueryResilientAsync<T>(
        this IDbConnection connection,
        string sql,
        object? param = null,
        IDbTransaction? transaction = null,
        ILogger? logger = null)
    {
        var policy = CreateRetryPolicy(logger);
        return await policy.ExecuteAsync(async () =>
            await connection.QueryAsync<T>(sql, param, transaction));
    }

    /// <summary>
    /// Execute a command with automatic retry on transient SQL errors.
    /// </summary>
    public static async Task<int> ExecuteResilientAsync(
        this IDbConnection connection,
        string sql,
        object? param = null,
        IDbTransaction? transaction = null,
        ILogger? logger = null)
    {
        var policy = CreateRetryPolicy(logger);
        return await policy.ExecuteAsync(async () =>
            await connection.ExecuteAsync(sql, param, transaction));
    }

    private static AsyncRetryPolicy CreateRetryPolicy(ILogger? logger)
    {
        return Policy
            .Handle<SqlException>(ex => TransientSqlErrors.Contains(ex.Number))
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt =>
                    TimeSpan.FromSeconds(2 * Math.Pow(2, attempt - 1)),
                onRetry: (exception, delay, attempt, _) =>
                {
                    if (logger is null)
                        return;

                    var sqlEx = (SqlException)exception;
                    logger.Warning(
                        "DB operation failed (attempt {Attempt}/3, SqlError {ErrorNumber}): {Message} -- retrying in {Delay}s",
                        attempt, sqlEx.Number, sqlEx.Message, delay.TotalSeconds);
                });
    }
}
```

## Connection helpers

Provide safe open/close and transaction helpers in library extension methods.

```csharp
/// <summary>
/// Opens the connection if it is currently closed. Returns whether the connection was opened.
/// </summary>
public static async Task<bool> SafeOpenAsync(this IDbConnection connection)
{
    if (connection.State == ConnectionState.Open)
        return false;

    if (connection is DbConnection dbConn)
        await dbConn.OpenAsync();
    else
        connection.Open();

    return true;
}
```

## DI registration

Register resilience policies via the library's `Add*` extension method.

```csharp
public static class DapperRegistrationExtensions
{
    [ExcludeFromCodeCoverage(Justification = "DI Registration methods")]
    public static IServiceCollection AddDapperResilience(
        this IServiceCollection services)
    {
        services.TryAddSingleton<IAsyncPolicy>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<ResilientConnectionExtensions>>();
            return ResilientConnectionExtensions.CreateRetryPolicy(logger);
        });

        return services;
    }
}
```

## What counts as transient

| SqlError | Meaning |
|----------|---------|
| -2 | Timeout expired |
| 233 | Named pipe closed |
| 10053 | Connection aborted by host software |
| 10054 | Connection forcibly closed by remote host |
| 40197 | Service error processing request |
| 40501 | Azure SQL service is busy |
| 40613 | Azure SQL database temporarily unavailable |
| 49918 / 49919 / 49920 | Resource or request limits |

Non-transient errors (constraint violations, syntax errors) must **not** be retried.

## Logging

Every retry attempt must log:
- Operation description
- Attempt number and max
- SQL error number
- Delay before next attempt

This turns silent connection drops into visible, diagnosable events.
Use structured Serilog properties (not string interpolation) for log messages.
