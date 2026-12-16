using NeedfulThings.Application.DTOs;
using NeedfulThings.Application.Mappers;
using NeedfulThings.Domain.Repositories;

namespace NeedfulThings.Application.Services
{
    public class AuthorService(IAuthorRepository repo, AuthorMapper amapper, BookMapper bmapper)
    {

        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {

            var auteurs = await repo.GetAllAsync();
            return auteurs.Select(x => amapper.ToDto(x)).ToList();

        }

        public async Task<AuthorDto?> GetById(int id)
        {
            var auteur = await repo.GetById(id);
            return auteur == null ? null : amapper.ToDto(auteur);
        }

        public async Task<IEnumerable<BookDto>?> GetBooks(int auteurId)
        {
            var auteur = await repo.GetById(auteurId);
            if (auteur == null)
                return null;

            var books = await repo.GetBooks(auteurId);
            return books.Select(x => bmapper.ToDto(x)).ToList();
        }
        private static void Validate(AuthorCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.LastName) || dto.LastName.Length > 50)
                throw new ArgumentException("Le nom est obligatoire et fait 50 caractères maximum.");
            if (string.IsNullOrWhiteSpace(dto.FirstName) || dto.FirstName.Length > 50)
                throw new ArgumentException("Le prénom est obligatoire et fait 50 caractères maximum.");
            if (dto.BirthDate >= DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("La date de naissance doit être antérieure à aujourd'hui.");
        }
        public async Task<AuthorDto> Add(AuthorCreateDto dto)
        {
            Validate(dto);
            var auteur = amapper.ToEntity(dto);
            await repo.AddAuthor(auteur);
            return amapper.ToDto(auteur);
        }
        public async Task<bool> Update(int id, AuthorCreateDto dto)
        {
            var auteur = await repo.GetById(id);
            if (auteur == null)
                return false;

            Validate(dto);

            auteur.LastName = dto.LastName;
            auteur.FirstName = dto.FirstName;
            auteur.BirthDate = dto.BirthDate;

            await repo.UpdateAuthor(auteur);
            return true;
        }


    }
}
