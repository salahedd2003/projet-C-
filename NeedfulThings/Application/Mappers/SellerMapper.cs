using NeedfulThings.Application.DTOs;
using NeedfulThings.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace NeedfulThings.Application.Mappers
{
    [Mapper]
    public partial class SellerMapper
    {
        public partial SellerDto ToDto(Seller seller);
        public partial Seller ToEntity(SellerCreateDto sellerdto);
        public partial SellerBookDto ToDto(SellerItem item);
    }
}
