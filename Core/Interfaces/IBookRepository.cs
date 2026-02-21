using LibrarySystem.Core.Entities;

namespace LibrarySystem.Core.Interfaces;

public interface IBookRepository
{
    Book? FindBookById(int id);
    bool ExistsById(int id);
    
    List<Book> ListAllBooks();
    
    void Add(Book book);
    void Update(Book book);
    void Remove(Book book);
}