using Microsoft.AspNetCore.Http;

namespace Zkyc.Client.Implementations.Helper
{
    public class ValidationException : Exception
    {
        public Dictionary<string, string[]> Errors { get; }
        public int StatusCode { get; }
        public string Message { get; }


        public ValidationException(
            Dictionary<string, string[]> errors,
            int statusCode = StatusCodes.Status400BadRequest,
            string message = "One or more validation errors occurred.")
            : base(message)
        {
            Errors = errors;
            StatusCode = statusCode;
            Message = message;
        }
    }
}
