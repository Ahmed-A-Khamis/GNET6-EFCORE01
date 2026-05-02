namespace GNET6_EFCORE01.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateTime BirthDate { get; set; }
        public required string Email { get; set; }
        public string Biography { get; set; } = "";
    }
}
