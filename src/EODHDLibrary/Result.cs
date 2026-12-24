namespace EODHDLibrary;

/// <summary>
/// Outcome of a public client call: either a value or an error with an optional HTTP status code.
/// </summary>
/// <typeparam name="T">Type of the successful value.</typeparam>
public readonly record struct Result<T>
{
    private Result(bool isSuccess, T? value, string? error, int? httpStatusCode)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        HttpStatusCode = httpStatusCode;
    }

    /// <summary>Gets a value indicating whether the call succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets the successful value, or <see langword="default"/> on failure.</summary>
    public T? Value { get; }

    /// <summary>Gets the error message when the call failed; otherwise <see langword="null"/>.</summary>
    public string? Error { get; }

    /// <summary>Gets the HTTP status code when one is available; otherwise <see langword="null"/>.</summary>
    public int? HttpStatusCode { get; }

    /// <summary>Gets a value indicating whether the call failed.</summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>Creates a successful result.</summary>
    /// <param name="value">The successful value.</param>
    /// <param name="status">HTTP status code. Defaults to 200.</param>
    /// <returns>A successful result.</returns>
    public static Result<T> Ok(T value, int status = 200)
    {
        return new Result<T>(true, value, null, status);
    }

    /// <summary>Creates a failed result.</summary>
    /// <param name="error">The error message.</param>
    /// <param name="status">Optional HTTP status code.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Fail(string error, int? status = null)
    {
        return new Result<T>(false, default, error, status);
    }
}
