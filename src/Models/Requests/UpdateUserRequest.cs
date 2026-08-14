using System.ComponentModel.DataAnnotations;
using belajar_net.src.Validation;

namespace belajar_net.src.Models.Requests;

public sealed class UpdateUserRequest
{
    [NotEmptyOrWhiteSpace(ErrorMessage = "The name is required!")]
    [StringLength(100, ErrorMessage = "The name must be 100 characters or fewer!")]
    public string Name { get; init; } = string.Empty;

    [NotEmptyOrWhiteSpace(ErrorMessage = "The email is required!")]
    [EmailAddress(ErrorMessage = "The email format is invalid!")]
    [StringLength(200, ErrorMessage = "The email must be 200 characters or fewer!")]
    public string Email { get; init; } = string.Empty;
}
