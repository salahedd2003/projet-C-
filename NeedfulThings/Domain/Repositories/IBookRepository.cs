using NeedfulThings.Domain.Entities;


namespace NeedfulThings.Domain.Repositories
{
    public interface IBookRepository
    {
        public Task<IEnumerable<Book>> GetAllAsync(int? authorId, int? subjectId, decimal? maxPrice, decimal? minPrice, bool? inStock);
        public Task<Book?> GetById(int id);
        public Task<int> AddBook(Book book);
        public Task RemoveBook(Book book);
        public Task EditBook(Book book);
        public Task<bool> IsbnExists(string isbn);
        public Task<bool> IsUsed(int bookId);
        public Task<bool> AuthorExists(int authorId);
        public Task<bool> SubjectExists(int subjectId);
        public Task<IEnumerable<Caddy>> GetBookCaddies(int bookId);
        public Task<IEnumerable<Seller>> GetBookSellers(int bookId);

    }
}
