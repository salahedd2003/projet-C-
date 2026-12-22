using Microsoft.EntityFrameworkCore;
using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Infrastructure.Repositories
{
    public class CaddyRepository(NeedfulThingsContext context) : ICaddyRepository
    {
        public async Task<int> AddCaddy(Caddy caddy)
        {
            context.Caddies.Add(caddy);
            await context.SaveChangesAsync();
            return caddy.Id;
            
        }

        public async Task AddCaddyItem(CaddyItem item)
        {
            context.CaddyItems.Add(item);
            await context.SaveChangesAsync();
        }

        public async Task DeleteCaddy(Caddy caddy)
        {
            
            context.Caddies.Remove(caddy);
            await context.SaveChangesAsync();
        }

        public async Task DeleteCaddyItem(CaddyItem item)
        {

            context.CaddyItems.Remove(item);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Caddy>> GetAllAsync(DateTime? from, DateTime? to, bool? payed, int? clientId)
        {
            var query = context.Caddies.AsQueryable();

            if (clientId != null)
                query = query.Where(x => x.ClientId == clientId);

            if (payed != null)
                query = query.Where(x => x.Payed == payed);

            if (from != null)
                query = query.Where(x => x.Date >= from);

            if (to != null)
                query = query.Where(x => x.Date < to.Value.AddDays(1));



            return await query.OrderBy(x => x.Date).ToListAsync();
        }

        public async Task<Caddy?> GetById(int id)
        {
            return await context.Caddies.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<CaddyItem?> GetCaddyItem(int caddyid, int bookid)
        {
            return await context.CaddyItems.FirstOrDefaultAsync(x => x.BookId == bookid && x.CaddyId == caddyid);
          
        }

        public async Task<IEnumerable<CaddyItem>> GetCaddyItems(int caddyid)
        {
            return await context.CaddyItems.Where(x => x.CaddyId == caddyid).Include(x => x.Book).ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetClientBooks(int clientid)
        {
            return await context.CaddyItems.Where(x => x.Caddy.ClientId == clientid && x.Caddy.Payed ).Select(x => x.Book).Distinct().ToListAsync();
            
        }

        public async Task UpdateCaddy(Caddy caddy)
        {
            context.Caddies.Update(caddy);
            await context.SaveChangesAsync();
        }

        public async Task UpdateCaddyItem(CaddyItem item)
        {
            context.CaddyItems.Update(item);
            await context.SaveChangesAsync();
        }
    }
}
