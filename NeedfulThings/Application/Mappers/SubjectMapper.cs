using NeedfulThings.Application.DTOs;
using NeedfulThings.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace NeedfulThings.Application.Mappers
{

    [Mapper]
    public partial class SubjectMapper
    {
        public partial SubjectDto ToDto(Subject entity);
    }
}
