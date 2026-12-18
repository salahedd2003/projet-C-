using NeedfulThings.Application.DTOs;
using NeedfulThings.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace NeedfulThings.Application.Mappers
{
    [Mapper]
    public partial class BookMapper
    {
        public partial BookDto ToDto(Book entity);
        public partial Book ToEntity(BookCreateDto dto);
    }
}