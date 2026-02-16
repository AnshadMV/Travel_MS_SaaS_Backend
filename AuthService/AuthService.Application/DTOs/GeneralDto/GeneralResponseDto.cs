using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.GeneralDto
{
    namespace AuthService.Application.DTOs
    {
        public class GeneralResponseDto<T>
        {
            public int StatusCode { get; set; }
            public string Message { get; set; } = string.Empty;
            public T? Data { get; set; }

            public static GeneralResponseDto<T> Success(T data, string message = "Success", int statusCode = 200)
            {
                return new GeneralResponseDto<T>
                {
                    StatusCode = statusCode,
                    Message = message,
                    Data = data
                };
            }

            public static GeneralResponseDto<T> Failure(string message, int statusCode = 400)
            {
                return new GeneralResponseDto<T>
                {
                    StatusCode = statusCode,
                    Message = message,
                    Data = default
                };
            }
        }
    }

}
