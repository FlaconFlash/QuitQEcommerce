namespace QuitQEcommerce.Models.DTOs.Common
{
    public class ErrorObjectDTO
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
