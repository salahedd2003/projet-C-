using Microsoft.AspNetCore.Mvc;
using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Mappers;
using NeedfulThings.Domain.Entities;
using NeedfulThings.Domain.Repositories;


namespace NeedfulThings.Application.Services
{
    public class CaddyService(ICaddyRepository crepo, IClientRepository clirepo, IBookRepository brepo,
    CaddyMapper cmapper, BookMapper bmapper, ClientMapper climapper)
    {
        public async Task<IEnumerable<CaddyDto>?> GetAllCaddies(DateTime? from, DateTime? to, bool? payed, int? clientId)
        {

            if (from > DateTime.Now || from > to)
                throw new ArgumentException("Les dates doivent etre saissies correctement");

            var caddies = await crepo.GetAllAsync(from, to, payed, clientId);
            return caddies.Select(x => cmapper.ToDto(x)).ToList();
        }
        public async Task<CaddyDto?> GetById(int id)
        {
            var caddy = await crepo.GetById(id);
            if (caddy == null)
                return null;
            return cmapper.ToDto(caddy);
        }
        public async Task<bool> DeleteCaddy(int id) 
        {
            var caddy = await crepo.GetById(id);
            if (caddy == null)
                return false;

            if (caddy.Payed)
                throw new InvalidOperationException("Caddy deja payé");

            await crepo.DeleteCaddy(caddy);
            return true;
        }
        public async Task<ClientDto?> GetCaddyClient(int id) 
        {
            var caddy = await crepo.GetById(id);
            if (caddy == null)
                return null;

            var client = await clirepo.GetById(caddy.ClientId);
            if (client == null)
                return null;

            return climapper.ToDto(client);

        }  
        public async Task<IEnumerable<CaddyItemDto?>> GetCaddyItems(int idcaddy) 
        {
            var caddy = await crepo.GetById(idcaddy);
            if (caddy == null)
                return null;

            var items = await crepo.GetCaddyItems(idcaddy);
            return items.Select(x => cmapper.ToDto(x)).ToList();
            
        }

        public async Task<bool> AddCaddyitem(CaddyItemCreateDto dto, int caddyId) 
        {
            var caddy = await crepo.GetById(caddyId);
            if (caddy == null)
                return false;

            var book = await brepo.GetById(dto.BookId);
            if (book == null)
                throw new ArgumentException("ID saissie ne correspand a aucune livre en stock.");

            if (dto.Quantity > book.StockQuantity)
                throw new ArgumentException("La quantité demandée est supperieur a celle du stock");

            if (dto.Quantity <= 0)
                throw new ArgumentException("La quantité demandée doit etre supperieur 0");

            if (caddy.Payed)
                throw new InvalidOperationException("Le panier est deja payé");

            if (await crepo.GetCaddyItem(caddyId, dto.BookId) != null)
                throw new InvalidOperationException("Ce livre est déjà dans le panier.");

            var item = new CaddyItem { CaddyId = caddyId, BookId = dto.BookId, Quantity = dto.Quantity };
            await crepo.AddCaddyItem(item);
            caddy.Amount += dto.Quantity * book.Price;
            await crepo.UpdateCaddy(caddy);
            return true;

        }

        public async Task<bool> UpdateCaddyItem(CaddyItemUpdateDto dto, int bookid, int caddyid) 
        {
            var caddy = await crepo.GetById(caddyid);
            if (caddy == null)
                return false;

            var item = await crepo.GetCaddyItem(caddyid, bookid);
            if (item == null)
                return false;

            var book = await brepo.GetById(bookid);
            if (book == null)
                throw new ArgumentException("ID saissie ne correspand a aucune livre en stock.");

            if (dto.Quantity > book.StockQuantity)
                throw new ArgumentException("La quantité demandée est supperieur a celle du stock");

            if (dto.Quantity <= 0)
                throw new ArgumentException("La quantité demandée doit etre supperieur 0");

            if (caddy.Payed)
                throw new InvalidOperationException("Le panier est deja payé");

            caddy.Amount += (dto.Quantity - item.Quantity) * book.Price;
            item.Quantity = dto.Quantity;
            await crepo.UpdateCaddyItem(item);
            return true;
        }

        public async Task<bool> DeleteCaddyItem(int caddyid, int bookid) 
        {
            var caddy = await crepo.GetById(caddyid);
            if (caddy == null)
                return false;

            var item = await crepo.GetCaddyItem(caddyid, bookid);
            if (item == null)
                return false;

            var book = await brepo.GetById(bookid);
            if (book == null)
                throw new ArgumentException("ID saissie ne correspand a aucune livre en stock.");

            if (caddy.Payed)
                throw new InvalidOperationException("Le panier est deja payé");

            caddy.Amount -= item.Quantity * book.Price;
            await crepo.DeleteCaddyItem(item);
            await crepo.UpdateCaddy(caddy);
            return true;
        }

        public async Task<IEnumerable<CaddyDto>?> GetClientCaddies(int clientid, DateTime? from, DateTime? to, bool? payed) 
        {
            var client = await clirepo.GetById(clientid);
            if (client == null)
                return null;

            if (from > DateTime.Now || from > to)
                throw new ArgumentException("Les dates doivent etre saissies correctement");

            var caddies = await crepo.GetAllAsync(from, to, payed, clientid);
            return caddies.Select(x => cmapper.ToDto(x)).ToList();


        }

        public async Task<CaddyDto?> AddClientCaddy(int idclient) 
        {
            var client = await clirepo.GetById(idclient);
            if (client == null)
                return null;

            Caddy caddy = new Caddy { ClientId = idclient, Date = DateTime.Now, Amount = 0, Payed = false };
            await crepo.AddCaddy(caddy);
            return cmapper.ToDto(caddy);

        }

        public async Task<IEnumerable<BookDto?>?> GetClientBooks(int idclient) 
        {
            var client = await clirepo.GetById(idclient);
            if (client == null)
                return null;

            var books = await crepo.GetClientBooks(idclient);
            if (books == null)
                return null;

            return books.Select(x => bmapper.ToDto(x)).ToList();
        }
        public async Task<bool> PayeCaddy(int idcaddy) 
        {
            var caddy = await crepo.GetById(idcaddy);
            if(caddy == null)
                return false;

            var client = await clirepo.GetById(caddy.ClientId);
            if (client == null)
                return false;

            if (caddy.Payed)
                throw new InvalidOperationException("Caddy deja payé.");

            var items = await crepo.GetCaddyItems(idcaddy);
            if (!items.Any())
                throw new InvalidOperationException("Caddy vide.");

            foreach( var item in items) 
            {
                if (item.Book.StockQuantity < item.Quantity)
                    throw new InvalidOperationException("Quantité demandée supperieur a celle du stock.");
            }

            foreach (var item in items)
                item.Book.StockQuantity -= item.Quantity;

            caddy.Payed = true;
            await crepo.UpdateCaddy(caddy);
            return true;

        }

    }
}
