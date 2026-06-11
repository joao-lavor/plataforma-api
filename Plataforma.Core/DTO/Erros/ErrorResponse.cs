namespace Plataforma.Core.DTO.Erros
{
    public class ErrorResponse
    {

        public string Name { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }

        public ErrorResponse(string name, string message, string type) 
        {
            Name = name;
            Message = message;
            Type = type;
        }

    }
}
