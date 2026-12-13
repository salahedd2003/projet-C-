using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Mappers;
using NeedfulThings.Domain.Repositories;


namespace NeedfulThings.Application.Services
{
    public class ClientService(IClientRepository repo , ClientMapper cmapper)
    {
        public async Task<ClientDto> AddClient(ClientCreateDto clientdto)
        {
            ValidateClient(clientdto);
            

            if (await repo.EmailExists(clientdto.Email))
                throw new InvalidOperationException("Email deja existant");

            var client = cmapper.ToEntity(clientdto);
            await repo.AddClient(client);
            return cmapper.ToDto(client);

        }

        public async Task<bool> DeleteClient(int id)
        {
            var clientfound = await  repo.GetById(id);
            if (clientfound == null)
                return false;
            var found = await repo.CaddyExists(clientfound);
            if(found)
                throw new InvalidOperationException("Client ne peut pas etre supprimé");


            await repo.DeleteClient(clientfound);
            return true;
        }

        public async Task<IEnumerable<ClientDto>> GetAllAsync()
        {
            var client = await repo.GetAllAsync();
            return client.Select(c => cmapper.ToDto(c)).ToList();

        }

        public async Task<ClientDto?> GetById(int id)
        {
            var client = await repo.GetById(id);
            return client == null ? null : cmapper.ToDto(client);
        }

        public async Task<bool> UpdateClient(int id, ClientCreateDto clientdto)
        {
            var client = await repo.GetById(id);
            if (client == null) 
                return false;

            ValidateClient(clientdto);

            if (clientdto.Email != client.Email && await repo.EmailExists(clientdto.Email))
                throw new InvalidOperationException("Cet email est déjà utilisé.");

            client.FirstName = clientdto.FirstName;
            client.LastName = clientdto.LastName;
            client.Email = clientdto.Email;
            client.Phone = clientdto.Phone;
            client.Address = clientdto.Address;
            client.PostalCode = clientdto.PostalCode;
            client.City = clientdto.City;
            client.Country = clientdto.Country;

            await repo.UpdateClient(client);
            return true;

        }

        private static void ValidateClient(ClientCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.LastName) || dto.LastName.Length > 50)
                throw new ArgumentException("Le nom est obligatoire et fait 50 caractères maximum.");
            if (string.IsNullOrWhiteSpace(dto.FirstName) || dto.FirstName.Length > 50)
                throw new ArgumentException("Le prénom est obligatoire et fait 50 caractères maximum.");
            if (string.IsNullOrWhiteSpace(dto.Address) || dto.Address.Length > 200)
                throw new ArgumentException("L'adresse est obligatoire et fait 50 caractères maximum.");
            if(string.IsNullOrWhiteSpace(dto.City) || dto.City.Length > 100)
                throw new ArgumentException("La ville est obligatoire et fait 60 caractères maximum.");
            if(string.IsNullOrWhiteSpace(dto.Country) || dto.Country.Length > 100)
                throw new ArgumentException("Le pays est obligatoire et fait 60 caractères maximum.");
            if(string.IsNullOrWhiteSpace(dto.PostalCode) || dto.PostalCode.Length > 20)
                throw new ArgumentException("Le code postal est obligatoire et fait 5 caractères maximum.");
            if (string.IsNullOrWhiteSpace(dto.Email) || dto.Email.Length > 254)
                throw new ArgumentException("L'Email est obligatoire et fait 200 caractères maximum.");
            if (dto.Phone != null && dto.Phone.Length > 30)
                throw new ArgumentException("Le téléphone fait 30 caractères maximum.");
        }
    }
}
