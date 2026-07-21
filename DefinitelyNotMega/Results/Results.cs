namespace DefinitelyNotMega.Results;

public readonly record struct Error(string Code, string Description)
{
    public static Error None = new("", "");
    public bool IsNone => string.IsNullOrWhiteSpace(Code);
}

public readonly record struct Result
{
    public bool IsSuccess { get; }
    public Error[] Errors { get; }

    private Result(bool isSuccess, Error[] errors)
    {
        (IsSuccess, Errors) = (isSuccess, errors);
    }

    public static Result Success() => new(true, Array.Empty<Error>());
    public static Result Failure(params Error[] errors) => new(false, errors);
    public static Result BadRequest(params Error[] errors) => new(false, errors);
    public static Result NotFound(params Error[] errors) => new(false, errors);
    public static Result UnAuthorized(params Error[] errors) => new(false, errors);

}

public readonly record struct Result<T>
{
    public bool IsSuccess { get; }
    public Error[] Errors { get; }
    public T? Value { get; }

    private Result(bool isSuccess, T? value, Error[] errors)
    {
        (IsSuccess, Value, Errors) = (isSuccess, value, errors);
    }

    public static Result<T> Success(T value) => new(true, value, Array.Empty<Error>());
    public static Result<T> Failure(params Error[] errors) => new(false, default, errors);

    public static Result<T> NotFound(params Error[] errors) => new Result<T>(false, default, errors);
    public static Result<T> BadRequest(params Error[] errors) => new Result<T>(false, default, errors);
    
}