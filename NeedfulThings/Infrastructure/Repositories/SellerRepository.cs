using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Infrastructure.Repositories
{
    public class SellerRepository(NeedfulThingsContext context) : ISellerRepository
    {
        public Task<int> AddSeller(Seller seller)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Seller>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Book>> GetBooks()
        {
            throw new NotImplementedException();
        }

        public Task<Seller?> GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
