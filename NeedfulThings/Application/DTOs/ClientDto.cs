namespace NeedfulThings.Application.DTOs
{
    public record ClientDto
    (
    int Id,
    string LastName,
    string FirstName,
    string Email,
    string Address,
    string PostalCode,
    string City,
    string Country,
    string? Phone
        
    );
}
