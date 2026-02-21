namespace LibrarySystem.Core.Dtos;
 
 public class LoansDto
 {
     public int Id { get; set; }
     public int BookId { get; set; }
     public string? BookTitle { get; set; }
     public int MemberId { get; set; }
     public string? MemberName { get; set; }
     public DateTime StartDate { get; set; }
     public DateTime DueDate { get; set; }
     public DateTime? EndDate { get; set; }
 }