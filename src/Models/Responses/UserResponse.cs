namespace belajar_net.src.Models.Responses;

public sealed record UserResponse(
    long Id,
    string Name,
    string Email,
    DateTime CreatedAt,
    DateTime UpdatedAt);
