using System.Windows.Input;

namespace PokemonInHome.Phone;

/// <summary>One answer on a sheet.</summary>
public sealed record Choice(string Text, bool IsDanger = false, bool IsMain = false)
{
    public ICommand? Command { get; init; }
}
