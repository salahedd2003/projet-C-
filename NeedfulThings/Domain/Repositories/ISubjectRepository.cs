using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Domain.Repositories
{
    public interface ISubjectRepository
    {
        Task<IEnumerable<Subject>> GetAllAsync();
        Task<Subject?> GetById(int id);
        Task<IEnumerable<Book>> GetBooks(int subjectId);
        Task<int> AddSubject(Subject subject);


    }
}
