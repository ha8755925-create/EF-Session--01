public class Category
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public bool IsActive { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}

