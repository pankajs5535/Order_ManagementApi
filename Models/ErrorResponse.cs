namespace Order_ManagementApi.Models
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public bool Success { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
