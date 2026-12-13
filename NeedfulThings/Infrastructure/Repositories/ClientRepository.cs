using Microsoft.EntityFrameworkCore;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Infrastructure.Repositories
{
    public class ClientRepository(NeedfulThingsContext context) : IClientRepository
    {
        public async Task<int> AddClient(Client client)
        {
            context.Clients.Add(client);
            await context.SaveChangesAsync();
            return client.Id;
        }

        public async Task<bool> CaddyExists(Client client)
        {

            
            return await context.Caddies.AnyAsync( x => x.ClientId == client.Id);
        }

        public async Task DeleteClient(Client client)
        {
            context.Clients.Remove(client);
            await context.SaveChangesAsync();
        }

        public async Task<bool> EmailExists(string email, int? id = null)
        {
            return await context.Clients.AnyAsync(x =>  x.Email == email && x.Id != id);
        }

        public async Task<IEnumerable<Client>> GetAllAsync()
        {
            return await context.Clients.OrderBy(c => c.LastName).ToListAsync();
           
        }

        public async Task<Client?> GetById(int id)
        {
            return await context.Clients.FirstOrDefaultAsync(x => x.Id == id); 
        }

        public async Task UpdateClient(Client client)
        {
            context.Clients.Update(client);
            await context.SaveChangesAsync();
        }


    }


}
