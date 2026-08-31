namespace FIMP.API.Models
{
    public class DocumentType
    {
        public int DocumentTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty; // CV, Certificates, ...
    }
}