using System.Windows.Input;

namespace PokemonInHome.Phone.Pages;

public sealed record Move(string Words, ICommand Command, bool IsQuiet = false);
