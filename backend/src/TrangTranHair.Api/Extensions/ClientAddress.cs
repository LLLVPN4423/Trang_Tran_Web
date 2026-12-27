using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.HttpOverrides;

namespace TrangTranHair.Api.Extensions;

public static class ClientAddress
{
    /// <summary>
    /// On Cloud Run every connection comes from Google's proxy, so all visitors would share one
    /// rate limit. Google appends the real address as the LAST X-Forwarded-For entry; only that
    /// entry is trusted (ForwardLimit = 1) because callers can write anything before it.
    /// </summary>
    public static void UseCloudRunClientAddress(this WebApplication app)
    {
        // K_SERVICE is set by Cloud Run. Elsewhere the header could be forged, so ignore it.
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("K_SERVICE"))) return;

        var options = new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor,
            ForwardLimit = 1,
        };
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
        app.UseForwardedHeaders(options);
    }

    /// <summary>One visitor usually owns a whole IPv6 /64, so it counts as a single client.</summary>
    public static string RateLimitKey(IPAddress? address)
    {
        if (address is null) return "anonymous";
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        if (address.AddressFamily != AddressFamily.InterNetworkV6) return address.ToString();

        var bytes = address.GetAddressBytes();
        Array.Clear(bytes, 8, 8);
        return $"{new IPAddress(bytes)}/64";
    }
}
