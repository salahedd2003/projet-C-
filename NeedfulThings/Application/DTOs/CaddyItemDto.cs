namespace NeedfulThings.Application.DTOs
{
    public record CaddyItemDto
    (
        int Id,
        int Quantity,
        int BookId,
        string BookTitle,
        int CaddyId
     );
    
}
