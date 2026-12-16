using Microsoft.EntityFrameworkCore;
using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Infrastructure.Repositories
{
    public class SellerRepository(NeedfulThingsContext context) : ISellerRepository
    {
        public async Task<int> AddSeller(Seller sellerobj)
        {
            await context.Sellers.AddAsync(sellerobj);
            await context.SaveChangesAsync();
            return sellerobj.Id;
        }

        public async Task AddSellerBook(SellerItem item)
        {
            await context.SellerItems.AddAsync(item);
            await context.SaveChangesAsync();

        }

        public async Task<Book?> BookExist(int id)
        {
            return await context.Books.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task EditStock(SellerItem selleritem)
        {
            context.SellerItems.Update(selleritem);
            await context.SaveChangesAsync();

        }

        public async Task<IEnumerable<Seller>> GetAllAsync()
        {
            return await context.Sellers.OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<IEnumerable<SellerItem>> GetBooks(Seller seller)
        {
            var item = await context.SellerItems.Include(x => x.Book).Where(x => x.SellerId == seller.Id).ToListAsync();
            return item;

        }


        public async Task<Seller?> GetById(int id)
        {
            return await context.Sellers.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<SellerItem?> RelationExist(int IdSeller, int IdBook)
        {
            return await context.SellerItems.FirstOrDefaultAsync(x => x.SellerId == IdSeller && x.BookId == IdBook);
        }

        public async Task RemoveFromStock(SellerItem selleritem)
        {
            context.SellerItems.Remove(selleritem);
            await context.SaveChangesAsync();
        }

        public async Task<bool> TvaExists(string tva)
        {
            return await context.Sellers.AnyAsync(x => x.Tva == tva);
            
        }
    }
}
