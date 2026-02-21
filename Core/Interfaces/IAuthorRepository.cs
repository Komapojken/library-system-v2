using LibrarySystem.Core.Entities;

namespace LibrarySystem.Core.Interfaces;

public interface IAuthorRepository
{
    Author? FindAuthorById(int id);
    
    Author? FindAuthorByName(string name);
    
    bool AuthorExistsById(int id);
    
    bool AuthorExistsByName(string name);
    
    List<Author> ListAllAuthors();
    
    void Add(Author author);
    
    void Edit(Author author);
    
    void Remove(Author author);
}