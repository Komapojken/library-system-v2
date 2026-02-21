using LibrarySystem.Core.Entities;

namespace LibrarySystem.Core.Interfaces;

public interface IMemberRepository
{
    Member? FindMemberById(int id);
    
    List<Member> ListAllMembers();
    
    void Add(Member member);
    
    void Edit(Member member);
    
    void Remove(Member member);
    
    bool MemberExistsById(int id);
}