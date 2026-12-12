using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace vc.Gamer.Hosting.AppHost.Tests;

public sealed class AppHostTests
{
    [Fact]
    public async Task AppHost_StartsWebClient_AnswersHealthAndHomePage_ThenStops()
    {
        using CancellationTokenSource cts = new(TimeSpan.FromMinutes(3));
        CancellationToken ct = cts.Token;

        IDistributedApplicationTestingBuilder builder =
            await DistributedApplicationTestingBuilder.CreateAsync<Program>(ct);

        await using DistributedApplication app = await builder.BuildAsync(ct);

        DistributedApplicationModel model = app.Services.GetRequiredService<DistributedApplicationModel>();
        Assert.Contains(model.Resources, r => r.Name == "web");
        Assert.DoesNotContain(model.Resources, r => r is ContainerResource);

        await app.StartAsync(ct);
        try
        {
            await app.ResourceNotifications.WaitForResourceHealthyAsync("web", ct);

            using HttpClient client = app.CreateHttpClient("web");
            using HttpResponseMessage health = await client.GetAsync("/health", ct);
            Assert.Equal(System.Net.HttpStatusCode.OK, health.StatusCode);

            using HttpResponseMessage page = await client.GetAsync("/", ct);
            Assert.Equal(System.Net.HttpStatusCode.OK, page.StatusCode);
            Assert.Contains("<base href=\"/\">", await page.Content.ReadAsStringAsync(ct), StringComparison.Ordinal);
        }
        finally
        {
            await app.StopAsync(CancellationToken.None);
        }
    }
}
