namespace NeedfulThings.Application.DTOs
{
    public record BookCreateDto
    (
    
        string Title,
        string Isbn,
        int PageCount,
        int StockQuantity ,
        decimal Price ,
        int PublishYear ,
        int AuthorId ,
        int SubjectId


    );
}
