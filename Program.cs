using LibrarySystem.Cli.UI;
using LibrarySystem.Infrastructure.Data;
using LibrarySystem.Core.Services;

namespace LibrarySystem;

class Program
{
    static void Main(string[] _)
    {
        var db = new LibraryDbContext();
        // data layer
        var authorRepo = new AuthorRepository(db);
        var bookRepo = new BookRepository(db);
        var loanRepo = new LoanRepository(db);
        var memberRepo = new MemberRepository(db);
        
        // domain layer
        var library = new Library(authorRepo, bookRepo, loanRepo,  memberRepo);
        
        // presentation layer
        var menu = new ConsoleMenu(library);
        
        menu.Run();
    }
}