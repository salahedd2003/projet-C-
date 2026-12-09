using Microsoft.EntityFrameworkCore;
using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Infrastructure.Repositories
{
    public class SubjectRepository(NeedfulThingsContext context) : ISubjectRepository
    {
        public async Task<int> AddSubject(Subject subject)
        {
            await context.Subjects.AddAsync(subject);
            await context.SaveChangesAsync();
            return subject.Id;
        }

        public async Task<IEnumerable<Subject>> GetAllAsync()
        {
            return await context.Subjects.OrderBy(n => n.Name).ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetBooks(int subjectId)
        {
            return await context.Books.
                Where(b => b.SubjectId == subjectId).
                OrderBy(b => b.Title).ToListAsync();
        }

        public async Task<Subject?> GetById(int id)
        {
            return await context.Subjects
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
