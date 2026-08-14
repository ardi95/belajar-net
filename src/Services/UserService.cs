using belajar_net.src.Models.Entities;
using belajar_net.src.Models.Requests;
using belajar_net.src.Models.Responses;
using belajar_net.src.Repositories.Contracts;
using belajar_net.src.Services.Contracts;
using belajar_net.src.Validation;

namespace belajar_net.src.Services;

public sealed class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<PagedResponse<UserResponse>> GetUsersAsync(
        GetUsersQuery query,
        CancellationToken cancellationToken)
    {
        var totalItems = await userRepository.CountAsync(cancellationToken);
        var users = await userRepository.GetPagedAsync(query.Page, query.Limit, cancellationToken);
        var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)query.Limit);

        return new PagedResponse<UserResponse>
        {
            Items = users.Select(MapToResponse).ToArray(),
            Page = query.Page,
            Limit = query.Limit,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }

    public async Task<UserResponse> GetUserByIdAsync(long id, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("User not found.");

        return MapToResponse(user);
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var normalizedName = NormalizeName(request.Name);
        var normalizedEmail = NormalizeEmail(request.Email);

        if (await userRepository.EmailExistsAsync(normalizedEmail, null, cancellationToken))
        {
            throw new ApiValidationException("The email already exists!");
        }

        var user = new User
        {
            Name = normalizedName,
            Email = normalizedEmail,
            CreatedAt = now,
            UpdatedAt = now
        };

        await userRepository.AddAsync(user, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(user);
    }

    public async Task<UserResponse> UpdateUserAsync(
        long id,
        UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("User not found.");

        var normalizedName = NormalizeName(request.Name);
        var normalizedEmail = NormalizeEmail(request.Email);

        if (await userRepository.EmailExistsAsync(normalizedEmail, id, cancellationToken))
        {
            throw new ApiValidationException("The email already exists!");
        }

        user.Name = normalizedName;
        user.Email = normalizedEmail;
        user.UpdatedAt = DateTime.UtcNow;

        await userRepository.SaveChangesAsync(cancellationToken);
        return MapToResponse(user);
    }

    public async Task<MessageResponse> DeleteUserAsync(long id, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("User not found.");

        userRepository.Remove(user);
        await userRepository.SaveChangesAsync(cancellationToken);

        return new MessageResponse("User deleted successfully.");
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse(user.Id, user.Name, user.Email, user.CreatedAt, user.UpdatedAt);
    }

    private static string NormalizeName(string value)
    {
        var normalizedValue = value.Trim();

        if (string.IsNullOrWhiteSpace(normalizedValue))
        {
            throw new ApiValidationException("The name is required!");
        }

        return normalizedValue;
    }

    private static string NormalizeEmail(string value)
    {
        var normalizedValue = value.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(normalizedValue))
        {
            throw new ApiValidationException("The email is required!");
        }

        return normalizedValue;
    }
}
