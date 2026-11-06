using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Infrastructure.Configurations
{
    public class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable("authors");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(a => a.BirthDate).HasColumnName("birth_date").IsRequired();
            builder.Property(a => a.LastName).HasColumnName("laste_name").HasMaxLength(50).IsRequired();
            builder.Property(a => a.FirstName).HasColumnName("first_name").HasMaxLength(50).IsRequired();
        }
    }
}
