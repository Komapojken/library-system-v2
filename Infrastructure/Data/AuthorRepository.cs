using LibrarySystem.Core.Interfaces;
using LibrarySystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Data;

public class AuthorRepository : IAuthorRepository
{
    private readonly LibraryDbContext _db;

    public AuthorRepository(LibraryDbContext db)
    {
        _db = db;
    }
    
    public Author? FindAuthorById(int id)
    {
        return _db.Authors
            .AsNoTracking()
            .FirstOrDefault(a => a.Id == id);
    }

    public Author? FindAuthorByName(string name)
    {
        return _db.Authors
            .FirstOrDefault(a => a.Name == name);
    }

    public bool AuthorExistsById(int id)
    {
        return _db.Authors
            .AsNoTracking()
            .Any(a => a.Id == id);
    }

    public bool AuthorExistsByName(string name)
    {
        return _db.Authors
            .AsNoTracking()
            .Any(a => a.Name == name);
    }

    public List<Author> ListAllAuthors()
    {
        return _db.Authors
            .AsNoTracking()
            .ToList();
    }

    public void Add(Author author)
    {
        _db.Authors.Add(author);
        _db.SaveChanges();
    }

    public void Edit(Author author)
    {
        _db.Authors.Update(author);
        _db.SaveChanges();
    }

    public void Remove(Author author)
    {
        _db.Authors.Remove(author);
        _db.SaveChanges();
    }
}