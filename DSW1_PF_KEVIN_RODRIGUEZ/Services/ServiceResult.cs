namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public enum ResultStatus
{
    Success,
    Invalid,
    NotFound,
    Conflict,
    Unavailable
}

public record ServiceResult<T>(ResultStatus Status, T? Value, string? Error)
{
    public bool IsSuccess => Status == ResultStatus.Success;

    public static ServiceResult<T> Ok(T value) => new(ResultStatus.Success, value, null);
    public static ServiceResult<T> Invalid(string error) => new(ResultStatus.Invalid, default, error);
    public static ServiceResult<T> NotFound(string error) => new(ResultStatus.NotFound, default, error);
    public static ServiceResult<T> Conflict(string error) => new(ResultStatus.Conflict, default, error);
    public static ServiceResult<T> Unavailable(string error) => new(ResultStatus.Unavailable, default, error);
}
