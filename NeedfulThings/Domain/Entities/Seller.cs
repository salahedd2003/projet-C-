namespace NeedfulThings.Domain.Entities;

public class Seller
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Tva { get; set; } = string.Empty;

    public ICollection<SellerItem> SellerItems { get; set; } = new List<SellerItem>();
}