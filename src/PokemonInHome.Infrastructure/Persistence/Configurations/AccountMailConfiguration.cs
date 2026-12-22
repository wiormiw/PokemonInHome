using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Infrastructure.Identity;
using PokemonInHome.Infrastructure.Mail;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class AccountMailConfiguration : IEntityTypeConfiguration<AccountMail>
{
    public void Configure(EntityTypeBuilder<AccountMail> builder)
    {
        builder.ToTable("account_mails");
        builder.Property(mail => mail.Kind).HasConversion<string>().HasMaxLength(20);
        builder.HasOne<AppUser>().WithMany().HasForeignKey(mail => mail.UserId);
        builder.HasIndex(mail => mail.NextAttemptAt);
    }
}
