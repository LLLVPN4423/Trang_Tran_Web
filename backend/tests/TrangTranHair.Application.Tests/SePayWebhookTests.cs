using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using TrangTranHair.Application.Interfaces;
using TrangTranHair.Application.Services;
using TrangTranHair.Domain.Entities;
using TrangTranHair.Domain.Enums;
using TrangTranHair.Infrastructure.Persistence.InMemory;
using Xunit;

namespace TrangTranHair.Application.Tests;

public class SePayWebhookTests
{
    private const string PublicSampleSecret = "your-sepay-webhook-secret";
    private const string StrongSecret = "0f3b9c1d7a5e4826b1c0d9e8f7a6b5c4";
    private const string Body = """{"id":1,"transferType":"in","code":"DHTEST0001","transferAmount":100000}""";

    [Theory]
    [InlineData(null, StrongSecret)]            // off unless switched on
    [InlineData("false", StrongSecret)]
    [InlineData("true", "")]                    // a missing secret must never skip the signature check
    [InlineData("true", PublicSampleSecret)]    // published in this repository
    [InlineData("true", "short")]
    public async Task Correctly_signed_webhook_is_rejected_when_not_safely_enabled(string? enabled, string secret)
    {
        var (result, order) = await SendAsync(enabled, secret, signWith: secret);

        Assert.False(result.Success);
        Assert.Equal(404, result.StatusCode);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public async Task Enabled_webhook_still_requires_a_valid_signature()
    {
        var (forged, unpaid) = await SendAsync("true", StrongSecret, signWith: PublicSampleSecret);
        Assert.Equal(401, forged.StatusCode);
        Assert.Equal(OrderStatus.Pending, unpaid.Status);

        var (valid, paid) = await SendAsync("true", StrongSecret, signWith: StrongSecret);
        Assert.True(valid.Success);
        Assert.Equal(OrderStatus.Paid, paid.Status);
    }

    private static async Task<(SePayWebhookResult Result, Order Order)> SendAsync(
        string? enabled, string secret, string signWith)
    {
        var (orderService, _, _, orders, _, _) = OrderServiceTestFactory.Create();
        await orders.CreateAsync(new Order
        {
            Id = "o1",
            CustomerName = "A",
            CustomerPhone = "0901111111",
            PaymentCode = "DHTEST0001",
            TotalAmount = 100_000m,
            Status = OrderStatus.Pending,
        });

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["SePay:Enabled"] = enabled,
            ["SePay:WebhookSecret"] = secret,
        }).Build();
        var handler = new SePayWebhookHandler(
            orders, orderService, configuration, NullLogger<SePayWebhookHandler>.Instance);

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(signWith), Encoding.UTF8.GetBytes($"{timestamp}.{Body}"));
        var result = await handler.HandleAsync(
            Body, "sha256=" + Convert.ToHexString(hash).ToLowerInvariant(), timestamp);

        return (result, (await orders.GetByIdAsync("o1"))!);
    }
}
