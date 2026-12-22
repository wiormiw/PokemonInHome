using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Battles;

public static class TypeChart
{
    // A row for each attack type and a column for each defense type, both in the order of PokemonType.
    // 0: no effect, h: half, 1: normal, 2: double.
    private static readonly string[] Chart =
    [
        /* Normal   */ "111111111111h011h1",
        /* Fire     */ "1hh122111112h1h121",
        /* Water    */ "12h1h111211121h111",
        /* Electric */ "112hh111021111h111",
        /* Grass    */ "1h21h11h2h1h21h1h1",
        /* Ice      */ "1hh12h1122111121h1",
        /* Fighting */ "2111121h1hhh20122h",
        /* Poison   */ "1111211hh111hh1102",
        /* Ground   */ "1212h112101h211121",
        /* Flying   */ "111h21211112h111h1",
        /* Psychic  */ "1111112211h11110h1",
        /* Bug      */ "1h1121hh1h211h12hh",
        /* Rock     */ "121112h1h2121111h1",
        /* Ghost    */ "011111111121121h11",
        /* Dragon   */ "1111111111111121h0",
        /* Dark     */ "111111h11121121h1h",
        /* Steel    */ "1hhh121111112111h2",
        /* Fairy    */ "1h11112h11111122h1",
    ];

    public static double Effectiveness(PokemonType attack, PokemonType first, PokemonType? second) =>
        Against(attack, first) * (second is { } other ? Against(attack, other) : 1);

    private static double Against(PokemonType attack, PokemonType defense) => Chart[(int)attack][(int)defense] switch
    {
        '0' => 0,
        'h' => 0.5,
        '2' => 2,
        _ => 1,
    };
}
