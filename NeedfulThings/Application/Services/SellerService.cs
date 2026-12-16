using Humanizer;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Mappers;
using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;


namespace NeedfulThings.Application.Services
{
    public class SellerService(ISellerRepository srepo, SellerMapper smapper)
    {
        public async Task<IEnumerable<SellerDto>> GetAllAsync() 
        {

            var seller = await srepo.GetAllAsync();
            return seller.Select(x => smapper.ToDto(x)).ToList();

        }

        public async Task<SellerDto?> GetById(int id) 
        {
        
            var seller = await srepo.GetById(id);
            if (seller == null)
                return null;
            return smapper.ToDto(seller);
        
        }
        public async Task <SellerDto> AddSeller(SellerCreateDto sellerdto) 
        {
            ValidateSeller(sellerdto);
       
            if (await srepo.TvaExists(sellerdto.Tva))
                throw new InvalidOperationException("Tva deja existant");

            var seller = smapper.ToEntity(sellerdto);
            await srepo.AddSeller(seller);

            return smapper.ToDto(seller);

        }

        public async Task <IEnumerable<SellerBookDto?>> Getbooks(int sellerId) 
        {

            var vendeur = await srepo.GetById(sellerId);
            if (vendeur == null)
                return null;

            var items = await srepo.GetBooks(vendeur);
            var bookdto = items.Select(x => smapper.ToDto(x)).ToList();
            return bookdto;
        }

        public async Task <SellerBookDto?> AddBook(SellerBookCreateDto bookdto, int IdSeller) 
        {

            if (bookdto.QuantityInStock < 0)
                throw new ArgumentException("Le stock doit être supérieur ou égal à zéro.");

            var seller = await srepo.GetById(IdSeller);
            if ( seller == null)
                return null;

            if (await srepo.RelationExist(IdSeller, bookdto.Bookid) != null)
                throw new InvalidOperationException("livre deja present dans le stock");

            var book = await srepo.BookExist(bookdto.Bookid);
            if (book == null)
                return null;

            var item = new SellerItem
            {
                SellerId = IdSeller,
                Seller = seller,
                BookId = book.Id,
                Book = book,
                QuantityInStock = bookdto.QuantityInStock,
                Price = book.Price
            };

            await srepo.AddSellerBook(item);
            return smapper.ToDto(item);
        }

        public async Task <bool> UpdateStock(int idseller, int bookid, SellerBookUpdateDto dto) 
        {
            
            var seller = await srepo.GetById(idseller);
            if (seller == null)
                return false;

            var book = await srepo.BookExist(bookid);
            if(book == null)
                return false;

            var item = await srepo.RelationExist(idseller, bookid);
            if (item == null)
                return false;

            if (dto.Quantity < 0)
                throw new ArgumentException("Le stock doit être supérieur ou égal à zéro.");

            item.QuantityInStock = dto.Quantity;
            await srepo.EditStock(item);
            return true;

        }

        public async Task <bool> RemoveBook(int idseller, int idbook) 
        {
            var item = await srepo.RelationExist(idseller, idbook);
            if(item == null) 
                return false;

            await srepo.RemoveFromStock(item);
            return true;
        }

        private static void ValidateSeller(SellerCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Length > 100)
                throw new ArgumentException("Le nom est obligatoire et fait 100 caractères maximum.");
            if (string.IsNullOrWhiteSpace(dto.Tva) || dto.Tva.Length > 30)
                throw new ArgumentException("Le numéro de TVA est obligatoire et fait 30 caractères maximum.");
        }

    }
}
