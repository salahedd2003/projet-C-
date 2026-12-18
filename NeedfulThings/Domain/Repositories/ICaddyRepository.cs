using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Domain.Repositories
{
    public interface ICaddyRepository
    {
        public Task<IEnumerable<Caddy>> GetAllAsync(DateTime? from,DateTime? to, bool? payed, int? clientId);
        public Task<Caddy?> GetById(int id);
        public Task<int> AddCaddy(Caddy caddy);
        public Task UpdateCaddy(Caddy caddy);
        public Task DeleteCaddy(Caddy caddy);
        public Task<IEnumerable<CaddyItem>> GetCaddyItems(int caddyid);
        public Task<int?> AddCaddyItem( CaddyItem item);
        public Task<bool> UpdateCaddyItem(CaddyItem item);
        public Task<bool> DeleteCaddyItem(CaddyItem item);
        public Task<CaddyItem?> GetCaddyItem(int id);
        public Task<IEnumerable<Book>> GetClientBook(int clientid);

    }
}
