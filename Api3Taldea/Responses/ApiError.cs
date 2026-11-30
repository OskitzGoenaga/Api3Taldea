namespace Api3Taldea.Responses
{
    public class ApiError
    {
        public string Status { get; set; } = "error";
        public string Type { get; set; } = string.Empty;
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Detail { get; set; }

        public static ApiError Create(int code, string type, string message, string? detail = null)
            => new() { Code = code, Type = type, Message = message, Detail = detail };
    }
}
