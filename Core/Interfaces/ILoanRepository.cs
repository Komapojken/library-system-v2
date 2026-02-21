using LibrarySystem.Core.Entities;

namespace LibrarySystem.Core.Interfaces;

public interface ILoanRepository
{
    Loan? GetActiveLoanForBook(int Id);
    
    Loan? GetActiveLoanForReturn(int Id);
    
    bool IsBookBorrowed(int Id);
    
    bool LoanExistsById(int Id);

    List<Loan> ListActiveLoans();
    
    void Add(Loan loan);
    
    void ReturnLoan(Loan loan);
}