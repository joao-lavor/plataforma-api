namespace Plataforma.Core.Infra.Data.Entities
{
    public class ApiClientEntity
    {
        public Guid Id { get; set; }
        public string Client { get; set; }
        public string Secret { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool Active { get; set; }

    }
}
