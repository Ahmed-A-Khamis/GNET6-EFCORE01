namespace GNET6_EFCORE01.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public required string Name { get; set; }
        public string Description { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }
}
