namespace belajar_net.src.Models.Responses;

public sealed class PagedResponse<T>
{
    public required IReadOnlyList<T> Items { get; init; }

    public int Page { get; init; }

    public int Limit { get; init; }

    public int TotalItems { get; init; }

    public int TotalPages { get; init; }
}
