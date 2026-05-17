namespace Wedsite_QL_Sach.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }        // VD: "Sách tiếng Anh"
        public string Slug { get; set; }        // VD: "sach-tieng-anh"
        public string Icon { get; set; }        // emoji hoặc class icon
        public ICollection<Product> Products { get; set; }
    }
}
