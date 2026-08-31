namespace FIMP.API.DTOs
{
    public class PublicationDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Authors { get; set; } = "";
        public string Publisher { get; set; } = "";
        public string PublicationYear { get; set; } = "";
        public string Doi { get; set; } = "";
        public string Status { get; set; } = "";
        public string PdfUrl { get; set; } = "";
    }

    public class PublicationForm
    {
        public string Title { get; set; } = "";
        public string Authors { get; set; } = "";
        public string Publisher { get; set; } = "";
        public string PublicationYear { get; set; } = "";
        public string Doi { get; set; } = "";
        public string Status { get; set; } = "Under Review";
        public IFormFile? Pdf { get; set; }
    }
}