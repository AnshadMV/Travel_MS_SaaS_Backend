using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AuthService.Application.DTOs.GeneralDto
{
    namespace AuthService.Application.DTOs
    {
        public class GeneralResponseDto<T>
        {
            public int StatusCode { get; set; }
            public string Message { get; set; } = string.Empty;
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public T? Data { get; set; }


            public static GeneralResponseDto<T> Success( int statusCode = 200, string message = "Success", T? data = default)
            {
                return new GeneralResponseDto<T>
                {
                    StatusCode = statusCode,
                    Message = message,
                    Data = data
                };
            }

            public static GeneralResponseDto<T> Failure(int statusCode = 400,string message="Failed", T? data = default)
            {
                return new GeneralResponseDto<T>
                {
                    StatusCode = statusCode,
                    Message = message,
                    Data = data
                };
            }

        }
    }

}
