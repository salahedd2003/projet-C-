
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Mappers;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Application.Services
{
    public class SubjectService(ISubjectRepository repo, SubjectMapper smapper, BookMapper bmapper)
    {
        public async Task<IEnumerable<SubjectDto>> GetAllAsync() 
        {

            var subjects = await repo.GetAllAsync();
            return subjects.Select(x => smapper.ToDto(x)).ToList();
        
        }

        public async Task<SubjectDto?> GetById(int id)
        {
            var sujet = await repo.GetById(id);
            return sujet == null ? null  : smapper.ToDto(sujet);
        }

        public async Task<IEnumerable<BookDto>?> GetBooks(int subjectId)
        {
            var sujet = await repo.GetById(subjectId);
            if (sujet == null)
                return null;

            var books = await repo.GetBooks(subjectId);
            return books.Select(x => bmapper.ToDto(x)).ToList(); 
        }
    }
}
