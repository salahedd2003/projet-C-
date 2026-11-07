using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NeedfulThings.Domain.Entities;

namespace NeedfulThings.Infrastructure.Configurations
{
    public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            builder.ToTable("subjects");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .HasColumnName("id").
                ValueGeneratedOnAdd();
            builder.Property(x=> x.Name).HasColumnName("name")
                .IsRequired().
                HasMaxLength(50);
            builder.HasIndex(x => x.Name).IsUnique();
        }
    }
}
