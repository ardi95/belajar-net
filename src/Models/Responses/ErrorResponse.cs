namespace belajar_net.src.Models.Responses;

public sealed record ErrorResponse(IReadOnlyCollection<string> Errors);
