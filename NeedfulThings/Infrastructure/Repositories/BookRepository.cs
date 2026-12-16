using Microsoft.EntityFrameworkCore;
using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Infrastructure.Repositories
{
    public class BookRepository(NeedfulThingsContext context) : IBookRepository
    {
        public async Task<int> AddBook(Book book)
        {
            context.Books.Add(book);
            await context.SaveChangesAsync();
            return book.Id;

        }

        public async Task<bool> AuthorExists(int authorId)
        {
            return await context.Authors.AnyAsync(x => x.Id == authorId);
        }

        public async Task EditBook(Book book)
        {
            context.Books.Update(book);
            await context.SaveChangesAsync();
            
        }

        public async Task<IEnumerable<Book>> GetAllAsync(int? authorId, int? subjectId, decimal? maxPrice, decimal? minPrice, bool? inStock)
        {
            var query = context.Books.AsQueryable();

            if(authorId != null)
                query = query.Where(x => x.AuthorId == authorId);

            if(subjectId != null)
                query = query.Where(x => x.SubjectId == subjectId);

            if(maxPrice != null)
                query = query.Where(x => x.Price <=  maxPrice);

            if(minPrice != null)
                query = query.Where(x => x.Price >= minPrice);

            if(inStock != null)
                if(inStock == true)
                    query = query.Where(x => x.StockQuantity > 0);
                else
                    query = query.Where(x => x.StockQuantity == 0);


            return await query.OrderBy(b => b.Title).ToListAsync();
        }

        public async Task<IEnumerable<Caddy>> GetBookCaddies(int bookId)
        {
          return await context.CaddyItems.Where(x => x.BookId == bookId).Select(x => x.Caddy).ToListAsync();
        }

        public async Task<IEnumerable<Seller>> GetBookSellers(int bookId)
        {
            return await context.SellerItems.Where(x => x.BookId == bookId).Select(x => x.Seller).ToListAsync();
        }
           

        public async Task<Book?> GetById(int id)
        {
            return await context.Books.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> IsbnExists(string isbn)
        {
            return await context.Books.AnyAsync(x => x.Isbn == isbn);
        }

        public async Task<bool> IsUsed(int bookId)
        {
           if( await context.SellerItems.AnyAsync(x => x.BookId ==  bookId) || await context.CaddyItems.AnyAsync(x => x.BookId == bookId)) 
                return true;
            return false;
        }

        public async Task RemoveBook(Book book)
        {
            context.Books.Remove(book);
            await context.SaveChangesAsync();
            
        }

        public async Task<bool> SubjectExists(int subjectId)
        {
            return await context.Subjects.AnyAsync(x => x.Id == subjectId);
        }
    }
}
