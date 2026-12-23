using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone;

/// <summary>One line of a list: who, what, up to two answers, and what a tap opens.</summary>
public sealed record Row(string Name, string About, string? Yes = null, Func<Task>? OnYes = null, string? No = null, Func<Task>? OnNo = null, Func<Task>? OnOpen = null, ImageSource? Face = null, IReadOnlyList<Shown>? Pictures = null)
{
    public bool HasYes => Yes is not null;

    public bool HasNo => No is not null;

    public bool HasAnswer => HasYes || HasNo;

    public bool HasFace => Face is not null;

    public bool HasPictures => Pictures is not null;

    public bool CanOpen => OnOpen is not null;

    public ICommand YesCommand { get; } = new AsyncRelayCommand(OnYes ?? (() => Task.CompletedTask));

    public ICommand NoCommand { get; } = new AsyncRelayCommand(OnNo ?? (() => Task.CompletedTask));

    public ICommand OpenCommand { get; } = new AsyncRelayCommand(OnOpen ?? (() => Task.CompletedTask));
}
