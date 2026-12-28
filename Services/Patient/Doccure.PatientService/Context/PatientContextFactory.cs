using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Doccure.PatientService.Context;

/// <summary>
/// Creates PatientContext for EF Core tooling without starting the whole microservice host.
/// The connection string is used only to configure the SQL Server provider while
/// generating migrations; this factory does not open a database connection.
/// </summary>
public sealed class PatientContextFactory : IDesignTimeDbContextFactory<PatientContext>
{
    public PatientContext CreateDbContext(string[] args)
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
            ["Database"] = "DoccurePatientDb",
            ["User Id"] = "sa",
            ["Password"] = password,
            ["TrustServerCertificate"] = true,
            ["Encrypt"] = false
        }.ConnectionString;

        var options = new DbContextOptionsBuilder<PatientContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new PatientContext(options);
    }
}
