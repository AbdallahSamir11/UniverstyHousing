namespace UniverstyHousing.ViewModels
{
    public class ResponseViewModel<T>
    {
        public static ResponseViewModel<T> Success(T data) => new() { Data = data, IsSuccess = true, Message = string.Empty };
        public static ResponseViewModel<T> Success() => new() { IsSuccess = true, Message = string.Empty };
        public static ResponseViewModel<T> Fail(string message) => new()
        {
            IsSuccess = false,
            Message = message
        };

        public T Data { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = null!;
    }
}
