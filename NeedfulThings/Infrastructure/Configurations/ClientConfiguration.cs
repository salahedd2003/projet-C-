using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Infrastructure.Configurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("clients");
            builder.HasKey( x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(x => x.FirstName).HasColumnName("prenom").HasMaxLength(50).IsRequired();
            builder.Property(x => x.LastName).HasColumnName("nom").HasMaxLength(50).IsRequired();
            builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(254).IsRequired();
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Address).HasColumnName("adresse").HasMaxLength(200).IsRequired();
            builder.Property(x => x.PostalCode).HasColumnName("code_postal").HasMaxLength(20).IsRequired();
            builder.Property(x => x.City).HasColumnName("ville").HasMaxLength(100).IsRequired();
            builder.Property(x => x.Country).HasColumnName("pays").HasMaxLength(100).IsRequired();
            builder.Property(x => x.Phone).HasColumnName("telephone").HasMaxLength(30);

        }
    }
}
