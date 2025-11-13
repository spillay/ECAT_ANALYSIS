using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Nop.Core.Caching;
using Nop.Core.Domain.Customers;
using Nop.Services.Logging;

namespace Nop.Plugin.SITA.Core.Services;
public class ServerHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;
    private readonly IStaticCacheManager _cacheManager;
    private readonly CacheKey _accessTokenCacheKey = new CacheKey("CustomAccessTokenCacheKey");

    public ServerHttpClient(
        HttpClient client,
        IStaticCacheManager cacheManager,
        ILogger logger)
    {
        _httpClient = client;
        
        _cacheManager = cacheManager;
        _logger = logger; 
        
    }   
}