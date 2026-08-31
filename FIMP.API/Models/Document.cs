namespace FIMP.API.Models
{
    public class Document
    {
        public int DocumentId { get; set; }

        public int FacultyId { get; set; }
        public Faculty? Faculty { get; set; }

        public int DocumentTypeId { get; set; }
        public DocumentType? DocumentType { get; set; }

        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileDesc { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}