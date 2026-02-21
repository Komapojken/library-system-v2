using LibrarySystem.Core.Entities;
using LibrarySystem.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Data;

public class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _db;

    public LoanRepository(LibraryDbContext db)
    {
        _db = db;
    }
    
    public Loan? GetActiveLoanForBook(int bookId)
    {
        return _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .FirstOrDefault(l =>
                l.BookId == bookId &&
                l.EndDate == null);
    }

    public Loan? GetActiveLoanForReturn(int loanId)
    {
        return _db.Loans
            .Include(l => l.Book)
            .Include(m => m.Member)
            .FirstOrDefault(l => l.Id == loanId &&
                                 l.EndDate == null);
    }

    public bool IsBookBorrowed(int bookId)
    {
        return _db.Loans
            .AsNoTracking()
            .Any(l =>
            l.BookId == bookId &&
            l.EndDate == null);
    }

    public bool LoanExistsById(int Id)
    {
        return _db.Loans
            .AsNoTracking()
            .Any(l => l.Id == Id);
    }

    public List<Loan> ListActiveLoans()
    {
        return _db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Include(l => l.Member)
            .Where(l => l.EndDate == null)
            .ToList();
    }

    public void Add(Loan loan)
    {
        _db.Loans.Add(loan);
        _db.SaveChanges();
    }
    
    public void ReturnLoan(Loan loan)
    {
        _db.Loans.Update(loan);
        _db.SaveChanges();
    }
}