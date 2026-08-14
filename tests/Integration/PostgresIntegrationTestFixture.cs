using belajar_net.src.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace belajar_net.tests.Integration;

public sealed class PostgresIntegrationTestFixture : IAsyncLifetime
{
    private const string AdminDatabaseName = "postgres";
    private string _adminConnectionString = string.Empty;
    private string _databaseName = string.Empty;

    public string ConnectionString { get; private set; } = string.Empty;

    public ServiceProvider? ServiceProvider { get; private set; }

    public string DatabaseName => _databaseName;

    public async Task InitializeAsync()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.Testing.json", optional: false)
            .Build();

        var testConnectionString = configuration.GetConnectionString("IntegrationTestsConnection")
            ?? throw new InvalidOperationException("Connection string 'IntegrationTestsConnection' is not configured.");

        var testConnectionStringBuilder = new NpgsqlConnectionStringBuilder(testConnectionString);
        var configuredDatabaseName = string.IsNullOrWhiteSpace(testConnectionStringBuilder.Database)
            ? throw new InvalidOperationException("The integration test database name is not configured.")
            : testConnectionStringBuilder.Database;

        _databaseName = $"{configuredDatabaseName}_{Guid.NewGuid():N}";

        _adminConnectionString = new NpgsqlConnectionStringBuilder(testConnectionStringBuilder.ConnectionString)
        {
            Database = AdminDatabaseName
        }.ConnectionString;

        ConnectionString = new NpgsqlConnectionStringBuilder(testConnectionStringBuilder.ConnectionString)
        {
            Database = _databaseName
        }.ConnectionString;

        await DropDatabaseIfExistsAsync();
        await CreateDatabaseAsync();

        ServiceProvider = CreateServiceProvider();
        await ServiceProvider.InitializeDatabaseAsync();
    }

    public async Task DisposeAsync()
    {
        if (ServiceProvider is IAsyncDisposable asyncDisposable)
        {
            await asyncDisposable.DisposeAsync();
        }
        else if (ServiceProvider is not null)
        {
            ServiceProvider.Dispose();
        }

        if (!string.IsNullOrWhiteSpace(_adminConnectionString) && !string.IsNullOrWhiteSpace(_databaseName))
        {
            await DropDatabaseAsync();
        }
    }

    public IServiceScope CreateScope()
    {
        return (ServiceProvider ?? throw new InvalidOperationException("The service provider has not been initialized."))
            .CreateScope();
    }

    public async Task ResetDatabaseAsync()
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "TRUNCATE TABLE users RESTART IDENTITY;";
        await command.ExecuteNonQueryAsync();
    }

    private ServiceProvider CreateServiceProvider()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
            [
                new KeyValuePair<string, string?>("ConnectionStrings:DefaultConnection", ConnectionString)
            ])
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplicationServices(configuration);

        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = false,
            ValidateScopes = true
        });
    }

    private async Task CreateDatabaseAsync()
    {
        await using var connection = new NpgsqlConnection(_adminConnectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = $"""CREATE DATABASE "{_databaseName}";""";
        await command.ExecuteNonQueryAsync();
    }

    private async Task DropDatabaseAsync()
    {
        await using var connection = new NpgsqlConnection(_adminConnectionString);
        await connection.OpenAsync();

        await using (var terminateCommand = connection.CreateCommand())
        {
            terminateCommand.CommandText =
                """
                SELECT pg_terminate_backend(pid)
                FROM pg_stat_activity
                WHERE datname = @databaseName
                  AND pid <> pg_backend_pid();
                """;
            terminateCommand.Parameters.AddWithValue("databaseName", _databaseName);
            await terminateCommand.ExecuteNonQueryAsync();
        }

        await using var dropCommand = connection.CreateCommand();
        dropCommand.CommandText = $"""DROP DATABASE IF EXISTS "{_databaseName}";""";
        await dropCommand.ExecuteNonQueryAsync();
    }

    private async Task DropDatabaseIfExistsAsync()
    {
        await using var connection = new NpgsqlConnection(_adminConnectionString);
        await connection.OpenAsync();

        await using (var terminateCommand = connection.CreateCommand())
        {
            terminateCommand.CommandText =
                """
                SELECT pg_terminate_backend(pid)
                FROM pg_stat_activity
                WHERE datname = @databaseName
                  AND pid <> pg_backend_pid();
                """;
            terminateCommand.Parameters.AddWithValue("databaseName", _databaseName);
            await terminateCommand.ExecuteNonQueryAsync();
        }

        await using var dropCommand = connection.CreateCommand();
        dropCommand.CommandText = $"""DROP DATABASE IF EXISTS "{_databaseName}";""";
        await dropCommand.ExecuteNonQueryAsync();
    }
}
