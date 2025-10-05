using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class ResponseDto<T>
    {
        public static ResponseDto<T> Success(T data) => new() { Data = data, IsSuccess = true, Message = string.Empty };

        public static ResponseDto<T> Success() => new() { IsSuccess = true, Message = string.Empty };

        public static ResponseDto<T> Fail( string message)
            => new() { IsSuccess = false, Message = message };

        public T Data { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = null!;
    }
}
