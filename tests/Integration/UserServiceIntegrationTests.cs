using belajar_net.src.Models.Requests;
using belajar_net.src.Repositories;
using belajar_net.src.Services.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace belajar_net.tests.Integration;

public sealed class UserServiceIntegrationTests(PostgresIntegrationTestFixture fixture)
    : IClassFixture<PostgresIntegrationTestFixture>, IAsyncLifetime
{
    public Task InitializeAsync()
    {
        return fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact]
    public async Task CreateUserAsync_PersistsNormalizedUser_WithAuditFields()
    {
        using var scope = fixture.CreateScope();
        var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var response = await userService.CreateUserAsync(
            new CreateUserRequest
            {
                Name = "  Ardi  ",
                Email = "  Ardi@Example.com  "
            },
            CancellationToken.None);

        var user = await dbContext.Users.FindAsync([response.Id], CancellationToken.None);

        Assert.NotNull(user);
        Assert.Equal("Ardi", response.Name);
        Assert.Equal("ardi@example.com", response.Email);
        Assert.Equal("Ardi", user.Name);
        Assert.Equal("ardi@example.com", user.Email);
        Assert.NotEqual(default, user.CreatedAt);
        Assert.NotEqual(default, user.UpdatedAt);
    }

    [Fact]
    public async Task GetUsersAsync_ReturnsStableDescendingOrderById()
    {
        using var scope = fixture.CreateScope();
        var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

        await userService.CreateUserAsync(
            new CreateUserRequest
            {
                Name = "First User",
                Email = "first@example.com"
            },
            CancellationToken.None);

        await userService.CreateUserAsync(
            new CreateUserRequest
            {
                Name = "Second User",
                Email = "second@example.com"
            },
            CancellationToken.None);

        var response = await userService.GetUsersAsync(
            new GetUsersQuery
            {
                Page = 1,
                Limit = 10
            },
            CancellationToken.None);

        Assert.Equal(2, response.TotalItems);
        Assert.Equal(2, response.Items.Count);
        Assert.Equal("Second User", response.Items[0].Name);
        Assert.Equal("First User", response.Items[1].Name);
        Assert.True(response.Items[0].Id > response.Items[1].Id);
    }
}
