using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Extensions.Configuration;
using Soenneker.SendGrid.Client.Validation.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.SendGrid.Client.Validation;

/// <inheritdoc cref="ISendGridValidationClientUtil" />
public sealed class SendGridValidationClientUtil : ISendGridValidationClientUtil
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _configuration;

    private readonly string _cacheKey = $"{nameof(SendGridValidationClientUtil)}:{Guid.NewGuid():N}";

    private static readonly Uri _baseUrl = new("https://api.sendgrid.com/");

    public SendGridValidationClientUtil(IConfiguration configuration, IHttpClientCache httpClientCache)
    {
        _httpClientCache = httpClientCache;
        _configuration = configuration;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(_cacheKey, _configuration, static configuration =>
        {
            var apiKey = configuration.GetStringStrict("SendGrid:ValidationApiKey");

            return new HttpClientOptions
            {
                BaseAddress = configuration["SendGrid:ValidationClientBaseUrl"] is { } url ? new Uri(url) : _baseUrl,
                DefaultRequestHeaders = new System.Collections.Generic.Dictionary<string, string>
                {
                    { "Authorization", $"Bearer {apiKey}" }
                }
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(_cacheKey);
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(_cacheKey);
    }
}
