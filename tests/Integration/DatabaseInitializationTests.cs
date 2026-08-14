using belajar_net.src.Config;
using Npgsql;

namespace belajar_net.tests.Integration;

public sealed class DatabaseInitializationTests(PostgresIntegrationTestFixture fixture)
    : IClassFixture<PostgresIntegrationTestFixture>
{
    [Fact]
    public async Task InitializeDatabaseAsync_CreatesUsersTable_AndCanRunMoreThanOnce()
    {
        await fixture.ServiceProvider!.InitializeDatabaseAsync();

        await using var connection = new NpgsqlConnection(fixture.ConnectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT EXISTS (
                SELECT 1
                FROM information_schema.tables
                WHERE table_schema = 'public'
                  AND table_name = 'users'
            );
            """;

        var result = await command.ExecuteScalarAsync();

        Assert.NotNull(result);
        Assert.True((bool)result);
    }
}
