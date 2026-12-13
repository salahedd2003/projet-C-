using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Domain.Repositories
{
    public interface IClientRepository 
    {
        Task<IEnumerable<Client>> GetAllAsync();
        Task<Client?> GetById(int id);

        Task<int> AddClient(Client client);
        Task UpdateClient(Client client);
        Task DeleteClient(Client client);
        Task<bool> EmailExists(string email, int? id = null);
        Task<bool> CaddyExists(Client client);
    }
}
