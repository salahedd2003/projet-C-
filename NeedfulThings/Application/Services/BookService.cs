using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Mappers;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Application.Services
{
    public class BookService(IBookRepository brepo,IAuthorRepository arepo, ISubjectRepository srepo, SubjectMapper smapper, AuthorMapper amapper, BookMapper bmapper, CaddyMapper cmapper, SellerMapper sellermapper)
    {
        public async Task <IEnumerable<BookDto>> GetAll(int? authorId, int? subjectId, decimal? maxPrice, decimal? minPrice, bool? inStock) 
        {
            var books = await brepo.GetAllAsync(authorId, subjectId, maxPrice, minPrice, inStock);
            return books.Select(x => bmapper.ToDto(x)).ToList();
        }

        public async Task<BookDto?> GetById(int id) 
        {
            var book = await brepo.GetById(id);
            if(book == null) 
                return null;

            return bmapper.ToDto(book);
        }

        public async Task<BookDto> AddBook(BookCreateDto dto) 
        {
            ValidateBook(dto);
            if(! await brepo.AuthorExists(dto.AuthorId))
                throw new ArgumentException("L'auteur n'existe pas.");

            if (!await brepo.SubjectExists(dto.SubjectId))
                throw new ArgumentException("Le sujet n'existe pas.");

            if(await brepo.IsbnExists(dto.Isbn))
                throw new InvalidOperationException("Cet ISBN existe déjà.");

            var book = bmapper.ToEntity(dto);
            await brepo.AddBook(book);
            return bmapper.ToDto(book);
        }

        public async Task<bool> UpdateBook(int id , BookCreateDto dto) 
        {
            
            var book = await brepo.GetById(id);
            if (book == null)
                return false;

            if (!await brepo.AuthorExists(dto.AuthorId))
                throw new ArgumentException("L'auteur n'existe pas.");

            if (!await brepo.SubjectExists(dto.SubjectId))
                throw new ArgumentException("Le sujet n'existe pas.");

            ValidateBook(dto);

            if (dto.Isbn != book.Isbn)
                throw new ArgumentException("L'ISBN ne peut pas être modifié.");

            book.Title = dto.Title;
            book.PageCount = dto.PageCount;
            book.StockQuantity = dto.StockQuantity;
            book.Price = dto.Price;
            book.PublishYear = dto.PublishYear;
            book.AuthorId = dto.AuthorId;
            book.SubjectId = dto.SubjectId;
            await brepo.EditBook(book);

            return true;

        }

        public async Task<bool> DeleteBook(int idbook) 
        {
            var book = await brepo.GetById(idbook);
            if(book == null)
                return false;



            if (await brepo.IsUsed(idbook))
                throw new InvalidOperationException("Le livre ne peut pas etre supprimé (present dans selleritems ou caddy).");

            await brepo.RemoveBook(book);
            return true;


        }

        public async Task<AuthorDto?> GetAuthorBook(int bookid) 
        {

            var book = await brepo.GetById(bookid);
            if (book == null)
                return null;

            var auteur = await arepo.GetById(book.AuthorId);
            if (auteur == null)
                return null;

            return amapper.ToDto(auteur);
        } 

        public async Task<SubjectDto?> GetSubjectBook(int bookid) 
        {
            var book = await brepo.GetById(bookid);
            if (book == null)
                return null;

            var sujet = await srepo.GetById(book.SubjectId);
            if (sujet == null)
                return null;

            return smapper.ToDto(sujet);

           
        }
        public async Task<IEnumerable<CaddyDto>?> GetBookCaddies(int bookid) 
        {

            var book = await brepo.GetById(bookid);
            if (book == null)
                return null;

            var caddies = await brepo.GetBookCaddies(bookid);
            return caddies.Select(x => cmapper.ToDto(x)).ToList();
        }

        public async Task<IEnumerable<SellerDto>?> GetBookSellers(int bookid) 
        {
            var book = await brepo.GetById(bookid);
            if (book == null)
                return null;

            var sellers = await brepo.GetBookSellers(bookid);
            return sellers.Select(x => sellermapper.ToDto(x)).ToList();
        }

        public async Task<bool> UpdateBookAuthor(int bookid,BookAuthorUpdateDto dto) 
        {
            var book = await brepo.GetById(bookid);
            if (book == null)
                return false;
           
           var author = await brepo.AuthorExists(dto.AuthorId);
            if (!author)
                throw new ArgumentException("l'Auteur n'existe pas.");

            book.AuthorId = dto.AuthorId;
            await brepo.EditBook(book);
            return true;

        }

        public async Task<bool> UpdateBookSubject(int bookid, BookSubjectUpdateDto dto)
        {
            var book = await brepo.GetById(bookid);
            if (book == null)
                return false;

            var subject = await brepo.SubjectExists(dto.SubjectId);
            if (!subject)
                throw new ArgumentException("Le Sujet n'existe pas.");

            book.SubjectId = dto.SubjectId;
            await brepo.EditBook(book);
            return true;

        }

        private static void ValidateBook(BookCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Length > 200)
                throw new ArgumentException("Le titre est obligatoire et doit faire 200 caractères maximum.");

            if (!IsValidIsbn13(dto.Isbn))
                throw new ArgumentException("L'ISBN doit être un ISBN-13 valide.");

            if (dto.PageCount <= 0)
                throw new ArgumentException("Le nombre de pages doit être supérieur à 0.");

            if (dto.StockQuantity < 0)
                throw new ArgumentException("Le stock ne peut pas être négatif.");

            if (dto.Price <= 0)
                throw new ArgumentException("Le prix doit être supérieur à 0.");

            if (dto.PublishYear < 1450 || dto.PublishYear > DateTime.Now.Year)
                throw new ArgumentException($"L'année de publication doit être comprise entre 1450 et {DateTime.Now.Year}.");
        }

        private static bool IsValidIsbn13(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn) || isbn.Length != 13 || !isbn.All(char.IsDigit))
                return false;

            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int digit = isbn[i] - '0';
                sum += (i % 2 == 0) ? digit : digit * 3;
            }

            int check = (10 - (sum % 10)) % 10;
            return check == isbn[12] - '0';
        }
    }
}
