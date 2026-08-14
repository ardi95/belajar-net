using belajar_net.src.Models.Requests;
using belajar_net.src.Models.Responses;

namespace belajar_net.src.Services.Contracts;

public interface IUserService
{
    Task<PagedResponse<UserResponse>> GetUsersAsync(GetUsersQuery query, CancellationToken cancellationToken);

    Task<UserResponse> GetUserByIdAsync(long id, CancellationToken cancellationToken);

    Task<UserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken);

    Task<UserResponse> UpdateUserAsync(long id, UpdateUserRequest request, CancellationToken cancellationToken);

    Task<MessageResponse> DeleteUserAsync(long id, CancellationToken cancellationToken);
}
