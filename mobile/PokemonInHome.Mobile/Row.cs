using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone;

/// <summary>One line of a list: who, what, and up to two answers.</summary>
public sealed record Row(string Name, string About, string? Yes = null, Func<Task>? OnYes = null, string? No = null, Func<Task>? OnNo = null)
{
    public bool HasYes => Yes is not null;

    public bool HasNo => No is not null;

    public bool HasAnswer => HasYes || HasNo;

    public ICommand YesCommand { get; } = new AsyncRelayCommand(OnYes ?? (() => Task.CompletedTask));

    public ICommand NoCommand { get; } = new AsyncRelayCommand(OnNo ?? (() => Task.CompletedTask));
}
