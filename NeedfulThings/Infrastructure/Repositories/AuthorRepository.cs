using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace NeedfulThings.Infrastructure.Repositories
{
    public class AuthorRepository(NeedfulThingsContext context) : IAuthorRepository
    {
        public async Task<int> AddAuthor(Author author)
        {
            await context.Authors.AddAsync(author);
            await context.SaveChangesAsync();
            return author.Id;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await context.Authors.OrderBy(n => n.LastName).ToListAsync();
        }

        public  async Task<IEnumerable<Book>> GetBooks(int authorId)
        {
            return await context.Books.
                 Where(b => b.AuthorId == authorId).
                 OrderBy(b => b.Title).ToListAsync();
        }

        public async Task<Author?> GetById(int id)
        {
            return await context.Authors.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAuthor(Author author)
        {
            context.Authors.Update(author);
            await context.SaveChangesAsync();
        }
    }
}
