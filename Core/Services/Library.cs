using LibrarySystem.Core.Interfaces;
using LibrarySystem.Core.Dtos;
using LibrarySystem.Core.Entities;

namespace LibrarySystem.Core.Services;

public class Library
{
    private readonly IAuthorRepository _authors;
    private readonly IBookRepository _books;
    private readonly ILoanRepository _loans;
    private readonly IMemberRepository _members;

    public Library(IAuthorRepository authors, IBookRepository books, ILoanRepository loans, IMemberRepository member)
    {
        _authors = authors;
        _books = books;
        _loans = loans;
        _members = member;
    }
    
    public void BorrowBook(int memberId, int bookId)
    {
        var member = _members.FindMemberById(memberId);
        var book = _books.FindBookById(bookId);
        
        if (member == null)
            throw new Exception("Member not found...");

        if (book == null)
            throw new Exception("Book not found...");
        
        if (IsBookBorrowed(bookId))
            throw new Exception("Book is already on loan...");
        
        try
        {
            var loan = new Loan
            {
                MemberId = memberId,
                BookId = bookId,
                StartDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(30),
                EndDate = null
            };
            
            _loans.Add(loan);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to add loan...", ex);
        }
    }

    public void ReturnBook(int loanId)
    {
        var loan = _loans.GetActiveLoanForReturn(loanId);
        
        if (loan == null)
            throw new Exception("Loan not found...");
        
        loan.EndDate = DateTime.UtcNow;
        
        _loans.ReturnLoan(loan);
    }

    public bool LoanExistsById(int id)
    {
        return _loans.LoanExistsById(id);
    }
    
    public bool IsBookBorrowed(int id)
    {
        return _loans.IsBookBorrowed(id);
    }
    
    public List<BooksDto> ListAllBooks()
    {
        return _books.ListAllBooks()
            .Select(b => new BooksDto
                {
                    Id =b.Id,
                    Title = b.Title,
                    Isbn = b.Isbn,
                    PublishDate = b.PublishDate,
                    Authors = b.Authors.Select(a => a.Name).ToList()
                })
            .ToList();
    }
    
    public List<LoansDto> ListActiveLoans()
    {
        return _loans.ListActiveLoans()
            .Select(l => new LoansDto
            {
                Id = l.Id,
                BookId = l.Book.Id,
                BookTitle = l.Book.Title,
                MemberId = l.Member.Id,
                MemberName = l.Member.Name,
                StartDate = l.StartDate,
                DueDate =  l.DueDate,
                EndDate = l.EndDate
            })
            .ToList();
    }

    public int GetActiveLoanCount()
    {
        return _loans.ListActiveLoans()
            .Count(l => l.EndDate == null);
    }

    public List<MembersDto> ListAllMembers()
    {
        return _members.ListAllMembers()
            .Select(m => new MembersDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber
            })
            .ToList();
    }

    public List<AuthorsDto> ListAllAuthors()
    {
        return _authors.ListAllAuthors()
            .Select(a => new AuthorsDto
            {
                Id = a.Id,
                Name = a.Name
            })
            .ToList();
    }

    public void AddMember(string name, string email, string phoneNumber)
    {
        if (!email.Contains("@"))
            throw new Exception("Invalid e-mail address...");
        
        if (_members.ListAllMembers()
            .Any(m => m.Email == email))
            throw new Exception("Member with that e-mail already exists...");

        var member = new Member
        {
            Name = name,
            Email = email,
            PhoneNumber = phoneNumber
        };
        
        _members.Add(member);
    }

    public void EditMember(Member editedMember)
    {
        var member = FindMemberById(editedMember.Id);
        
        if (member == null)
            throw new Exception("Member not found...");
        
        if (!string.IsNullOrWhiteSpace(editedMember.Name))
            member.Name = editedMember.Name;
        
        if (!string.IsNullOrWhiteSpace(editedMember.Email))
        {
            if (!editedMember.Email.Contains("@"))
                throw new Exception("Invalid e-mail address...");
            
            member.Email = editedMember.Email;
        }
        
        if (!string.IsNullOrWhiteSpace(editedMember.PhoneNumber))
            member.PhoneNumber = editedMember.PhoneNumber;
        
        _members.Edit(member);
    }

    public void RemoveMember(int id)
    {
        var member = FindMemberById(id);
        
        if (member == null)
            throw new Exception("Member not found...");
        
        if (_loans.ListActiveLoans()
            .Any(l => l.MemberId == member.Id && l.EndDate == null))
            throw new Exception("Member has active loan...");
        
        _members.Remove(member);
    }

    public bool MemberExistsById(int id)
    {
        return _members.MemberExistsById(id);
    }

    public Member FindMemberById(int id)
    {
        var member =  _members.FindMemberById(id);
        
        if (member == null)
            throw new Exception("Member not found...");
        
        return member;
    }
    
    public void AddBook(string title, string isbn, DateTime publishingDate, string authorName)
    {
        var author = _authors.FindAuthorByName(authorName);
        
        if (author == null)
        {
            AddAuthor(authorName);
            author = _authors.FindAuthorByName(authorName);
        }

        var book = new Book
        {
            Title = title,
            Isbn = isbn,
            PublishDate = publishingDate,
            Authors = new List<Author> { author }
        };
        
        _books.Add(book);
    }

    public void EditBook(Book workingBook)
    {
        var book = _books.FindBookById(workingBook.Id);
        
        if (book == null)
            throw new Exception("Book not found...");
        
        if (!string.IsNullOrWhiteSpace(workingBook.Title))
            book.Title = workingBook.Title;
        
        if (!string.IsNullOrWhiteSpace(workingBook.Isbn))
            book.Isbn = workingBook.Isbn;
        
        if (book.PublishDate != workingBook.PublishDate)
            book.PublishDate = workingBook.PublishDate;

        book.Authors.Clear();

        foreach (var author in workingBook.Authors)
        {
            var dbAuthor = _authors.FindAuthorById(author.Id);

            if (dbAuthor != null)
            {
                book.Authors.Add(dbAuthor);
            }
        }
        
        _books.Update(book);
    }
    
    public void RemoveBook(int id)
    {
        var book = _books.FindBookById(id);
        
        if (book == null)
            throw new Exception("Book not found...");
        
        var isOnLoan = IsBookBorrowed(book.Id);
        
        if (isOnLoan)
            throw new Exception("Book is currently on loan...");
        
        _books.Remove(book);
    }
    
    public Book FindBookById(int id)
    {
        var book = _books.FindBookById(id);
        
        if (book == null)
            throw new Exception("Book not found...");
        
        return book;
    }
    
    public bool BookExistsById(int id)
    {
        return _books.ExistsById(id);
    }
    
    public void AddAuthor(string name)
    {
        var authorExist = AuthorExistsByName(name);
        
        if (authorExist)
            throw new Exception("Author already exists...");
        
        var newAuthor = new Author { Name = name };
        
        _authors.Add(newAuthor);
    }

    public void EditAuthor(int id, string name)
    {
        var author = _authors.FindAuthorById(id);
        
        if (author == null)
            throw new Exception("Author not found...");
        
        if (!string.IsNullOrWhiteSpace(name))
            author.Name = name;
        
        _authors.Edit(author);
    }

    public void RemoveAuthor(int id)
    {
        var author = FindAuthorById(id);
        
        if (author == null)
            throw new Exception("Author not found...");
        
        _authors.Remove(author);
    }
    
    public Author FindAuthorById(int id)
    {
        var author = _authors.FindAuthorById(id);
        
        if (author == null)
            throw new Exception("Author not found...");
        
        return author;
    }

    public Author FindAuthorByName(string name)
    {
        var author = _authors.FindAuthorByName(name);
        
        if (author == null)
            throw new Exception("Author not found...");
        
        return author;
    }
    
    public bool AuthorExistsById(int id)
    {
        return _authors.AuthorExistsById(id);
    }

    private bool AuthorExistsByName(string name)
    {
        return _authors.AuthorExistsByName(name);
    }
    
    public void LoadTestData()
    {
        var anyMembers = _members.ListAllMembers().Any();
        var anyBooks = _books.ListAllBooks().Any();

        if (anyMembers || anyBooks)
            throw new Exception("Some data already exists...");
        
        // inserting authors into the database
        AddAuthor("Terry Pratchett");
        AddAuthor("George Orwell");
        AddAuthor("J.R.R. Tolkien");
        AddAuthor("Astrid Lindgren");
        AddAuthor("Stephen King");
        
        //inserting members into the database
        AddMember("Anna Andersson", "anna@fejkmail.se", "0701234567");
        AddMember("Björn Berg","björn@fejkmail.se","0709876543");
        AddMember("Erik Johansson","erik@fejkmail.se","0729876543");
        AddMember("Maria Karlsson","maria@fejkmail.se","0735551122");
        
        // inserting books into the database
        var author = FindAuthorByName("George Orwell");
        var book = new Book
        {
            Title = "1984",
            Isbn = "9780451524935",
            PublishDate = new DateTime(1949, 6, 8),
            Authors = { author }
        };
        
        _books.Add(book);
        
        author = FindAuthorByName("Terry Pratchett");
        book = new Book
        {
            Title = "Guards! Guards!",
            Isbn = "9780375121675",
            PublishDate = new DateTime(1989, 1, 1),
            Authors = { author }
        };
        
        _books.Add(book);
        
        author = FindAuthorByName("J.R.R. Tolkien");
        book = new Book
        {
            Title = "The Hobbit",
            Isbn = "9780261103344",
            PublishDate = new DateTime(1937, 9, 21),
            Authors = { author }
        };
        
        _books.Add(book);
        
        author = FindAuthorByName("Astrid Lindgren");
        book = new Book
        {
            Title = "Pippi Longstocking",
            Isbn = "9780140309574",
            PublishDate = new DateTime(1945, 11, 26),
            Authors = { author }
        };
        
        _books.Add(book);
        
        author = FindAuthorByName("Stephen King");
        book = new Book
        {
            Title = "The Shining",
            Isbn = "9780385121675",
            PublishDate = new DateTime(1977, 1, 28),
            Authors = { author }
        };
        
        _books.Add(book);
        
        // inserting loans into the database
        var loan = new Loan
        {
            MemberId = 1,
            BookId = 1,
            StartDate = DateTime.Today.AddDays(-10),
            DueDate = DateTime.Today.AddDays(20),
            EndDate = null
        };
        
        _loans.Add(loan);

        loan = new Loan
        {
            MemberId = 1,
            BookId = 2,
            StartDate = DateTime.Today.AddDays(-5),
            DueDate = DateTime.Today.AddDays(25),
            EndDate = null
        };
        
        _loans.Add(loan);        
    }
}