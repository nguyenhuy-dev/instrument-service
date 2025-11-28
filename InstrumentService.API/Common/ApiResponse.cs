namespace InstrumentService.API.Common
{
    public class ApiResponse<T> where T : class
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = default!;

        public T? Data { get; set; }

        public static ApiResponse<T> Success(T data, string message = "Request successful", int statusCode = StatusCodes.Status200OK)
        {
            return new ApiResponse<T>
            {
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }
    }
}
