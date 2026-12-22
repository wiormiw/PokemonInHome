namespace PokemonInHome.Mobile;

/// <summary>A refusal of the server, or status 0 when no answer came. The message is for the player.</summary>
public sealed class ApiException(int status, string code, string message) : Exception(message)
{
    public int Status { get; } = status;

    public string Code { get; } = code;
}
