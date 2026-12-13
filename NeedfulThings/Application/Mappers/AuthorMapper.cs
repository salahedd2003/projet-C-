using NeedfulThings.Application.DTOs;
using NeedfulThings.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace NeedfulThings.Application.Mappers
{
    [Mapper]
    public partial class AuthorMapper
    {
        public partial AuthorDto ToDto(Author entity);
        public partial Author ToEntity(AuthorCreateDto dto);
    }
}