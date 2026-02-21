using LibrarySystem.Core.Entities;
using LibrarySystem.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Data;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _db;

    public BookRepository(LibraryDbContext db)
    {
        _db = db;
    }
    
    public Book? FindBookById(int id)
    {
        return _db.Books
            .Include(b => b.Authors)
            .AsNoTracking()
            .FirstOrDefault(b => b.Id == id);
    }

    public bool ExistsById(int id)
    {
        return _db.Books
            .AsNoTracking()
            .Any(b => b.Id == id);
    }
    
    public List<Book> ListAllBooks()
    {
        return _db.Books
            .AsNoTracking()
            .Include(b => b.Authors)
            .ToList();
    }
    
    public void Add(Book book)
    {
        _db.Books.Add(book);
        _db.SaveChanges();
    }
    
    public void Update(Book book)
    {
        _db.Books.Update(book);
        _db.SaveChanges();
    }

    public void Remove(Book book)
    {
        _db.Books.Remove(book);
        _db.SaveChanges();
    }
}