using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductService.Domain.ForbiddenPhrases;
using ProductService.Domain.ForbiddenPhrases.ValueObjects;

namespace ProductService.Infrastructure.Persistence.Configurations;

internal sealed class ForbiddenPhraseConfiguration : IEntityTypeConfiguration<ForbiddenPhrase>
{
    public void Configure(EntityTypeBuilder<ForbiddenPhrase> builder)
    {
        builder.ToTable("ForbiddenPhrases");

        builder.HasKey(phrase => phrase.Id);
        builder.Property(phrase => phrase.Id)
            .HasConversion(
                id => id.Value,
                value => ForbiddenPhraseId.Create(value))
            .ValueGeneratedNever();

        builder.Property(phrase => phrase.Text)
            .HasColumnType("citext")
            .IsRequired();

        builder.HasIndex(phrase => phrase.Text)
            .IsUnique();
    }
}
