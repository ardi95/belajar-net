namespace belajar_net.src.Validation;

public sealed class ApiValidationException : Exception
{
    public ApiValidationException(params string[] errors)
        : base(errors.FirstOrDefault() ?? "Validation failed.")
    {
        Errors = errors.Length == 0 ? ["Validation failed."] : errors;
    }

    public IReadOnlyList<string> Errors { get; }
}
