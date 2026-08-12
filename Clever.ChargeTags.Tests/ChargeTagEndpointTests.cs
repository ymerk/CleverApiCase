using System.Net;
using System.Net.Http.Json;
using Clever.ChargeTags.Api.Contracts;
using Clever.ChargeTags.Domain;
using Clever.ChargeTags.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Clever.ChargeTags.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IChargeTagRepository>();
            services.AddSingleton<IChargeTagRepository, InMemoryChargeTagRepository>();
        });
    }
}

public class ChargeTagEndpointTests
{
    private const string ValidId = "dk-0123456789-clever";

    private static HttpClient NewClient() => new ApiFactory().CreateClient();

    [Fact]
    public async Task Create_NewTag_Returns201WithBody()
    {
        var client = NewClient();

        var response = await client.PostAsJsonAsync("/charge-tags", new CreateChargeTagRequest(ValidId, "user-123"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ChargeTagResponse>();
        Assert.Equal(ValidId, body!.Id);
        Assert.Equal("Active", body.Status);
    }

    [Fact]
    public async Task Create_Duplicate_Returns200AndKeepsOriginal()
    {
        var client = NewClient();
        await client.PostAsJsonAsync("/charge-tags", new CreateChargeTagRequest(ValidId, "user-123"));

        var response = await client.PostAsJsonAsync("/charge-tags", new CreateChargeTagRequest(ValidId, "user-99"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ChargeTagResponse>();
        Assert.Equal("user-123", body!.UserId);
    }

    [Fact]
    public async Task Create_InvalidFormat_Returns400ProblemDetails()
    {
        var client = NewClient();

        var response = await client.PostAsJsonAsync("/charge-tags", new CreateChargeTagRequest("dk-123-clever", null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Verify_ActiveTag_ReturnsCanChargeTrue()
    {
        var client = NewClient();
        await client.PostAsJsonAsync("/charge-tags", new CreateChargeTagRequest(ValidId, null));

        var body = await client.GetFromJsonAsync<VerifyChargeTagResponse>($"/charge-tags/verify?id={ValidId}");

        Assert.True(body!.CanCharge);
    }

    [Fact]
    public async Task Verify_UnknownTag_Returns200CanChargeFalse()
    {
        var client = NewClient();

        var response = await client.GetAsync("/charge-tags/verify?id=dk-9999999999-clever");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<VerifyChargeTagResponse>();
        Assert.False(body!.CanCharge);
    }

    [Fact]
    public async Task Verify_MalformedId_Returns400()
    {
        var client = NewClient();

        var response = await client.GetAsync("/charge-tags/verify?id=vollapyk");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Block_ThenVerify_ReturnsCanChargeFalse()
    {
        var client = NewClient();
        await client.PostAsJsonAsync("/charge-tags", new CreateChargeTagRequest(ValidId, "user-123"));

        var blockResponse = await client.PostAsJsonAsync($"/charge-tags/{ValidId}/block", new BlockChargeTagRequest("Reported stolen", "support"));
        Assert.Equal(HttpStatusCode.OK, blockResponse.StatusCode);

        var verify = await client.GetFromJsonAsync<VerifyChargeTagResponse>($"/charge-tags/verify?id={ValidId}");
        Assert.False(verify!.CanCharge);
    }

    [Fact]
    public async Task Block_UnknownTag_Returns404()
    {
        var client = NewClient();

        var response = await client.PostAsJsonAsync("/charge-tags/dk-9999999999-clever/block", new BlockChargeTagRequest("x", "y"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Unblock_RestoresCanCharge()
    {
        var client = NewClient();
        await client.PostAsJsonAsync("/charge-tags", new CreateChargeTagRequest(ValidId, "user-123"));
        await client.PostAsJsonAsync($"/charge-tags/{ValidId}/block", new BlockChargeTagRequest("Reported stolen", "support-7"));

        await client.PostAsync($"/charge-tags/{ValidId}/unblock", null);

        var verify = await client.GetFromJsonAsync<VerifyChargeTagResponse>($"/charge-tags/verify?id={ValidId}");
        Assert.True(verify!.CanCharge);
    }
}
