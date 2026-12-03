
using MarkantEmailAnalyzer.API.BAL.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;

namespace MarkantEmailAnalyzer.API.Integrations.MicrosoftGraph
{
    public class GraphAuthService : IGraphAuthService
    {
        private readonly GraphOptions _options;

        public GraphAuthService(IOptions<GraphOptions> options)
        {
            _options = options.Value;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            var app = ConfidentialClientApplicationBuilder
                .Create(_options.ClientId)
                .WithTenantId(_options.TenantId)
                .WithClientSecret(_options.ClientSecret)
                .Build();

            var result = await app
                .AcquireTokenForClient(
                    new[] { "https://graph.microsoft.com/.default" })
                .ExecuteAsync();

            return result.AccessToken;
        }
    }
}










//Ye kya karega? Microsoft ke Client ID, Tenant ID aur Client Secret se Access Token generate karega.