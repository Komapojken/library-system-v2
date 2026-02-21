namespace LibrarySystem.Core.Entities;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    
    // list of books
    public List<Book> Books { get; set; } = new();
}