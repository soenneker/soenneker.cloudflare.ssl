using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions;
using Soenneker.Cloudflare.OpenApiClient.Models;
using Soenneker.Cloudflare.OpenApiClient.Zones.Item.Ssl.Universal.Settings;
using Soenneker.Cloudflare.Ssl.Abstract;
using Soenneker.Cloudflare.Utils.Client.Abstract;
using Soenneker.Extensions.Task;
using Soenneker.Extensions.ValueTask;

namespace Soenneker.Cloudflare.Ssl;

/// <inheritdoc cref="ICloudflareSslUtil" />
public sealed class CloudflareSslUtil : ICloudflareSslUtil
{
    private static readonly Action<ILogger, string?, Exception?> _logGetSslSettings =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Getting SSL settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logGetSslSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error getting SSL settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logUpdateSslSettings =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Updating SSL settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logUpdateSslSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error updating SSL settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableUniversalSsl =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Enabling Universal SSL for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableUniversalSslFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error enabling Universal SSL for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableUniversalSsl =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Disabling Universal SSL for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableUniversalSslFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error disabling Universal SSL for zone {ZoneId}");

    private readonly ICloudflareClientUtil _client;
    private readonly ILogger<CloudflareSslUtil> _logger;

    public CloudflareSslUtil(ICloudflareClientUtil client, ILogger<CloudflareSslUtil> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async ValueTask<TlsCertificatesAndHostnamesSslUniversalSettingsResponse?> GetSslSettings(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logGetSslSettings(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            return await BuildUniversalSettings(adapter, zoneId).GetAsync(cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logGetSslSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<TlsCertificatesAndHostnamesSslUniversalSettingsResponse?> UpdateSslSettings(string zoneId,
        TlsCertificatesAndHostnamesUniversal settings, CancellationToken cancellationToken = default)
    {
        _logUpdateSslSettings(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            return await BuildUniversalSettings(adapter, zoneId).PatchAsync(settings, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logUpdateSslSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<TlsCertificatesAndHostnamesSslUniversalSettingsResponse?> EnableUniversalSsl(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logEnableUniversalSsl(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var settings = new TlsCertificatesAndHostnamesUniversal
            {
                Enabled = true
            };

            return await BuildUniversalSettings(adapter, zoneId).PatchAsync(settings, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logEnableUniversalSslFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<TlsCertificatesAndHostnamesSslUniversalSettingsResponse?> DisableUniversalSsl(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logDisableUniversalSsl(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var settings = new TlsCertificatesAndHostnamesUniversal
            {
                Enabled = false
            };

            return await BuildUniversalSettings(adapter, zoneId).PatchAsync(settings, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logDisableUniversalSslFailed(_logger, zoneId, ex);
            throw;
        }
    }

    [Obsolete("This method controls Universal SSL, not Always Use HTTPS. Use EnableUniversalSsl instead.")]
    public ValueTask<TlsCertificatesAndHostnamesSslUniversalSettingsResponse?> EnableAlwaysUseHttps(string zoneId,
        CancellationToken cancellationToken = default) => EnableUniversalSsl(zoneId, cancellationToken);

    [Obsolete("This method controls Universal SSL, not Always Use HTTPS. Use DisableUniversalSsl instead.")]
    public ValueTask<TlsCertificatesAndHostnamesSslUniversalSettingsResponse?> DisableAlwaysUseHttps(string zoneId,
        CancellationToken cancellationToken = default) => DisableUniversalSsl(zoneId, cancellationToken);

    internal static SettingsRequestBuilder BuildUniversalSettings(IRequestAdapter adapter, string zoneId)
    {
        string baseUrl = adapter.BaseUrl ?? throw new InvalidOperationException("The Cloudflare request adapter has no base URL.");
        return new SettingsRequestBuilder(new Dictionary<string, object> { ["baseurl"] = baseUrl, ["zoneId"] = zoneId }, adapter);
    }
}
