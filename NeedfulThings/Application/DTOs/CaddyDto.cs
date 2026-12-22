namespace NeedfulThings.Application.DTOs
{
    public record CaddyDto
    (
        int Id,
        int ClientId,
        DateOnly Date,
        decimal Amount,
        bool Payed
        );
}
