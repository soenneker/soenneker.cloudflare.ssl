using System;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.Cloudflare.Ssl.Tests;

public sealed class RequestPathTests
{
    [Test]
    public void Builders_preserve_the_configured_base_url_and_path_parameters()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider()) { BaseUrl = "https://example.invalid/custom" };

        Uri universalSettings = CloudflareSslUtil.BuildUniversalSettings(adapter, "abc-123").ToGetRequestInformation().URI;
        if (universalSettings.AbsoluteUri != "https://example.invalid/custom/zones/abc-123/ssl/universal/settings")
            throw new InvalidOperationException($"Unexpected request URI {universalSettings}");
    }
}
