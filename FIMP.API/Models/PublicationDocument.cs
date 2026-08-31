namespace FIMP.API.Models
{
    public class PublicationDocument
    {
        public int PublicationDocumentId { get; set; }

        public int PublicationId { get; set; }
        public Publication? Publication { get; set; }

        public int DocumentId { get; set; }
        public Document? Document { get; set; }
    }
}