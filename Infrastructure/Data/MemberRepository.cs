using LibrarySystem.Core.Interfaces;
using LibrarySystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Data;

public class MemberRepository : IMemberRepository
{
    private readonly LibraryDbContext _db;

    public MemberRepository(LibraryDbContext db)
    {
        _db = db;
    }
    
    public Member? FindMemberById(int id)
    {
        return _db.Members
            .FirstOrDefault(m => m.Id == id);
    }

    public List<Member> ListAllMembers()
    {
        return _db.Members
            .AsNoTracking()
            .ToList();
    }

    public void Add(Member member)
    {
        _db.Members.Add(member);
        _db.SaveChanges();
    }

    public void Edit(Member member)
    {
        _db.Members.Update(member);
        _db.SaveChanges();
    }

    public void Remove(Member member)
    {
        _db.Members.Remove(member);
        _db.SaveChanges();
    }

    public bool MemberExistsById(int id)
    {
        return _db.Members
            .AsNoTracking()
            .Any(m => m.Id == id);
    }
}