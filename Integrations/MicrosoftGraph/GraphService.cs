
using MarkantEmailAnalyzer.API.BAL.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace MarkantEmailAnalyzer.API.Integrations.MicrosoftGraph
{
    public class GraphService : IGraphService
    {
        private readonly HttpClient _httpClient;
        private readonly GraphOptions _options;

        public GraphService(
            HttpClient httpClient,
            IOptions<GraphOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<string> GetInboxEmailsAsync(string accessToken)
        {
            var mailbox = Uri.EscapeDataString(_options.SharedMailbox);

            var url = $"https://graph.microsoft.com/v1.0/users/{mailbox}/mailFolders/inbox/messages";

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.GetAsync(url);

            var responseContent =
    await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"Graph API Error: {(int)response.StatusCode} - {responseContent}"
                );
            }

            return responseContent;
        }
    }
}
