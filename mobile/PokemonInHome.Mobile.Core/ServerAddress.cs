using System.Net;
using System.Net.Sockets;

namespace PokemonInHome.Mobile;

public static class ServerAddress
{
    /// <summary>The address of a server, or null. Without https only this device and the network at home are good enough: passwords go over it.</summary>
    public static string? Parse(string text)
    {
        text = text.Trim();
        var hasScheme = text.Contains("://", StringComparison.Ordinal);
        if (!Uri.TryCreate(hasScheme ? text : $"https://{text}", UriKind.Absolute, out var address) || address.UserInfo.Length > 0) return null;

        var isNear = IsNear(address);
        if (!hasScheme && isNear) return Uri.UriSchemeHttp + "://" + address.Authority;
        return address.Scheme == Uri.UriSchemeHttps || (address.Scheme == Uri.UriSchemeHttp && isNear) ? address.GetLeftPart(UriPartial.Authority) : null;
    }

    private static bool IsNear(Uri address)
    {
        if (address.IsLoopback) return true;
        if (!IPAddress.TryParse(address.DnsSafeHost, out var ip)) return false;
        if (ip.AddressFamily == AddressFamily.InterNetworkV6) return ip.IsIPv6UniqueLocal || ip.IsIPv6LinkLocal;
        return ip.GetAddressBytes() is [10, ..] or [172, >= 16 and <= 31, ..] or [192, 168, ..];
    }
}
