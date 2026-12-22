namespace PokemonInHome.Mobile.Tests;

public sealed class ServerAddressTests
{
    [Theory]
    [InlineData("game.example.com", "https://game.example.com")]
    [InlineData(" https://game.example.com/some/page ", "https://game.example.com")]
    [InlineData("localhost:5080", "http://localhost:5080")]
    [InlineData("192.168.1.20:5080", "http://192.168.1.20:5080")]
    [InlineData("http://10.0.2.2:5080", "http://10.0.2.2:5080")]
    public void It_becomes_the_address_of_a_server(string text, string expected) => ServerAddress.Parse(text).ShouldBe(expected);

    [Theory]
    [InlineData("")]
    [InlineData("not an address")]
    [InlineData("ftp://game.example.com")]
    // The password would go over the internet for everybody to read.
    [InlineData("http://game.example.com")]
    [InlineData("http://172.32.0.1")]
    [InlineData("http://localhost.example.com")]
    public void It_is_refused(string text) => ServerAddress.Parse(text).ShouldBeNull();
}
