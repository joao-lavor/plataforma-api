
namespace Plataforma.Core.DTO
{

    public class DeafultMessage
    {
        public DeafultMessage(string id, string message, bool success)
        {
            Id = id;
            Message = message;
            Success = success;
        }
        public string Id { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
    }
    
}
