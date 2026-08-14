using System.ComponentModel.DataAnnotations;

namespace belajar_net.src.Models.Requests;

public sealed class GetUsersQuery
{
    [Range(1, int.MaxValue, ErrorMessage = "The page must be greater than 0!")]
    public int Page { get; init; } = 1;

    [Range(1, 100, ErrorMessage = "The limit must be between 1 and 100!")]
    public int Limit { get; init; } = 10;
}
