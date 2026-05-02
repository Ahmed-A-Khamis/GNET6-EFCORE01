using GNET6_EFCORE01.Models;

namespace GNET6_EFCORE01
{
    internal class Program
    {
        static void Main()
        {

            using BookStoreDbContext context = new();

            Author author = new()
            {
                FirstName = "F. Scott",
                LastName = "Fitzgerald",
                BirthDate = new DateTime(1896, 9, 24),
                Email = "fscottfitzgerald@example.com"
            };

            Category category = new() { Name = "Classic" };

            Book book = new()
            {
                ISBN = "9780743273565",
                Title = "The Great Gatsby",
                Author = author,
                Category = category,
                PublicationDate = new DateTime(1925, 4, 10),
            };

            context.Categories.Add(category);
            context.Authors.Add(author);
            context.Books.Add(book);
            context.SaveChanges();
            Console.WriteLine(context.Database.EnsureCreated());

        }
    }
}
