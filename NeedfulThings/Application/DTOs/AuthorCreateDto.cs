namespace NeedfulThings.Application.DTOs
{
    public record AuthorCreateDto
   (
        
        string LastName,
        string FirstName,
        DateOnly BirthDate
        
    );
}
