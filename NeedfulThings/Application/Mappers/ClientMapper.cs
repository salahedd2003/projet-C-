using NeedfulThings.Application.DTOs;
using NeedfulThings.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace NeedfulThings.Application.Mappers
{

    [Mapper]
    public partial class ClientMapper
    {

        public partial ClientDto ToDto(Client client);
        public partial Client ToEntity(ClientCreateDto dto);
    }
}
