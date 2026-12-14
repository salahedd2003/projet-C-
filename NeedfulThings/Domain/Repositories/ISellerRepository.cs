using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Domain.Repositories
{
    public interface ISellerRepository
    {
        Task <IEnumerable<Seller>> GetAllAsync();
        Task <Seller?> GetById(int id);
        Task<int> AddSeller(Seller seller);
        Task<IEnumerable<SellerItem>> GetBooks(Seller seller);
        Task AddSellerBook(SellerItem item);
        Task EditStock(SellerItem selleritem);
        Task RemoveFromStock(SellerItem selleritem);
        Task<bool> TvaExists(String tva);
        Task<Book?> BookExist(int id);
        Task<SellerItem?> RelationExist(int IdSeller, int IdBook);
    }
}
