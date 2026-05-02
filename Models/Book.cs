using System.ComponentModel.DataAnnotations;


namespace GNET6_EFCORE01.Models
{
    public class Book
    {
        [Key]
        public required string ISBN { get; set; }
        public required string Title { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPages { get; set; }
        public required DateTime PublicationDate { get; set; }
        public int Stock { get; set; }
        public required Author Author { get; set; }
        public Category Category { get; set; } = new Category { CategoryId = 0, Name = "NA" };

    }
}
