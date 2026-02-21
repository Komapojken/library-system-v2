namespace LibrarySystem.Core.Dtos;

public class BooksDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Isbn { get; set; }
    public DateTime PublishDate { get; set; }
    public bool IsOnLoan { get; set; }
    public List<string> Authors { get; set; }
}