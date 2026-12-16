namespace NeedfulThings.Application.DTOs
{
    public record SellerBookDto(int BookId, string BookTitle, string BookIsbn, int QuantityInStock, decimal Price);
    
}
