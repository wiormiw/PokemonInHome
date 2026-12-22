using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class TradeOfferConfiguration : IEntityTypeConfiguration<TradeOffer>
{
    public void Configure(EntityTypeBuilder<TradeOffer> builder)
    {
        builder.ToTable("trade_offers");
        builder.Property(trade => trade.Id).ValueGeneratedNever();
        builder.Property(trade => trade.State).HasConversion<string>().HasMaxLength(10);
        builder.HasOne<Player>().WithMany().HasForeignKey(trade => trade.ProposerId);
        builder.HasOne<Player>().WithMany().HasForeignKey(trade => trade.RecipientId);
        builder.HasOne<OwnedPokemon>().WithMany().HasForeignKey(trade => trade.OfferedPokemonId);
        builder.HasOne<OwnedPokemon>().WithMany().HasForeignKey(trade => trade.RequestedPokemonId);
        // The same offer is open only one time, also after a double tap. The first column finds the other offers for a Pokémon that moved.
        builder.HasIndex(trade => new { trade.OfferedPokemonId, trade.RequestedPokemonId }).IsUnique().HasFilter("state = 'Open'");
        builder.HasIndex(trade => trade.RequestedPokemonId).HasFilter("state = 'Open'");
    }
}
