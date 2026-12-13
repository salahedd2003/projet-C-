using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Domain.Repositories
{
    public interface IAuthorRepository
    {
        Task<IEnumerable<Author>> GetAllAsync();
        Task<Author?> GetById(int id);
        Task<IEnumerable<Book>> GetBooks(int authorId);
        Task<int> AddAuthor(Author author);
        Task UpdateAuthor(Author author);
    }
}
