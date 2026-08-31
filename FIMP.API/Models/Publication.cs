namespace FIMP.API.Models
{
    public class Publication
    {
        public int PublicationId { get; set; }

        public int FacultyId { get; set; }
        public Faculty? Faculty { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Authors { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public string PublicationYear { get; set; } = string.Empty;
        public string Doi { get; set; } = string.Empty;
        public string Status { get; set; } = "Under Review";
        public string PdfUrl { get; set; } = string.Empty;
    }
}