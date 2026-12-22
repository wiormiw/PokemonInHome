using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Infrastructure.Identity;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(10);
        builder.Property(user => user.SuspensionReason).HasMaxLength(200);
    }
}
