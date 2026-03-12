namespace ApiGateway.WebApi.DTOs
{
    public class GatewayResponseDto<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static GatewayResponseDto<object> Failure(int code, string message) => new()
        {
            Success = false,
            StatusCode = code,
            Message = message
        };
    }
}