using NeedfulThings.Application.DTOs;
using NeedfulThings.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace NeedfulThings.Application.Mappers
{
    [Mapper]
    public partial class CaddyMapper
    {
        public partial CaddyDto ToDto(Caddy caddy);
        public partial CaddyItemDto ToDto(CaddyItem caddyItem);
    }
}
