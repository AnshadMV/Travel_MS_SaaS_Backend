namespace TenantService.Application.DTOs.Common
{
    public class GeneralResponseDto<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static GeneralResponseDto<T> Ok(int code, string msg, T? data = default)
            => new()
            {
                Success = true,
                StatusCode = code,
                Message = msg,
                Data = data
            };

        public static GeneralResponseDto<T> Failure(int code, string msg)
            => new()
            {
                Success = false,
                StatusCode = code,
                Message = msg
            };
    }
}
