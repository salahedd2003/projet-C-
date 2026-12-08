using Microsoft.EntityFrameworkCore;
using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Infrastructure.Repositories
{
    public class SubjectRepository(NeedfulThingsContext context) : ISubjectRepository
    {
        public async Task<int> AddSubject(Subject subject)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Subject>> GetAllAsync()
        {
            return await context.Subjects.OrderBy(n => n.Name).ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetBooks(int subjectId)
        {
            return await context.Subjects.FirstOrDefault(d => d.Id = subjectId).Include(d => d.Books);
        }

        public async Task<Subject?> GetById(int id)
        {
            return await context.Subjects
                .FirstOrDefault(t => t.Id = id);
        }
    }
}
