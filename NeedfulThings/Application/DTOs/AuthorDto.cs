namespace NeedfulThings.Application.DTOs
{
    public record AuthorDto
   (
        int Id,
        string LastName,
        string FirstName,
        DateOnly Birthdate
   );
}
