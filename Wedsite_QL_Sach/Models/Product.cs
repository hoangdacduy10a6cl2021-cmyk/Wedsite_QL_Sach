namespace Wedsite_QL_Sach.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string CoverImage { get; set; }   
        public string? FileUrl { get; set; }      
        public string Author { get; set; }
        public string Language { get; set; }     
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsFeatured { get; set; }
    }
}
