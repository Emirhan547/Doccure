using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Doccure.QueueService.Context;

/// <summary>
/// Creates QueueContext for EF Core tooling without starting the whole microservice host.
/// The connection string is used only to configure the SQL Server provider while
/// generating migrations; this factory does not open a database connection.
/// </summary>
public sealed class QueueContextFactory : IDesignTimeDbContextFactory<QueueContext>
{
    public QueueContext CreateDbContext(string[] args)
    {
        var password = Environment.GetEnvironmentVariable("MSSQL_SA_PASSWORD");
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "MSSQL_SA_PASSWORD must be loaded from the solution-root .env before generating migrations.");
        }

        var connectionString = new DbConnectionStringBuilder
        {
            ["Server"] = Environment.GetEnvironmentVariable("DOCCURE_SQLSERVER_HOST") ?? "localhost,14330",
            ["Database"] = "DoccureQueueDb",
            ["User Id"] = "sa",
            ["Password"] = password,
            ["TrustServerCertificate"] = true,
            ["Encrypt"] = false
        }.ConnectionString;

        var options = new DbContextOptionsBuilder<QueueContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new QueueContext(options);
    }
}
